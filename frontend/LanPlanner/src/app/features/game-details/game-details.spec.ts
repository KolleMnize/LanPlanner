import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { GameDto, UserDto } from '../../api/models';
import { CurrentUserService } from '../../core/current-user/current-user.service';
import { FakeLiveService } from '../../core/live/fake-live.service';
import { LiveService } from '../../core/live/live.service';
import { GameDetails } from './game-details';

const me: UserDto = { id: 'user-me', name: 'Alice', isAdmin: false };

function game(id: string, name: string): GameDto {
  return {
    id,
    name,
    gameModes: [{ id: 'mode-standard', name: 'Standard', maxPlayers: 4 }],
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
});
