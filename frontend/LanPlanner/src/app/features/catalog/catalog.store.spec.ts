import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { createEnvironmentInjector, EnvironmentInjector } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { GameCatalogItemDto } from '../../api/models';
import { ErrorService } from '../../core/errors/error.service';
import { FakeLiveService } from '../../core/live/fake-live.service';
import { LiveService } from '../../core/live/live.service';
import { CatalogStore } from './catalog.store';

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
});
