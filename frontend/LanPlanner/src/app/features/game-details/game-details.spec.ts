import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { NgbConfig, NgbModal } from '@ng-bootstrap/ng-bootstrap';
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

/** Platzhalter für das Ziel nach dem Löschen. */
@Component({ template: 'Katalogseite' })
class CatalogStub {}

describe('GameDetails', () => {
  let http: HttpTestingController;
  let live: FakeLiveService;
  let harness: RouterTestingHarness;
  const user = signal<UserDto>(me);

  beforeEach(async () => {
    live = new FakeLiveService();
    user.set(me);
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([
          { path: 'katalog', component: CatalogStub },
          { path: 'katalog/:id', component: GameDetails },
        ]),
        { provide: LiveService, useValue: live },
        { provide: CurrentUserService, useValue: { user } },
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

  describe('edit dialogs', () => {
    const team = { id: 'mode-team', name: 'Team', maxPlayers: 8, isDefault: false };

    function catan(name = 'Catan'): GameDto {
      const base = game('g1', name);
      return { ...base, gameModes: [...base.gameModes, team] };
    }

    let compiled: HTMLElement;

    beforeEach(async () => {
      // Ohne Animation verschwindet ein Dialog sofort, sonst bleibt er bis in den nächsten Test stehen.
      TestBed.inject(NgbConfig).animation = false;
      await harness.navigateByUrl('/katalog/g1');
      compiled = await answer('g1', { game: catan() });
    });

    afterEach(async () => {
      TestBed.inject(NgbModal).dismissAll();
      await settle();
    });

    /** Wartet, bis Store, Dialog und Seite fertig sind. Der Dialog liegt außerhalb der Seite in `body`. */
    async function settle(): Promise<void> {
      await new Promise((resolve) => setTimeout(resolve));
      harness.detectChanges();
      TestBed.tick();
    }

    /** Klickt den `index`-ten Knopf mit `testId` und liefert den geöffneten Dialog. */
    async function open(testId: string, index = 0): Promise<HTMLElement> {
      compiled.querySelectorAll<HTMLButtonElement>(`[data-testid="${testId}"]`)[index].click();
      await settle();
      return document.querySelector<HTMLElement>('ngb-modal-window')!;
    }

    async function type(dialog: HTMLElement, value: string): Promise<void> {
      const input = dialog.querySelector('input')!;
      input.value = value;
      input.dispatchEvent(new Event('input'));
      await settle();
    }

    async function submit(dialog: HTMLElement): Promise<void> {
      dialog.querySelector('form')!.dispatchEvent(new Event('submit', { cancelable: true }));
      await settle();
    }

    it('renameGame_Save_PutsNameOfGameAndCloses', async () => {
      const dialog = await open('rename-game');
      expect(dialog.querySelector('input')!.value).toBe('Catan');
      expect(document.activeElement).toBe(dialog.querySelector('input'));

      await type(dialog, 'Catan 2');
      await submit(dialog);
      const request = http.expectOne({ method: 'PUT', url: '/api/games/g1/name' });
      expect(request.request.body).toEqual({ name: 'Catan 2' });
      request.flush(null, { status: 204, statusText: 'No Content' });
      await settle();

      expect(TestBed.inject(NgbModal).hasOpenModals()).toBe(false);
    });

    it('renameMode_Save_PutsNameOfMode', async () => {
      const dialog = await open('rename-mode');
      expect(dialog.querySelector('input')!.value).toBe('Team');

      await type(dialog, 'Duell');
      await submit(dialog);

      const request = http.expectOne({
        method: 'PUT',
        url: '/api/games/g1/modes/mode-team/name',
      });
      expect(request.request.body).toEqual({ newGameModeName: 'Duell' });
      request.flush(null, { status: 204, statusText: 'No Content' });
    });

    it('changeMaxPlayers_Save_PutsValueOfClickedMode', async () => {
      const dialog = await open('change-max-players', 1);
      expect(dialog.querySelector('input')!.value).toBe('8');
      expect(document.activeElement).toBe(dialog.querySelector('input'));

      await type(dialog, '6');
      await submit(dialog);

      const request = http.expectOne({
        method: 'PUT',
        url: '/api/games/g1/modes/mode-team/max-players',
      });
      expect(request.request.body).toEqual({ maxPlayers: 6 });
      request.flush(null, { status: 204, statusText: 'No Content' });
    });

    it.each([
      { testId: 'rename-game', value: 'Mein Name' },
      { testId: 'change-max-players', value: '6' },
    ])(
      'catalogChanged_DialogOpen_KeepsInputAndUpdatesPage ($testId)',
      async ({ testId, value }) => {
        const dialog = await open(testId);
        await type(dialog, value);

        live.emitCatalogChanged('g1');
        await answer('g1', { game: catan('Anderer Name') });
        await settle();

        expect(compiled.querySelector('h1')?.textContent).toContain('Anderer Name');
        expect(dialog.querySelector('input')!.value).toBe(value);
      },
    );

    it.each([
      { testId: 'rename-game', value: 'Anno', url: '/api/games/g1/name' },
      {
        testId: 'change-max-players',
        value: '6',
        url: '/api/games/g1/modes/mode-standard/max-players',
      },
    ])('dismiss_WhileSending_KeepsDialogOpen ($testId)', async ({ testId, value, url }) => {
      const modal = TestBed.inject(NgbModal);
      const dialog = await open(testId);
      await type(dialog, value);
      await submit(dialog);

      // Esc und Klick auf den Hintergrund laufen über denselben Weg (`beforeDismiss`).
      modal.dismissAll();
      await settle();
      expect(modal.hasOpenModals()).toBe(true);

      http.expectOne({ method: 'PUT', url }).flush(null, { status: 204, statusText: 'No Content' });
      await settle();
      expect(modal.hasOpenModals()).toBe(false);
    });

    describe('as admin', () => {
      const gameUrl = '/api/games/g1';
      const modeUrl = '/api/games/g1/modes/mode-team';

      beforeEach(() => {
        user.set({ ...me, isAdmin: true });
        harness.detectChanges();
      });

      async function confirm(dialog: HTMLElement): Promise<void> {
        dialog.querySelector<HTMLButtonElement>('.btn-danger')!.click();
        await settle();
      }

      async function answerDelete(url: string, status = 204, body: object | null = null) {
        http
          .expectOne({ method: 'DELETE', url })
          .flush(body, { status, statusText: status === 204 ? 'No Content' : 'Fehler' });
        await settle();
      }

      it('render_UserLosesAdmin_HidesButtons', () => {
        expect(compiled.querySelector('[data-testid="delete-game"]')).not.toBeNull();

        user.set(me);
        harness.detectChanges();

        expect(compiled.querySelector('[data-testid="delete-game"]')).toBeNull();
        expect(compiled.querySelector('[data-testid="remove-mode"]')).toBeNull();
      });

      it('removeMode_Confirm_DeletesClickedModeAndStaysOnPage', async () => {
        const dialog = await open('remove-mode');
        expect(dialog.textContent).toContain('„Team“');

        await confirm(dialog);
        await answerDelete(modeUrl);

        expect(TestBed.inject(NgbModal).hasOpenModals()).toBe(false);
        expect(TestBed.inject(Router).url).toBe('/katalog/g1');
      });

      it('deleteGame_Success_NavigatesToCatalog', async () => {
        const dialog = await open('delete-game');
        expect(dialog.textContent).toContain('„Catan“');

        await confirm(dialog);
        await answerDelete(gameUrl);

        expect(TestBed.inject(NgbModal).hasOpenModals()).toBe(false);
        expect(TestBed.inject(Router).url).toBe('/katalog');
      });

      it('deleteGame_Fails_StaysOnPage', async () => {
        await confirm(await open('delete-game'));
        await answerDelete(gameUrl, 500, { title: 'Game.Unexpected', detail: 'Kaputt.' });
        await answer('g1', { game: catan() });

        expect(TestBed.inject(NgbModal).hasOpenModals()).toBe(false);
        expect(TestBed.inject(Router).url).toBe('/katalog/g1');
      });

      it('deleteGame_CatalogChangedBeforeResponse_DoesNotShowNotFound', async () => {
        await confirm(await open('delete-game'));

        live.emitCatalogChanged('g1');
        await settle();

        // Kein Neuladen, also auch kein 404: Die Seite zeigt weiter das Spiel.
        http.expectNone({ method: 'GET', url: gameUrl });
        expect(compiled.querySelector('[data-testid="not-found"]')).toBeNull();
        expect(compiled.querySelector('h1')?.textContent).toContain('Catan');
        await answerDelete(gameUrl);
      });

      it.each([
        { testId: 'delete-game', url: gameUrl },
        { testId: 'remove-mode', url: modeUrl },
      ])('dismiss_WhileSending_KeepsDialogOpen ($testId)', async ({ testId, url }) => {
        const modal = TestBed.inject(NgbModal);
        await confirm(await open(testId));

        // Esc und Klick auf den Hintergrund laufen über denselben Weg (`beforeDismiss`).
        modal.dismissAll();
        await settle();
        expect(modal.hasOpenModals()).toBe(true);

        await answerDelete(url);
        expect(modal.hasOpenModals()).toBe(false);
      });
    });
  });
});
