import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { createEnvironmentInjector, EnvironmentInjector } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { GameDto } from '../../api/models';
import { CONCURRENTLY_MODIFIED_TEXT, ErrorService } from '../../core/errors/error.service';
import { FakeLiveService } from '../../core/live/fake-live.service';
import { LiveService } from '../../core/live/live.service';
import { GameDetailsStore } from './game-details.store';

function gameUrl(id: string): string {
  return `/api/games/${id}`;
}

function game(id: string, name: string, modeNames: string[] = ['Standard']): GameDto {
  return {
    id,
    name,
    gameModes: modeNames.map((modeName) => ({
      id: `mode-${modeName}`,
      name: modeName,
      maxPlayers: 4,
    })),
    owners: [],
    ratings: [],
  };
}

describe('GameDetailsStore', () => {
  let http: HttpTestingController;
  let errors: ErrorService;
  let live: FakeLiveService;
  /** Eigener Injector für den Store, wie die Seite ihn über `providers` bekommt. */
  let storeInjector: EnvironmentInjector;
  let store: GameDetailsStore;

  beforeEach(() => {
    live = new FakeLiveService();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: LiveService, useValue: live },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    errors = TestBed.inject(ErrorService);
    storeInjector = createEnvironmentInjector(
      [GameDetailsStore],
      TestBed.inject(EnvironmentInjector),
    );
    store = storeInjector.get(GameDetailsStore);
  });

  afterEach(() => http.verify());

  /** Beantwortet den offenen Aufruf für `id` und wartet, bis `done` fertig ist. */
  async function answer(
    done: Promise<void>,
    id: string,
    body: object | null,
    status = 200,
    statusText = 'OK',
  ): Promise<void> {
    http.expectOne({ method: 'GET', url: gameUrl(id) }).flush(body, { status, statusText });
    await done;
  }

  it('load_Ok_SetsReadyWithModesSortedByName', async () => {
    await answer(store.load('g1'), 'g1', {
      game: game('g1', 'Catan', ['Team', 'duell', 'Standard']),
    });

    const state = store.state();
    expect(state.kind).toBe('ready');
    expect(state.kind === 'ready' && state.game.gameModes.map((m) => m.name)).toEqual([
      'duell',
      'Standard',
      'Team',
    ]);
  });

  it('load_NotFound_SetsNotFoundWithoutToast', async () => {
    await answer(
      store.load('g1'),
      'g1',
      { title: 'Game.NotFound', detail: 'Spiel nicht gefunden.' },
      404,
      'Not Found',
    );

    expect(store.state()).toEqual({ kind: 'notFound' });
    expect(errors.messages()).toEqual([]);
  });

  it('load_NotFoundWithData_SetsNotFound', async () => {
    await answer(store.load('g1'), 'g1', { game: game('g1', 'Catan') });

    await answer(store.load('g1'), 'g1', { title: 'Game.NotFound' }, 404, 'Not Found');

    expect(store.state()).toEqual({ kind: 'notFound' });
  });

  it('load_ServerError_SetsFailedAndShowsToast', async () => {
    await answer(
      store.load('g1'),
      'g1',
      { title: 'Game.Unexpected', detail: 'Datenbank weg.' },
      500,
      'Error',
    );

    expect(store.state()).toEqual({ kind: 'failed' });
    expect(errors.messages().map((m) => m.text)).toEqual(['Datenbank weg.']);
  });

  it('load_SilentReloadFails_KeepsOldDataAndShowsToast', async () => {
    await answer(store.load('g1'), 'g1', { game: game('g1', 'Catan') });

    const reload = store.load('g1');
    expect(store.state().kind).toBe('ready');
    await answer(reload, 'g1', { title: 'Game.Unexpected', detail: 'Kaputt.' }, 500, 'Error');

    expect(store.state()).toEqual({ kind: 'ready', game: game('g1', 'Catan') });
    expect(errors.messages().map((m) => m.text)).toEqual(['Kaputt.']);
  });

  it('load_OlderResponseArrivesLast_KeepsNewerData', async () => {
    const first = store.load('g1');
    const second = store.load('g1');
    const [firstRequest, secondRequest] = http.match(gameUrl('g1'));

    secondRequest.flush({ game: game('g1', 'Neu') });
    await second;
    firstRequest.flush({ game: game('g1', 'Alt') });
    await first;

    expect(store.state()).toEqual({ kind: 'ready', game: game('g1', 'Neu') });
  });

  it('load_OlderErrorArrivesLast_KeepsNewerDataWithoutToast', async () => {
    const first = store.load('g1');
    const second = store.load('g1');
    const [firstRequest, secondRequest] = http.match(gameUrl('g1'));

    secondRequest.flush({ game: game('g1', 'Neu') });
    await second;
    firstRequest.flush(
      { title: 'Game.Unexpected', detail: 'Kaputt.' },
      { status: 500, statusText: 'Error' },
    );
    await first;

    expect(store.state()).toEqual({ kind: 'ready', game: game('g1', 'Neu') });
    expect(errors.messages()).toEqual([]);
  });

  it('load_OlderNotFoundArrivesLast_KeepsNewerData', async () => {
    const first = store.load('g1');
    const second = store.load('g1');
    const [firstRequest, secondRequest] = http.match(gameUrl('g1'));

    secondRequest.flush({ game: game('g1', 'Neu') });
    await second;
    firstRequest.flush({ title: 'Game.NotFound' }, { status: 404, statusText: 'Not Found' });
    await first;

    expect(store.state()).toEqual({ kind: 'ready', game: game('g1', 'Neu') });
  });

  it('load_OtherGameId_SetsLoading', async () => {
    await answer(store.load('g1'), 'g1', { game: game('g1', 'Catan') });

    const other = store.load('g2');

    expect(store.state()).toEqual({ kind: 'loading' });
    await answer(other, 'g2', { game: game('g2', 'Anno') });
  });

  it('catalogChanged_SameGameId_LoadsAgain', async () => {
    await answer(store.load('g1'), 'g1', { game: game('g1', 'Catan') });

    live.emitCatalogChanged('g1');

    http.expectOne({ method: 'GET', url: gameUrl('g1') }).flush({ game: game('g1', 'Catan') });
  });

  it('catalogChanged_OtherGameId_DoesNotLoad', async () => {
    await answer(store.load('g1'), 'g1', { game: game('g1', 'Catan') });

    live.emitCatalogChanged('g2');

    http.expectNone(gameUrl('g1'));
    http.expectNone(gameUrl('g2'));
  });

  it('catalogChanged_AfterRouteChange_FollowsNewGameId', async () => {
    await answer(store.load('g1'), 'g1', { game: game('g1', 'Catan') });
    await answer(store.load('g2'), 'g2', { game: game('g2', 'Anno') });

    live.emitCatalogChanged('g1');
    http.expectNone(gameUrl('g1'));
    live.emitCatalogChanged('g2');

    http.expectOne(gameUrl('g2')).flush({ game: game('g2', 'Anno') });
  });

  it('reconnected_Received_LoadsAgain', async () => {
    await answer(store.load('g1'), 'g1', { game: game('g1', 'Catan') });

    live.emitReconnected();

    http.expectOne({ method: 'GET', url: gameUrl('g1') }).flush({ game: game('g1', 'Catan') });
  });

  it('reconnected_BeforeFirstLoad_DoesNotLoad', () => {
    live.emitReconnected();

    http.expectNone(() => true);
  });

  it('destroy_ThenSignals_DoesNotLoadAgain', async () => {
    await answer(store.load('g1'), 'g1', { game: game('g1', 'Catan') });

    storeInjector.destroy();
    live.emitCatalogChanged('g1');
    live.emitReconnected();

    http.expectNone(gameUrl('g1'));
  });

  it('addMode_Ok_PostsToLoadedGameAndReturnsNull', async () => {
    await answer(store.load('g1'), 'g1', { game: game('g1', 'Catan') });

    const done = store.addMode('Team', 8);
    const request = http.expectOne({ method: 'POST', url: `${gameUrl('g1')}/modes` });
    request.flush({ gameModeId: 'm1' }, { status: 201, statusText: 'Created' });

    expect(request.request.body).toEqual({ gameModeName: 'Team', maxPlayers: 8 });
    expect(await done).toBeNull();
  });

  it('addMode_ModeNameAlreadyTaken_ReturnsProblemWithoutToast', async () => {
    await answer(store.load('g1'), 'g1', { game: game('g1', 'Catan') });

    const done = store.addMode('Team', 8);
    http
      .expectOne({ method: 'POST', url: `${gameUrl('g1')}/modes` })
      .flush(
        { title: 'Game.GameModeNameAlreadyTaken', detail: 'Modus vergeben.' },
        { status: 409, statusText: 'Conflict' },
      );

    expect(await done).toEqual({
      status: 409,
      code: 'Game.GameModeNameAlreadyTaken',
      message: 'Modus vergeben.',
    });
    expect(errors.messages()).toEqual([]);
  });

  it('addMode_ServerError_ReturnsProblemAndShowsToast', async () => {
    await answer(store.load('g1'), 'g1', { game: game('g1', 'Catan') });

    const done = store.addMode('Team', 8);
    http
      .expectOne({ method: 'POST', url: `${gameUrl('g1')}/modes` })
      .flush({ title: 'Game.Unexpected', detail: 'Kaputt.' }, { status: 500, statusText: 'Error' });

    expect((await done)?.status).toBe(500);
    expect(errors.messages().map((m) => m.text)).toEqual(['Kaputt.']);
  });

  it('addMode_ConcurrentlyModified_ShowsToastAndLoadsAgain', async () => {
    await answer(store.load('g1'), 'g1', { game: game('g1', 'Catan') });

    const done = store.addMode('Team', 8);
    http
      .expectOne({ method: 'POST', url: `${gameUrl('g1')}/modes` })
      .flush({ title: 'Game.ConcurrentlyModified' }, { status: 409, statusText: 'Conflict' });

    expect((await done)?.code).toBe('Game.ConcurrentlyModified');
    expect(errors.messages().map((m) => m.text)).toEqual([CONCURRENTLY_MODIFIED_TEXT]);
    http.expectOne({ method: 'GET', url: gameUrl('g1') }).flush({ game: game('g1', 'Catan') });
  });
});
