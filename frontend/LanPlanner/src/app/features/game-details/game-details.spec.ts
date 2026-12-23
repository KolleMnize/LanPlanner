import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { GameDto, UserDto } from '../../api/models';
import { CurrentUserService } from '../../core/current-user/current-user.service';
import { CONCURRENTLY_MODIFIED_TEXT, ErrorService } from '../../core/errors/error.service';
import { FakeLiveService } from '../../core/live/fake-live.service';
import { LiveService } from '../../core/live/live.service';
import { GameDetails } from './game-details';

const me: UserDto = { id: 'user-me', name: 'Alice', isAdmin: false };

function game(id: string, name: string): GameDto {
  return {
    id,
    name,
    gameModes: [{ id: 'mode-standard', name: 'Standard', maxPlayers: 4, isDefault: true }],
    owners: [],
    ratings: [],
  };
}

describe('GameDetails', () => {
  let http: HttpTestingController;
  let live: FakeLiveService;
  let harness: RouterTestingHarness;

  beforeEach(async () => {
    live = new FakeLiveService();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([{ path: 'katalog/:id', component: GameDetails }]),
        { provide: LiveService, useValue: live },
        { provide: CurrentUserService, useValue: { user: signal(me) } },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    harness = await RouterTestingHarness.create();
  });

  afterEach(() => http.verify());

  /** Beantwortet den offenen Aufruf für `id` und wartet, bis die Seite neu gezeichnet ist. */
  async function answer(
    id: string,
    body: object | null,
    status = 200,
    statusText = 'OK',
  ): Promise<HTMLElement> {
    http.expectOne({ method: 'GET', url: `/api/games/${id}` }).flush(body, { status, statusText });
    // `harness.fixture.whenStable()` wartet nicht auf das Promise des Stores, darum eine Runde warten.
    await new Promise((resolve) => setTimeout(resolve));
    harness.detectChanges();
    return harness.routeNativeElement!;
  }

  it('create_WhileLoading_ShowsSpinner', async () => {
    await harness.navigateByUrl('/katalog/g1');

    expect(harness.routeNativeElement?.querySelector('.spinner-border')).not.toBeNull();
    http.expectOne('/api/games/g1').flush({ game: game('g1', 'Catan') });
  });

  it('load_Game_ShowsView', async () => {
    await harness.navigateByUrl('/katalog/g1');
    const compiled = await answer('g1', { game: game('g1', 'Catan') });

    expect(compiled.querySelector('app-game-details-view h1')?.textContent).toContain('Catan');
  });

  it('load_NotFound_ShowsNotFoundText', async () => {
    await harness.navigateByUrl('/katalog/g1');
    const compiled = await answer('g1', { title: 'Game.NotFound' }, 404, 'Not Found');

    expect(compiled.querySelector('[data-testid="not-found"]')?.textContent).toContain(
      'Spiel nicht gefunden.',
    );
    expect(compiled.querySelector('a')?.getAttribute('href')).toBe('/katalog');
  });

  it('load_Failed_RetryButtonLoadsAgain', async () => {
    await harness.navigateByUrl('/katalog/g1');
    const compiled = await answer('g1', { title: 'Game.Unexpected' }, 500, 'Error');
    expect(compiled.querySelector('[role="alert"]')?.textContent).toContain(
      'Das Spiel konnte nicht geladen werden.',
    );
    const retry = Array.from(compiled.querySelectorAll('button')).find((b) =>
      b.textContent?.includes('Erneut versuchen'),
    );
    expect(retry).toBeDefined();

    retry!.click();
    const reloaded = await answer('g1', { game: game('g1', 'Catan') });

    expect(reloaded.querySelector('app-game-details-view h1')?.textContent).toContain('Catan');
  });

  it('routeChange_OtherId_LoadsOtherGame', async () => {
    await harness.navigateByUrl('/katalog/g1');
    await answer('g1', { game: game('g1', 'Catan') });

    await harness.navigateByUrl('/katalog/g2');
    const compiled = await answer('g2', { game: game('g2', 'Anno') });

    expect(compiled.querySelector('app-game-details-view h1')?.textContent).toContain('Anno');
  });

  it('catalogChanged_SameGame_ShowsNewData', async () => {
    await harness.navigateByUrl('/katalog/g1');
    await answer('g1', { game: game('g1', 'Catan') });

    live.emitCatalogChanged('g1');
    const compiled = await answer('g1', { game: game('g1', 'Catan 2') });

    expect(compiled.querySelector('app-game-details-view h1')?.textContent).toContain('Catan 2');
  });

  /** Füllt „Modus hinzufügen“ aus und sendet ab. */
  async function addMode(compiled: HTMLElement, name: string, maxPlayers: string): Promise<void> {
    const nameInput = compiled.querySelector<HTMLInputElement>('#add-mode-name')!;
    const maxPlayersInput = compiled.querySelector<HTMLInputElement>('#add-mode-max-players')!;
    nameInput.value = name;
    nameInput.dispatchEvent(new Event('input'));
    maxPlayersInput.value = maxPlayers;
    maxPlayersInput.dispatchEvent(new Event('input'));
    harness.detectChanges();
    compiled
      .querySelector('app-add-game-mode-form form')!
      .dispatchEvent(new Event('submit', { cancelable: true }));
  }

  /** Beantwortet den offenen POST für einen Modus und wartet, bis die Seite neu gezeichnet ist. */
  async function answerAddMode(body: object, status: number, statusText: string): Promise<void> {
    http
      .expectOne({ method: 'POST', url: '/api/games/g1/modes' })
      .flush(body, { status, statusText });
    await new Promise((resolve) => setTimeout(resolve));
    harness.detectChanges();
  }

  it('addMode_Success_ClearsForm', async () => {
    await harness.navigateByUrl('/katalog/g1');
    const compiled = await answer('g1', { game: game('g1', 'Catan') });

    await addMode(compiled, 'Team', '8');
    await answerAddMode({ gameModeId: 'm1' }, 201, 'Created');

    expect(compiled.querySelector<HTMLInputElement>('#add-mode-name')!.value).toBe('');
    expect(compiled.querySelector<HTMLInputElement>('#add-mode-max-players')!.value).toBe('1');
  });

  it('addMode_ModeNameAlreadyTaken_ShowsTextAtNameAndKeepsInput', async () => {
    await harness.navigateByUrl('/katalog/g1');
    const compiled = await answer('g1', { game: game('g1', 'Catan') });

    await addMode(compiled, 'Standard', '4');
    await answerAddMode(
      { title: 'Game.GameModeNameAlreadyTaken', detail: 'Modus vergeben.' },
      409,
      'Conflict',
    );

    expect(compiled.querySelector('#add-mode-name-error')?.textContent).toContain(
      'Modus vergeben.',
    );
    expect(compiled.querySelector<HTMLInputElement>('#add-mode-name')!.value).toBe('Standard');
  });

  it('addMode_ConcurrentlyModified_ShowsToast', async () => {
    await harness.navigateByUrl('/katalog/g1');
    const compiled = await answer('g1', { game: game('g1', 'Catan') });

    await addMode(compiled, 'Team', '8');
    await answerAddMode({ title: 'Game.ConcurrentlyModified' }, 409, 'Conflict');

    expect(
      TestBed.inject(ErrorService)
        .messages()
        .map((m) => m.text),
    ).toEqual([CONCURRENTLY_MODIFIED_TEXT]);
    expect(compiled.querySelector('#add-mode-name-error')).toBeNull();
    http.expectOne({ method: 'GET', url: '/api/games/g1' }).flush({ game: game('g1', 'Catan') });
  });
  it('rate_CallsStoreWithMyStars', async () => {
    await harness.navigateByUrl('/katalog/g1');
    const compiled = await answer('g1', {
      game: { ...game('g1', 'Catan'), ratings: [{ userId: me.id, userName: me.name, stars: 4 }] },
    });

    const stars = compiled.querySelectorAll<HTMLElement>(
      '[data-testid="my-rating"] > span:not(.visually-hidden)',
    );
    stars[1].click();
    // `NgbRating` meldet `rateChange` asynchron.
    await new Promise((resolve) => setTimeout(resolve));

    // Mit eigener Bewertung (4) wird geändert (`PUT`), nicht neu bewertet (`POST`).
    const request = http.expectOne({ method: 'PUT', url: '/api/games/g1/my-rating' });
    expect(request.request.body).toEqual({ newStars: 2 });
    request.flush(null, { status: 204, statusText: 'No Content' });
  });

  it('removeRating_CallsStore', async () => {
    await harness.navigateByUrl('/katalog/g1');
    const compiled = await answer('g1', {
      game: { ...game('g1', 'Catan'), ratings: [{ userId: me.id, userName: me.name, stars: 4 }] },
    });

    (compiled.querySelector('[data-testid="remove-rating"]') as HTMLButtonElement).click();

    http
      .expectOne({ method: 'DELETE', url: '/api/games/g1/my-rating' })
      .flush(null, { status: 204, statusText: 'No Content' });
  });

  it('reportOwnership_CallsStore', async () => {
    await harness.navigateByUrl('/katalog/g1');
    const compiled = await answer('g1', { game: game('g1', 'Catan') });

    (compiled.querySelector('[data-testid="report-ownership"]') as HTMLButtonElement).click();

    http
      .expectOne({ method: 'PUT', url: '/api/games/g1/my-ownership' })
      .flush(null, { status: 204, statusText: 'No Content' });
  });

  it('reportOwnership_WhileSending_DisablesButton', async () => {
    await harness.navigateByUrl('/katalog/g1');
    const compiled = await answer('g1', { game: game('g1', 'Catan') });
    const button = compiled.querySelector('[data-testid="report-ownership"]') as HTMLButtonElement;

    button.click();
    harness.detectChanges();

    expect(button.disabled).toBe(true);
    http
      .expectOne({ method: 'PUT', url: '/api/games/g1/my-ownership' })
      .flush(null, { status: 204, statusText: 'No Content' });
  });

  it('withdrawOwnership_CallsStore', async () => {
    await harness.navigateByUrl('/katalog/g1');
    const compiled = await answer('g1', {
      game: { ...game('g1', 'Catan'), owners: [{ userId: me.id, name: me.name }] },
    });

    (compiled.querySelector('[data-testid="withdraw-ownership"]') as HTMLButtonElement).click();

    http
      .expectOne({ method: 'DELETE', url: '/api/games/g1/my-ownership' })
      .flush(null, { status: 204, statusText: 'No Content' });
  });
});
