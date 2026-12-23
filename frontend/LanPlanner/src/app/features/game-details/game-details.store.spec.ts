import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { createEnvironmentInjector, EnvironmentInjector } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { GameDto } from '../../api/models';
import { CONCURRENTLY_MODIFIED_TEXT, ErrorService } from '../../core/errors/error.service';
import { FakeLiveService } from '../../core/live/fake-live.service';
import { LiveService } from '../../core/live/live.service';
import {
  ALREADY_OWNED_TEXT,
  ALREADY_RATED_TEXT,
  GameDetailsStore,
  OWNERSHIP_NOT_FOUND_TEXT,
  RATING_NOT_FOUND_TEXT,
} from './game-details.store';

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
      isDefault: modeName === 'Standard',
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

  describe.each([
    {
      method: 'renameGame',
      call: () => store.renameGame('Neu'),
      url: `${gameUrl('g1')}/name`,
      body: { name: 'Neu' },
    },
    {
      method: 'renameMode',
      call: () => store.renameMode('m1', 'Neu'),
      url: `${gameUrl('g1')}/modes/m1/name`,
      body: { newGameModeName: 'Neu' },
    },
    {
      method: 'changeMaxPlayers',
      call: () => store.changeMaxPlayers('m1', 8),
      url: `${gameUrl('g1')}/modes/m1/max-players`,
      body: { maxPlayers: 8 },
    },
  ])('$method', ({ method, call, url, body }) => {
    beforeEach(async () => {
      await answer(store.load('g1'), 'g1', { game: game('g1', 'Catan') });
    });

    /** Startet den Aufruf und beantwortet ihn mit einem Fehler. */
    async function fail(
      status: number,
      code: string,
      detail: string,
    ): Promise<{ status: number; code: string | null; message: string | null } | null> {
      const done = call();
      http
        .expectOne({ method: 'PUT', url })
        .flush({ title: code, detail }, { status, statusText: 'Fehler' });
      return done;
    }

    function toasts(): string[] {
      return errors.messages().map((m) => m.text);
    }

    it(`${method}_Success_PutsValuesAndReturnsNullWithoutReload`, async () => {
      const done = call();
      const request = http.expectOne({ method: 'PUT', url });
      request.flush(null, { status: 204, statusText: 'No Content' });

      expect(request.request.body).toEqual(body);
      expect(await done).toBeNull();
      expect(toasts()).toEqual([]);
      http.expectNone(gameUrl('g1'));
    });

    it.each([400, 409])(`${method}_DomainError%i_ReturnsProblemWithoutToast`, async (status) => {
      const problem = await fail(status, 'Game.Any', 'Geht nicht.');

      expect(problem).toEqual({ status, code: 'Game.Any', message: 'Geht nicht.' });
      expect(toasts()).toEqual([]);
      http.expectNone(gameUrl('g1'));
    });

    it(`${method}_ConcurrentlyModified_ShowsToastAndLoadsAgain`, async () => {
      const problem = await fail(409, 'Game.ConcurrentlyModified', 'Geändert.');

      expect(problem?.code).toBe('Game.ConcurrentlyModified');
      expect(toasts()).toEqual([CONCURRENTLY_MODIFIED_TEXT]);
      http.expectOne(gameUrl('g1')).flush({ game: game('g1', 'Catan') });
    });

    it.each(['Game.NotFound', 'Game.ModeNotFound'])(
      `${method}_%s_ShowsToastAndLoadsAgain`,
      async (code) => {
        const problem = await fail(404, code, 'Weg.');

        expect(problem?.status).toBe(404);
        expect(toasts()).toEqual(['Weg.']);
        http.expectOne(gameUrl('g1')).flush({ game: game('g1', 'Catan') });
      },
    );

    it(`${method}_ServerError_ShowsToastWithoutReload`, async () => {
      const problem = await fail(500, 'Game.Unexpected', 'Kaputt.');

      expect(problem?.status).toBe(500);
      expect(toasts()).toEqual(['Kaputt.']);
      http.expectNone(gameUrl('g1'));
    });
  });

  describe('removal', () => {
    const modeUrl = `${gameUrl('g1')}/modes/m1`;

    beforeEach(async () => {
      await answer(store.load('g1'), 'g1', { game: game('g1', 'Catan') });
    });

    function succeed(url: string): void {
      http
        .expectOne({ method: 'DELETE', url })
        .flush(null, { status: 204, statusText: 'No Content' });
    }

    function fail(url: string, status: number, code: string): void {
      http
        .expectOne({ method: 'DELETE', url })
        .flush({ title: code, detail: 'Backend-Text.' }, { status, statusText: 'Fehler' });
    }

    function toasts(): string[] {
      return errors.messages().map((m) => m.text);
    }

    it('deleteGame_Success_DeletesLoadedGameWithoutReload', async () => {
      const done = store.deleteGame();
      succeed(gameUrl('g1'));

      expect(await done).toBe(true);
      expect(toasts()).toEqual([]);
      http.expectNone(gameUrl('g1'));
    });

    it.each([
      { signal: 'CatalogChanged', emit: () => live.emitCatalogChanged('g1') },
      { signal: 'Reconnected', emit: () => live.emitReconnected() },
    ])('deleteGame_SignalWhileSendingAndAfterSuccess_DoesNotReload ($signal)', async ({ emit }) => {
      const done = store.deleteGame();
      emit();
      http.expectNone({ method: 'GET', url: gameUrl('g1') });
      succeed(gameUrl('g1'));
      await done;

      emit();

      http.expectNone(gameUrl('g1'));
      expect(store.state().kind).toBe('ready');
    });

    it('deleteGame_OlderLoadAnswersNotFound_KeepsReady', async () => {
      const olderLoad = store.load('g1');
      const done = store.deleteGame();
      succeed(gameUrl('g1'));
      await done;

      await answer(olderLoad, 'g1', { title: 'Game.NotFound' }, 404, 'Not Found');

      expect(store.state().kind).toBe('ready');
    });

    it('deleteGame_Fails_ShowsToastReloadsAndFollowsSignalsAgain', async () => {
      const done = store.deleteGame();
      fail(gameUrl('g1'), 500, 'Game.Unexpected');

      expect(await done).toBe(false);
      expect(toasts()).toEqual(['Backend-Text.']);
      http.expectOne({ method: 'GET', url: gameUrl('g1') }).flush({ game: game('g1', 'Catan') });

      live.emitCatalogChanged('g1');
      http.expectOne({ method: 'GET', url: gameUrl('g1') }).flush({ game: game('g1', 'Catan') });
      live.emitReconnected();
      http.expectOne({ method: 'GET', url: gameUrl('g1') }).flush({ game: game('g1', 'Catan') });
    });

    it('removeMode_Success_DeletesModeAndReloadsOnlyOnCatalogChanged', async () => {
      const done = store.removeMode('m1');
      succeed(modeUrl);

      expect(await done).toBe(true);
      expect(toasts()).toEqual([]);
      http.expectNone(gameUrl('g1'));

      live.emitCatalogChanged('g1');
      http.expectOne({ method: 'GET', url: gameUrl('g1') }).flush({ game: game('g1', 'Catan') });
    });

    it.each([
      { status: 403, code: 'User.ActorNotAdmin', text: 'Backend-Text.' },
      { status: 404, code: 'Game.ModeNotFound', text: 'Backend-Text.' },
      { status: 500, code: 'Game.Unexpected', text: 'Backend-Text.' },
      { status: 409, code: 'Game.ConcurrentlyModified', text: CONCURRENTLY_MODIFIED_TEXT },
      // `fieldErrorFor` hielte das für einen Feldfehler, der Dialog hat aber kein Feld.
      { status: 409, code: 'Game.DefaultModeCannotBeRemoved', text: 'Backend-Text.' },
    ])('removeMode_Fails_ShowsToastAndReloads ($code)', async ({ status, code, text }) => {
      const done = store.removeMode('m1');
      fail(modeUrl, status, code);

      expect(await done).toBe(false);
      expect(toasts()).toEqual([text]);
      http.expectOne({ method: 'GET', url: gameUrl('g1') }).flush({ game: game('g1', 'Catan') });
    });
  });

  describe('rating', () => {
    const ratingUrl = `${gameUrl('g1')}/my-rating`;

    beforeEach(async () => {
      await answer(store.load('g1'), 'g1', { game: game('g1', 'Catan') });
    });

    function fail(method: string, code: string, status: number, statusText: string): void {
      http
        .expectOne({ method, url: ratingUrl })
        .flush({ title: code, detail: 'Backend-Text.' }, { status, statusText });
    }

    it('rate_NoRating_CallsRateGameWithStars', async () => {
      const done = store.rate(null, 4);
      const request = http.expectOne({ method: 'POST', url: ratingUrl });
      request.flush(null, { status: 204, statusText: 'No Content' });

      expect(request.request.body).toEqual({ stars: 4 });
      expect(await done).toBe(true);
    });

    it('rate_OtherStars_CallsChangeGameRatingWithNewStars', async () => {
      const done = store.rate(4, 2);
      const request = http.expectOne({ method: 'PUT', url: ratingUrl });
      request.flush(null, { status: 204, statusText: 'No Content' });

      expect(request.request.body).toEqual({ newStars: 2 });
      expect(await done).toBe(true);
    });

    it('rate_SameStars_CallsNothing', async () => {
      expect(await store.rate(4, 4)).toBe(true);

      http.expectNone(ratingUrl);
      expect(store.ratingBusy()).toBe(false);
    });

    it('rate_Success_DoesNotReload', async () => {
      const done = store.rate(null, 4);
      http.expectOne({ method: 'POST', url: ratingUrl }).flush(null, {
        status: 204,
        statusText: 'No Content',
      });
      await done;

      http.expectNone(gameUrl('g1'));
      expect(errors.messages()).toEqual([]);
    });

    it('rate_Fails_ShowsToastAndReloads', async () => {
      const done = store.rate(null, 4);
      fail('POST', 'Game.Unexpected', 500, 'Error');

      expect(await done).toBe(false);
      expect(errors.messages().map((m) => m.text)).toEqual(['Backend-Text.']);
      http.expectOne({ method: 'GET', url: gameUrl('g1') }).flush({ game: game('g1', 'Catan') });
    });

    it('rate_WhileSending_SetsRatingBusy', () => {
      void store.rate(null, 4);

      expect(store.ratingBusy()).toBe(true);
      http.expectOne({ method: 'POST', url: ratingUrl }).flush(null, {
        status: 204,
        statusText: 'No Content',
      });
    });

    it('rate_Done_ClearsRatingBusy', async () => {
      const ok = store.rate(null, 4);
      http.expectOne({ method: 'POST', url: ratingUrl }).flush(null, {
        status: 204,
        statusText: 'No Content',
      });
      await ok;
      // Bis `CatalogChanged` stimmt die eigene Bewertung in `state` noch nicht.
      expect(store.ratingBusy()).toBe(true);
      live.emitCatalogChanged('g1');
      await answer(Promise.resolve(), 'g1', { game: game('g1', 'Catan') });
      await Promise.resolve();
      expect(store.ratingBusy()).toBe(false);

      const failed = store.rate(null, 4);
      fail('POST', 'Game.Unexpected', 500, 'Error');
      await failed;
      expect(store.ratingBusy()).toBe(true);
      await answer(Promise.resolve(), 'g1', { game: game('g1', 'Catan') });
      await Promise.resolve();
      expect(store.ratingBusy()).toBe(false);
    });

    it('rate_OlderLoadFinishesAfterSuccess_KeepsRatingBusy', async () => {
      const olderLoad = store.load('g1');
      const ok = store.rate(null, 4);
      http.expectOne({ method: 'POST', url: ratingUrl }).flush(null, {
        status: 204,
        statusText: 'No Content',
      });
      await ok;

      await answer(olderLoad, 'g1', { game: game('g1', 'Catan') });

      expect(store.ratingBusy()).toBe(true);
    });

    it('rate_ReloadedWhileSending_ClearsBusyWithResponse', async () => {
      const done = store.rate(null, 4);
      // Das Backend meldet `CatalogChanged`, bevor es antwortet. Hier ist sogar das Neuladen vorher fertig.
      live.emitCatalogChanged('g1');
      await answer(Promise.resolve(), 'g1', { game: game('g1', 'Catan') });
      await Promise.resolve();
      expect(store.ratingBusy()).toBe(true);

      http
        .expectOne({ method: 'POST', url: ratingUrl })
        .flush(null, { status: 204, statusText: 'No Content' });
      await done;

      expect(store.ratingBusy()).toBe(false);
    });

    it('rate_SignalBeforeResponse_ClearsBusyAfterReload', async () => {
      const done = store.rate(null, 4);
      live.emitCatalogChanged('g1');
      http
        .expectOne({ method: 'POST', url: ratingUrl })
        .flush(null, { status: 204, statusText: 'No Content' });
      await done;
      expect(store.ratingBusy()).toBe(true);

      await answer(Promise.resolve(), 'g1', { game: game('g1', 'Catan') });
      await Promise.resolve();

      expect(store.ratingBusy()).toBe(false);
    });

    it('removeRating_CallsRemoveGameRating', async () => {
      const done = store.removeRating();
      http.expectOne({ method: 'DELETE', url: ratingUrl }).flush(null, {
        status: 204,
        statusText: 'No Content',
      });

      expect(await done).toBe(true);
    });

    it('removeRating_Success_DoesNotReload', async () => {
      const done = store.removeRating();
      http.expectOne({ method: 'DELETE', url: ratingUrl }).flush(null, {
        status: 204,
        statusText: 'No Content',
      });
      await done;

      http.expectNone(gameUrl('g1'));
    });

    it('removeRating_Fails_ShowsToastAndReloads', async () => {
      const done = store.removeRating();
      fail('DELETE', 'Game.Unexpected', 500, 'Error');

      expect(await done).toBe(false);
      expect(errors.messages().map((m) => m.text)).toEqual(['Backend-Text.']);
      http.expectOne({ method: 'GET', url: gameUrl('g1') }).flush({ game: game('g1', 'Catan') });
    });

    it('failed_ActorAlreadyRated_ShowsOwnText', async () => {
      const done = store.rate(null, 4);
      fail('POST', 'Game.ActorAlreadyRated', 409, 'Conflict');
      await done;

      expect(errors.messages().map((m) => m.text)).toEqual([ALREADY_RATED_TEXT]);
      http.expectOne({ method: 'GET', url: gameUrl('g1') }).flush({ game: game('g1', 'Catan') });
    });

    it('failed_ActorRatingNotFound_ShowsOwnText', async () => {
      const done = store.removeRating();
      fail('DELETE', 'Game.ActorRatingNotFound', 404, 'Not Found');
      await done;

      expect(errors.messages().map((m) => m.text)).toEqual([RATING_NOT_FOUND_TEXT]);
      http.expectOne({ method: 'GET', url: gameUrl('g1') }).flush({ game: game('g1', 'Catan') });
    });
  });

  describe('ownership', () => {
    const ownershipUrl = `${gameUrl('g1')}/my-ownership`;

    beforeEach(async () => {
      await answer(store.load('g1'), 'g1', { game: game('g1', 'Catan') });
    });

    function succeed(method: string): void {
      http
        .expectOne({ method, url: ownershipUrl })
        .flush(null, { status: 204, statusText: 'No Content' });
    }

    function fail(method: string, code: string, status: number, statusText: string): void {
      http
        .expectOne({ method, url: ownershipUrl })
        .flush({ title: code, detail: 'Backend-Text.' }, { status, statusText });
    }

    it('reportOwnership_CallsReportGameOwnership', async () => {
      const done = store.reportOwnership();
      succeed('PUT');

      expect(await done).toBe(true);
    });

    it('reportOwnership_Success_DoesNotReload', async () => {
      const done = store.reportOwnership();
      succeed('PUT');
      await done;

      http.expectNone(gameUrl('g1'));
      expect(errors.messages()).toEqual([]);
    });

    it('reportOwnership_Fails_ShowsToastAndReloads', async () => {
      const done = store.reportOwnership();
      fail('PUT', 'Game.Unexpected', 500, 'Error');

      expect(await done).toBe(false);
      expect(errors.messages().map((m) => m.text)).toEqual(['Backend-Text.']);
      http.expectOne({ method: 'GET', url: gameUrl('g1') }).flush({ game: game('g1', 'Catan') });
    });

    it('reportOwnership_WhileSending_SetsOwnershipBusy', () => {
      void store.reportOwnership();

      expect(store.ownershipBusy()).toBe(true);
      succeed('PUT');
    });

    it('reportOwnership_WhileSending_DoesNotLockRating', () => {
      void store.reportOwnership();

      expect(store.ratingBusy()).toBe(false);
      succeed('PUT');
    });

    it('reportOwnership_ReloadedAfterwards_ClearsOwnershipBusy', async () => {
      const done = store.reportOwnership();
      succeed('PUT');
      await done;
      // Bis `CatalogChanged` stimmt der eigene Besitz in `state` noch nicht.
      expect(store.ownershipBusy()).toBe(true);

      live.emitCatalogChanged('g1');
      await answer(Promise.resolve(), 'g1', { game: game('g1', 'Catan') });
      await Promise.resolve();

      expect(store.ownershipBusy()).toBe(false);
    });

    it('reportOwnership_OlderLoadFinishesAfterSuccess_KeepsOwnershipBusy', async () => {
      const olderLoad = store.load('g1');
      const done = store.reportOwnership();
      succeed('PUT');
      await done;

      await answer(olderLoad, 'g1', { game: game('g1', 'Catan') });

      expect(store.ownershipBusy()).toBe(true);
    });

    it('reportOwnership_ReloadedWhileSending_ClearsBusyWithResponse', async () => {
      const done = store.reportOwnership();
      // Das Backend meldet `CatalogChanged`, bevor es antwortet. Hier ist sogar das Neuladen vorher fertig.
      live.emitCatalogChanged('g1');
      await answer(Promise.resolve(), 'g1', { game: game('g1', 'Catan') });
      await Promise.resolve();
      expect(store.ownershipBusy()).toBe(true);

      http
        .expectOne({ method: 'PUT', url: ownershipUrl })
        .flush(null, { status: 204, statusText: 'No Content' });
      await done;

      expect(store.ownershipBusy()).toBe(false);
    });

    it('reportOwnership_SignalBeforeResponse_ClearsBusyAfterReload', async () => {
      const done = store.reportOwnership();
      live.emitCatalogChanged('g1');
      http
        .expectOne({ method: 'PUT', url: ownershipUrl })
        .flush(null, { status: 204, statusText: 'No Content' });
      await done;
      expect(store.ownershipBusy()).toBe(true);

      await answer(Promise.resolve(), 'g1', { game: game('g1', 'Catan') });
      await Promise.resolve();

      expect(store.ownershipBusy()).toBe(false);
    });

    it('withdrawOwnership_CallsWithdrawGameOwnership', async () => {
      const done = store.withdrawOwnership();
      succeed('DELETE');

      expect(await done).toBe(true);
    });

    it('withdrawOwnership_WhileSending_SetsOwnershipBusy', () => {
      void store.withdrawOwnership();

      expect(store.ownershipBusy()).toBe(true);
      expect(store.ratingBusy()).toBe(false);
      succeed('DELETE');
    });

    it('withdrawOwnership_Success_DoesNotReload', async () => {
      const done = store.withdrawOwnership();
      succeed('DELETE');
      await done;

      http.expectNone(gameUrl('g1'));
      expect(errors.messages()).toEqual([]);
    });

    it('withdrawOwnership_Fails_ShowsToastAndReloads', async () => {
      const done = store.withdrawOwnership();
      fail('DELETE', 'Game.Unexpected', 500, 'Error');

      expect(await done).toBe(false);
      expect(errors.messages().map((m) => m.text)).toEqual(['Backend-Text.']);
      http.expectOne({ method: 'GET', url: gameUrl('g1') }).flush({ game: game('g1', 'Catan') });
    });

    it('failed_ActorOwnershipAlreadyReported_ShowsOwnText', async () => {
      const done = store.reportOwnership();
      fail('PUT', 'Game.ActorOwnershipAlreadyReported', 409, 'Conflict');
      await done;

      expect(errors.messages().map((m) => m.text)).toEqual([ALREADY_OWNED_TEXT]);
      http.expectOne({ method: 'GET', url: gameUrl('g1') }).flush({ game: game('g1', 'Catan') });
    });

    it('failed_ActorOwnershipNotFound_ShowsOwnText', async () => {
      const done = store.withdrawOwnership();
      fail('DELETE', 'Game.ActorOwnershipNotFound', 404, 'Not Found');
      await done;

      expect(errors.messages().map((m) => m.text)).toEqual([OWNERSHIP_NOT_FOUND_TEXT]);
      http.expectOne({ method: 'GET', url: gameUrl('g1') }).flush({ game: game('g1', 'Catan') });
    });
  });
});
