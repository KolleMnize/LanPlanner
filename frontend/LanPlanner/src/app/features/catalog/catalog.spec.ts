import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { NgbModal, NgbModalOptions } from '@ng-bootstrap/ng-bootstrap';
import { GameCatalogItemDto } from '../../api/models';
import { FakeLiveService } from '../../core/live/fake-live.service';
import { LiveService } from '../../core/live/live.service';
import { Catalog } from './catalog';
import { CatalogStore } from './catalog.store';
import { CreateGameDialog } from './create-game-dialog';

/** Fake für `NgbModal`: merkt sich die Aufrufe. */
class FakeModal {
  readonly calls: { content: unknown; options: NgbModalOptions | undefined }[] = [];

  /** Stellt den geöffneten Dialog dar; `sending` lässt sich setzen. */
  readonly componentInstance = { sending: signal(false) };

  open(content: unknown, options?: NgbModalOptions) {
    this.calls.push({ content, options });
    return {
      result: new Promise<void>(() => undefined),
      componentInstance: this.componentInstance,
    };
  }
}

const CATALOG_URL = '/api/games';
const catan: GameCatalogItemDto = {
  id: 'id-catan',
  name: 'Catan',
  averageStars: 4,
  ratingCount: 1,
  ownerCount: 1,
  gameModeCount: 1,
  isOwnedByMe: false,
};

describe('Catalog', () => {
  let http: HttpTestingController;
  let fixture: ComponentFixture<Catalog>;
  let live: FakeLiveService;
  let modal: FakeModal;

  beforeEach(() => {
    live = new FakeLiveService();
    modal = new FakeModal();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: LiveService, useValue: live },
        { provide: NgbModal, useValue: modal },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(Catalog);
  });

  afterEach(() => http.verify());

  /** Beantwortet den offenen Katalog-Aufruf und wartet, bis die Seite neu gezeichnet ist. */
  async function answer(
    body: object | null,
    status = 200,
    statusText = 'OK',
  ): Promise<HTMLElement> {
    http.expectOne({ method: 'GET', url: CATALOG_URL }).flush(body, { status, statusText });
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  it('create_WhileLoading_ShowsSpinner', async () => {
    await fixture.whenStable();

    expect((fixture.nativeElement as HTMLElement).querySelector('.spinner-border')).not.toBeNull();
    http.expectOne(CATALOG_URL).flush({ games: [] });
  });

  it('load_NoGames_ShowsEmptyText', async () => {
    const compiled = await answer({ games: [] });

    expect(compiled.querySelector('[data-testid="empty"]')?.textContent).toContain(
      'Noch keine Spiele.',
    );
    expect(compiled.querySelector('table')).toBeNull();
  });

  it('load_Games_ShowsTable', async () => {
    const compiled = await answer({ games: [catan] });

    expect(compiled.querySelector('tbody tr td')?.textContent).toContain('Catan');
  });

  it('load_Failed_RetryButtonLoadsAgain', async () => {
    const compiled = await answer({ title: 'Game.Unexpected' }, 500, 'Error');
    expect(compiled.querySelector('[role="alert"]')?.textContent).toContain(
      'Der Katalog konnte nicht geladen werden.',
    );
    const retry = Array.from(compiled.querySelectorAll('button')).find((b) =>
      b.textContent?.includes('Erneut versuchen'),
    );
    expect(retry).toBeDefined();

    retry!.click();
    const reloaded = await answer({ games: [catan] });

    expect(reloaded.querySelector('tbody tr td')?.textContent).toContain('Catan');
  });

  it('retry_ButtonGone_FocusesHeading', async () => {
    const compiled = await answer({ title: 'Game.Unexpected' }, 500, 'Error');
    document.body.appendChild(compiled);

    const retry = compiled.querySelector<HTMLButtonElement>('[role="alert"] button')!;
    retry.focus();
    retry.click();
    await answer({ games: [catan] });

    expect(document.activeElement).toBe(compiled.querySelector('h1'));
    compiled.remove();
  });

  it('destroy_ThenSignals_DoesNotLoadAgain', async () => {
    await answer({ games: [catan] });

    fixture.destroy();
    live.emitCatalogChanged('id-catan');
    live.emitReconnected();

    http.expectNone(CATALOG_URL);
  });

  it('createGameButton_Click_OpensDialogWithStoreOfPage', async () => {
    const compiled = await answer({ games: [] });
    const button = Array.from(compiled.querySelectorAll('button')).find((b) =>
      b.textContent?.includes('Spiel anlegen'),
    );

    button!.click();

    expect(modal.calls.length).toBe(1);
    expect(modal.calls[0].content).toBe(CreateGameDialog);
    expect(modal.calls[0].options?.injector?.get(CatalogStore)).toBe(
      fixture.debugElement.injector.get(CatalogStore),
    );
  });

  it('createGameDialog_DismissWhileSending_IsPrevented', async () => {
    const compiled = await answer({ games: [] });
    Array.from(compiled.querySelectorAll('button'))
      .find((b) => b.textContent?.includes('Spiel anlegen'))!
      .click();
    const beforeDismiss = modal.calls[0].options!.beforeDismiss!;

    expect(beforeDismiss()).toBe(true);
    modal.componentInstance.sending.set(true);
    expect(beforeDismiss()).toBe(false);
  });
});
