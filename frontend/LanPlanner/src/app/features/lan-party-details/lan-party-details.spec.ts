import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { LanPartyDto, UserDto } from '../../api/models';
import { CurrentUserService } from '../../core/current-user/current-user.service';
import { FakeLiveService } from '../../core/live/fake-live.service';
import { LiveService } from '../../core/live/live.service';
import { LanPartyDetails } from './lan-party-details';
import { LeaveLanPartyDialog } from './leave-lan-party-dialog';

const me: UserDto = { id: 'user-me', name: 'Alice', isAdmin: false };

function lanParty(id: string, name: string): LanPartyDto {
  return {
    id,
    name,
    start: '2026-12-24',
    end: '2026-12-26',
    isEnded: false,
    votingIsOpen: true,
    participants: [{ userId: 'user-me', name: 'Alice', isModerator: true }],
    proposedGameModeIds: [],
  };
}

/** Fake für `NgbModal`: merkt sich den geöffneten Dialog; `closeOpened`/`dismissOpened` beenden ihn. */
class FakeModal {
  readonly opened: unknown[] = [];
  /** Optionen des zuletzt geöffneten Dialogs. */
  options: { beforeDismiss?: () => boolean | Promise<boolean> } | null = null;
  /** `sending` des zuletzt geöffneten Dialogs, von Tests umschaltbar. */
  readonly sending = signal(false);
  private resolve: (() => void) | null = null;
  private reject: (() => void) | null = null;

  open(
    content: unknown,
    options: { beforeDismiss?: () => boolean | Promise<boolean> },
  ): { componentInstance: object; result: Promise<void> } {
    this.opened.push(content);
    this.options = options;
    const result = new Promise<void>((resolve, reject) => {
      this.resolve = resolve;
      this.reject = reject;
    });
    return { componentInstance: { sending: this.sending }, result };
  }

  closeOpened(): void {
    this.resolve?.();
  }

  dismissOpened(): void {
    this.reject?.();
  }
}

@Component({ template: '<p>Liste</p>' })
class LanPartiesStub {}

