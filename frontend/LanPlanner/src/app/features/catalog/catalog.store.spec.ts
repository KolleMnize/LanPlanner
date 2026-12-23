import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { createEnvironmentInjector, EnvironmentInjector } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { GameCatalogItemDto } from '../../api/models';
import { ErrorService } from '../../core/errors/error.service';
import { FakeLiveService } from '../../core/live/fake-live.service';
import { LiveService } from '../../core/live/live.service';
import { CatalogStore, fieldErrorFor } from './catalog.store';

const CATALOG_URL = '/api/games';

function game(name: string): GameCatalogItemDto {
  return {
    id: `id-${name}`,
    name,
    averageStars: null,
    ratingCount: 0,
    ownerCount: 0,
    gameModeCount: 0,
    isOwnedByMe: false,
  };
}

describe('CatalogStore', () => {
  let http: HttpTestingController;
  let errors: ErrorService;
  let live: FakeLiveService;
  /** Eigener Injector für den Store, wie die Seite ihn über `providers` bekommt. */
  let storeInjector: EnvironmentInjector;
  let store: CatalogStore;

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
    storeInjector = createEnvironmentInjector([CatalogStore], TestBed.inject(EnvironmentInjector));
    store = storeInjector.get(CatalogStore);
  });

  afterEach(() => http.verify());

  /** Beantwortet den offenen Katalog-Aufruf und wartet, bis `done` fertig ist. */
  async function answer(
    done: Promise<void>,
    body: object | null,
    status = 200,
    statusText = 'OK',
  ): Promise<void> {
    http.expectOne({ method: 'GET', url: CATALOG_URL }).flush(body, { status, statusText });
    await done;
  }

  it('load_Ok_SetsReadySortedByName', async () => {
    await answer(store.load(), { games: [game('Zelda'), game('anno'), game('Catan')] });

    const state = store.state();
    expect(state.kind).toBe('ready');
    expect(state.kind === 'ready' && state.games.map((g) => g.name)).toEqual([
      'anno',
      'Catan',
      'Zelda',
    ]);
  });

  it('load_ServerError_SetsFailedAndShowsToast', async () => {
    await answer(
      store.load(),
      { title: 'Game.Unexpected', detail: 'Datenbank weg.' },
      500,
      'Error',
    );

    expect(store.state()).toEqual({ kind: 'failed' });
    expect(errors.messages().map((m) => m.text)).toEqual(['Datenbank weg.']);
  });

  it('load_WhileLoading_SetsLoading', () => {
    void store.load();

    expect(store.state()).toEqual({ kind: 'loading' });
    http.expectOne(CATALOG_URL).flush({ games: [] });
  });

  it('load_SilentReloadFails_KeepsOldDataAndShowsToast', async () => {
    await answer(store.load(), { games: [game('Catan')] });

    const reload = store.load();
    expect(store.state().kind).toBe('ready');
    await answer(reload, { title: 'Game.Unexpected', detail: 'Kaputt.' }, 500, 'Error');

    expect(store.state()).toEqual({ kind: 'ready', games: [game('Catan')] });
    expect(errors.messages().map((m) => m.text)).toEqual(['Kaputt.']);
  });

  it('load_OlderResponseArrivesLast_KeepsNewerData', async () => {
    const first = store.load();
    const second = store.load();
    const [firstRequest, secondRequest] = http.match(CATALOG_URL);

    secondRequest.flush({ games: [game('Neu')] });
    await second;
    firstRequest.flush({ games: [game('Alt')] });
    await first;

    expect(store.state()).toEqual({ kind: 'ready', games: [game('Neu')] });
  });

  it('catalogChanged_Received_LoadsAgain', () => {
    live.emitCatalogChanged('game-1');

    http.expectOne({ method: 'GET', url: CATALOG_URL }).flush({ games: [] });
  });

  it('reconnected_Received_LoadsAgain', () => {
    live.emitReconnected();

    http.expectOne({ method: 'GET', url: CATALOG_URL }).flush({ games: [] });
  });

  it('destroy_ThenSignals_DoesNotLoadAgain', () => {
    storeInjector.destroy();

    live.emitCatalogChanged('game-1');
    live.emitReconnected();

    http.expectNone(CATALOG_URL);
  });

  it('createGame_Ok_PostsNameAndMaxPlayersAndReturnsGameId', async () => {
    const done = store.createGame('Catan', 4);
    const request = http.expectOne({ method: 'POST', url: CATALOG_URL });
    request.flush({ gameId: 'g1' }, { status: 201, statusText: 'Created' });

    expect(request.request.body).toEqual({ name: 'Catan', maxPlayers: 4 });
    expect(await done).toEqual({ gameId: 'g1' });
  });

  it('createGame_NameAlreadyTaken_ReturnsProblemWithoutToast', async () => {
    const done = store.createGame('Catan', 4);
    http
      .expectOne({ method: 'POST', url: CATALOG_URL })
      .flush(
        { title: 'Game.NameAlreadyTaken', detail: 'Name vergeben.' },
        { status: 409, statusText: 'Conflict' },
      );

    expect(await done).toEqual({
      status: 409,
      code: 'Game.NameAlreadyTaken',
      message: 'Name vergeben.',
    });
    expect(errors.messages()).toEqual([]);
  });

  it('createGame_ServerError_ReturnsProblemAndShowsToast', async () => {
    const done = store.createGame('Catan', 4);
    http
      .expectOne({ method: 'POST', url: CATALOG_URL })
      .flush({ title: 'Game.Unexpected', detail: 'Kaputt.' }, { status: 500, statusText: 'Error' });

    expect(await done).toEqual({ status: 500, code: 'Game.Unexpected', message: 'Kaputt.' });
    expect(errors.messages().map((m) => m.text)).toEqual(['Kaputt.']);
  });
});

describe('fieldErrorFor', () => {
  it('fieldErrorFor_NameConflict_ReturnsNameField', () => {
    expect(
      fieldErrorFor({ status: 409, code: 'Game.NameAlreadyTaken', message: 'Vergeben.' }),
    ).toEqual({ field: 'name', text: 'Vergeben.' });
  });

  it('fieldErrorFor_MaxPlayersInvalid_ReturnsMaxPlayersField', () => {
    expect(
      fieldErrorFor({ status: 400, code: 'Game.MaxPlayersInvalid', message: 'Zu klein.' }),
    ).toEqual({ field: 'maxPlayers', text: 'Zu klein.' });
  });

  it('fieldErrorFor_ModeMaxPlayersUnchanged_ReturnsMaxPlayersField', () => {
    expect(
      fieldErrorFor({ status: 409, code: 'Game.ModeMaxPlayersUnchanged', message: 'Gleich.' }),
    ).toEqual({ field: 'maxPlayers', text: 'Gleich.' });
  });

  it('fieldErrorFor_NoMessage_ReturnsFallbackText', () => {
    expect(fieldErrorFor({ status: 400, code: null, message: null })).toEqual({
      field: 'name',
      text: 'Dieser Name geht nicht.',
    });
  });

  it('fieldErrorFor_ConcurrentlyModified_ReturnsNull', () => {
    expect(
      fieldErrorFor({ status: 409, code: 'Game.ConcurrentlyModified', message: 'Geändert.' }),
    ).toBeNull();
  });

  it('fieldErrorFor_ServerError_ReturnsNull', () => {
    expect(fieldErrorFor({ status: 500, code: null, message: 'Kaputt.' })).toBeNull();
  });
});