describe('LanPartyDetails', () => {
  let http: HttpTestingController;
  let live: FakeLiveService;
  let modal: FakeModal;
  let harness: RouterTestingHarness;

  beforeEach(async () => {
    live = new FakeLiveService();
    modal = new FakeModal();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([
          { path: 'veranstaltungen', component: LanPartiesStub },
          { path: 'veranstaltungen/:id', component: LanPartyDetails },
        ]),
        { provide: LiveService, useValue: live },
        { provide: NgbModal, useValue: modal },
        { provide: CurrentUserService, useValue: { user: signal(me) } },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    harness = await RouterTestingHarness.create();
  });

  afterEach(() => {
    http.verify();
    vi.restoreAllMocks();
  });

  /** Wartet eine Runde, damit Promises (Beitritt, Store) fertig werden, und zeichnet neu. */
  async function settle(): Promise<HTMLElement> {
    // `harness.fixture.whenStable()` wartet nicht auf die Promises von Seite und Store.
    await new Promise((resolve) => setTimeout(resolve));
    harness.detectChanges();
    return harness.routeNativeElement!;
  }

  /** Öffnet die Seite und wartet, bis nach dem Beitritt der GET abgeschickt ist. */
  async function open(id: string): Promise<void> {
    await harness.navigateByUrl(`/veranstaltungen/${id}`);
    await settle();
  }

  /** Beantwortet den offenen GET für `id` und wartet, bis die Seite neu gezeichnet ist. */
  async function answer(
    id: string,
    body: object | null,
    status = 200,
    statusText = 'OK',
  ): Promise<HTMLElement> {
    http
      .expectOne({ method: 'GET', url: `/api/lan-parties/${id}` })
      .flush(body, { status, statusText });
    return settle();
  }

  function button(compiled: HTMLElement, text: string): HTMLButtonElement | undefined {
    return Array.from(compiled.querySelectorAll('button')).find((b) =>
      b.textContent?.includes(text),
    );
  }

  it('open_Page_JoinsGroupBeforeLoading', async () => {
    live.holdJoins = true;

    await open('lp1');
    expect(live.joinCalls).toEqual(['lp1']);
    http.expectNone('/api/lan-parties/lp1');

    live.releaseJoins();
    await settle();
    await answer('lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });
  });

  it('destroy_Page_LeavesGroup', async () => {
    await open('lp1');
    await answer('lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    await harness.navigateByUrl('/veranstaltungen');

    expect(live.leaveCalls).toEqual(['lp1']);
  });

  it('routeChange_OtherId_LeavesOldGroupAndJoinsNew', async () => {
    await open('lp1');
    await answer('lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    await open('lp2');
    await answer('lp2', { lanParty: lanParty('lp2', 'Sommer-LAN') });

    expect(live.leaveCalls).toEqual(['lp1']);
    expect(live.joinCalls).toEqual(['lp1', 'lp2']);
  });

  it('create_WhileLoading_ShowsSpinner', async () => {
    await open('lp1');

    expect(harness.routeNativeElement?.querySelector('.spinner-border')).not.toBeNull();
    await answer('lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });
  });

  it('load_LanParty_ShowsView', async () => {
    await open('lp1');
    const compiled = await answer('lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    expect(compiled.querySelector('app-lan-party-details-view h1')?.textContent).toContain(
      'Winter-LAN',
    );
  });

  it('load_NotFound_ShowsNotFoundTextAndLinkToList', async () => {
    await open('lp1');
    const compiled = await answer('lp1', { title: 'LanParty.NotFound' }, 404, 'Not Found');

    expect(compiled.querySelector('[data-testid="not-found"]')?.textContent).toContain(
      'Veranstaltung nicht gefunden.',
    );
    expect(compiled.querySelector('a')?.getAttribute('href')).toBe('/veranstaltungen');
  });

  it('load_NotAParticipant_ShowsForbiddenTextAndLinkToList', async () => {
    await open('lp1');
    const compiled = await answer('lp1', { title: 'LanParty.NotAParticipant' }, 403, 'Forbidden');

    expect(compiled.querySelector('[data-testid="forbidden"]')?.textContent).toContain(
      'Du nimmst an dieser Veranstaltung nicht teil.',
    );
    expect(compiled.querySelector('a')?.getAttribute('href')).toBe('/veranstaltungen');
  });

  it('load_Failed_RetryButtonLoadsAgain', async () => {
    await open('lp1');
    const compiled = await answer('lp1', { title: 'LanParty.Unexpected' }, 500, 'Error');
    expect(compiled.querySelector('[role="alert"]')?.textContent).toContain(
      'Die Veranstaltung konnte nicht geladen werden.',
    );
    const retry = button(compiled, 'Erneut versuchen');
    expect(retry).toBeDefined();

    retry!.click();
    const reloaded = await answer('lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    expect(reloaded.querySelector('app-lan-party-details-view h1')?.textContent).toContain(
      'Winter-LAN',
    );
  });

  it('lanPartyChanged_SameId_ShowsNewData', async () => {
    await open('lp1');
    await answer('lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    live.emitLanPartyChanged('lp1');
    const compiled = await answer('lp1', { lanParty: lanParty('lp1', 'Winter-LAN 2') });

    expect(compiled.querySelector('app-lan-party-details-view h1')?.textContent).toContain(
      'Winter-LAN 2',
    );
  });

  it('leave_Click_OpensLeaveDialog', async () => {
    await open('lp1');
    const compiled = await answer('lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    button(compiled, 'Verlassen')!.click();

    expect(modal.opened).toEqual([LeaveLanPartyDialog]);
  });

  it('leave_DialogClosed_LeavesGroupWithoutWaitingForDestroy', async () => {
    await open('lp1');
    const compiled = await answer('lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });
    // Navigation abfangen: die Seite bleibt bestehen, also kommt `leaveLanParty` nicht aus dem Aufräumen.
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    button(compiled, 'Verlassen')!.click();

    modal.closeOpened();
    await settle();

    expect(live.leaveCalls).toEqual(['lp1']);
    expect(navigate).toHaveBeenCalledWith(['/veranstaltungen']);
  });

  it('leave_DialogClosed_NavigatesToList', async () => {
    await open('lp1');
    const compiled = await answer('lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });
    button(compiled, 'Verlassen')!.click();

    modal.closeOpened();
    await settle();

    expect(TestBed.inject(Router).url).toBe('/veranstaltungen');
  });

  it('leave_DialogDismissed_StaysOnPage', async () => {
    await open('lp1');
    const compiled = await answer('lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });
    button(compiled, 'Verlassen')!.click();

    modal.dismissOpened();
    await settle();

    expect(live.leaveCalls).toEqual([]);
    expect(TestBed.inject(Router).url).toBe('/veranstaltungen/lp1');
  });

  it('leave_WhileSending_BlocksDismiss', async () => {
    await open('lp1');
    const compiled = await answer('lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });
    button(compiled, 'Verlassen')!.click();
    const beforeDismiss = modal.options!.beforeDismiss!;

    expect(beforeDismiss()).toBe(true);
    modal.sending.set(true);
    expect(beforeDismiss()).toBe(false);
  });
  it('toggleVoting_Open_CallsStoreOpenVoting', async () => {
    await open('lp1');
    const compiled = await answer('lp1', {
      lanParty: { ...lanParty('lp1', 'Winter-LAN'), votingIsOpen: false },
    });

    button(compiled, 'Abstimmung öffnen')!.click();
    await settle();

    http
      .expectOne({ method: 'POST', url: '/api/lan-parties/lp1/voting/open' })
      .flush(null, { status: 204, statusText: 'No Content' });
    await settle();
  });

  it('toggleVoting_Close_CallsStoreCloseVoting', async () => {
    await open('lp1');
    const compiled = await answer('lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    button(compiled, 'Abstimmung schließen')!.click();
    await settle();

    http
      .expectOne({ method: 'POST', url: '/api/lan-parties/lp1/voting/close' })
      .flush(null, { status: 204, statusText: 'No Content' });
    await settle();
  });

  it('toggleVoting_WhileSending_DisablesButton', async () => {
    await open('lp1');
    const compiled = await answer('lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    button(compiled, 'Abstimmung schließen')!.click();
    await settle();
    expect(button(compiled, 'Abstimmung schließen')!.disabled).toBe(true);

    http
      .expectOne({ method: 'POST', url: '/api/lan-parties/lp1/voting/close' })
      .flush(null, { status: 204, statusText: 'No Content' });
    await settle();
    expect(button(compiled, 'Abstimmung schließen')!.disabled).toBe(false);
  });
});
