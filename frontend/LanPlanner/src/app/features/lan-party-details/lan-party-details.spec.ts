import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component, Injector, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { LanPartyDto, RankingEntryDto, UserDto } from '../../api/models';
import { CurrentUserService } from '../../core/current-user/current-user.service';
import { FakeLiveService } from '../../core/live/fake-live.service';
import { LiveService } from '../../core/live/live.service';
import { ConfirmModerationDialog, MODERATION_TARGET } from './confirm-moderation-dialog';
import { EDIT_LAN_PARTY_TARGET, EditLanPartyDialog } from './edit-lan-party-dialog';
import { LanPartyDetails } from './lan-party-details';
import { LanPartyDetailsStore } from './lan-party-details.store';
import { LeaveLanPartyDialog } from './leave-lan-party-dialog';
import { ProposeGameModeDialog } from './propose-game-mode-dialog';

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

function entry(gameModeId: string, gameName: string, gameModeName: string): RankingEntryDto {
  return {
    gameModeId,
    gameName,
    gameModeName,
    averageStars: null,
    ratingCount: 0,
    ownerCount: 0,
    participantCount: 1,
    isInLibrary: true,
    score: 0,
    upVotes: 0,
    downVotes: 0,
    vetoCount: 0,
    myVote: null,
    vetoedByMe: false,
  };
}

/** Fake für `NgbModal`: merkt sich den geöffneten Dialog; `closeOpened`/`dismissOpened` beenden ihn. */
class FakeModal {
  readonly opened: unknown[] = [];
  /** Optionen des zuletzt geöffneten Dialogs. */
  options: { injector?: Injector; beforeDismiss?: () => boolean | Promise<boolean> } | null = null;
  /** `sending` des zuletzt geöffneten Dialogs, von Tests umschaltbar. */
  readonly sending = signal(false);
  private resolve: (() => void) | null = null;
  private reject: (() => void) | null = null;

  open(
    content: unknown,
    options: { injector?: Injector; beforeDismiss?: () => boolean | Promise<boolean> },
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

  /**
   * Beantwortet den offenen GET für `id` und wartet, bis die Seite neu gezeichnet ist.
   * Offene GETs der Vorschläge (Ranking) für `id` bekommen `entries`.
   */
  async function answer(
    id: string,
    body: object | null,
    status = 200,
    statusText = 'OK',
    entries: RankingEntryDto[] = [],
  ): Promise<HTMLElement> {
    http
      .expectOne({ method: 'GET', url: `/api/lan-parties/${id}` })
      .flush(body, { status, statusText });
    http
      .match({ method: 'GET', url: `/api/lan-parties/${id}/ranking` })
      .forEach((request) => request.flush({ entries }));
    return settle();
  }

  /** Öffnet `lp1` mit `overrides` und `entries` und liefert die gezeichnete Seite. */
  async function openReady(
    overrides: Partial<LanPartyDto> = {},
    entries: RankingEntryDto[] = [],
  ): Promise<HTMLElement> {
    await open('lp1');
    return answer(
      'lp1',
      { lanParty: { ...lanParty('lp1', 'Winter-LAN'), ...overrides } },
      200,
      'OK',
      entries,
    );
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

  it.each([
    { status: 404, title: 'LanParty.NotFound' },
    { status: 403, title: 'LanParty.NotAParticipant' },
  ])('leaveButton_NotFoundOrForbidden_IsHidden ($status)', async ({ status, title }) => {
    await open('lp1');
    const compiled = await answer('lp1', { title }, status, 'Error');

    const texts = Array.from(compiled.querySelectorAll('button'), (b) => b.textContent?.trim());
    expect(texts).not.toContain('Verlassen');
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

  it('edit_Click_OpensDialogWithCurrentValuesAndPageStore', async () => {
    const compiled = await openReady();

    button(compiled, 'Bearbeiten')!.click();

    expect(modal.opened).toEqual([EditLanPartyDialog]);
    const injector = modal.options!.injector!;
    expect(injector.get(EDIT_LAN_PARTY_TARGET)).toEqual({
      name: 'Winter-LAN',
      start: '2026-12-24',
      end: '2026-12-26',
    });
    const state = injector.get(LanPartyDetailsStore).state();
    expect(state.kind === 'ready' && state.lanParty.id).toBe('lp1');
  });

  it('editDialog_WhileSending_BlocksDismiss', async () => {
    const compiled = await openReady();
    button(compiled, 'Bearbeiten')!.click();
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

  it('load_LanParty_LoadsProposalsAndShowsList', async () => {
    const compiled = await openReady({}, [entry('m1', 'Catan', 'Standard')]);

    expect(compiled.querySelector('[data-testid="proposal-label"]')?.textContent?.trim()).toBe(
      'Catan (Standard)',
    );
  });

  it('proposals_LoadFails_ShowsFailedText', async () => {
    await open('lp1');
    http.expectOne('/api/lan-parties/lp1').flush({ lanParty: lanParty('lp1', 'Winter-LAN') });
    http
      .expectOne('/api/lan-parties/lp1/ranking')
      .flush({ title: 'LanParty.Unexpected' }, { status: 500, statusText: 'Error' });
    const compiled = await settle();

    expect(compiled.querySelector('[data-testid="proposals-failed"]')).not.toBeNull();
  });

  it('proposeButton_VotingOpen_IsShown', async () => {
    const compiled = await openReady({ votingIsOpen: true });

    expect(compiled.querySelector('[data-testid="propose"]')).not.toBeNull();
  });

  it('proposeButton_VotingClosed_IsHidden', async () => {
    const compiled = await openReady({ votingIsOpen: false });

    expect(compiled.querySelector('[data-testid="propose"]')).toBeNull();
  });

  it('proposeButton_Ended_IsHidden', async () => {
    const compiled = await openReady({ votingIsOpen: true, isEnded: true });

    expect(compiled.querySelector('[data-testid="propose"]')).toBeNull();
  });

  it('proposeButton_Click_OpensProposeDialog', async () => {
    const compiled = await openReady();

    button(compiled, 'Vorschlagen')!.click();

    expect(modal.opened).toEqual([ProposeGameModeDialog]);
  });

  it('proposeDialog_WhileSending_BlocksDismiss', async () => {
    const compiled = await openReady();
    button(compiled, 'Vorschlagen')!.click();
    const beforeDismiss = modal.options!.beforeDismiss!;

    expect(beforeDismiss()).toBe(true);
    modal.sending.set(true);
    expect(beforeDismiss()).toBe(false);
  });

  it('removeButton_Moderator_IsShown', async () => {
    const compiled = await openReady({}, [entry('m1', 'Catan', 'Standard')]);

    expect(compiled.querySelector('[data-testid="remove-proposal"]')).not.toBeNull();
  });

  it('removeButton_NotModerator_IsHidden', async () => {
    const compiled = await openReady(
      { participants: [{ userId: 'user-me', name: 'Alice', isModerator: false }] },
      [entry('m1', 'Catan', 'Standard')],
    );

    expect(compiled.querySelector('[data-testid="remove-proposal"]')).toBeNull();
  });

  it('removeButton_VotingClosed_IsHidden', async () => {
    const compiled = await openReady({ votingIsOpen: false }, [entry('m1', 'Catan', 'Standard')]);

    expect(compiled.querySelector('[data-testid="remove-proposal"]')).toBeNull();
  });

  it('removeButton_Click_CallsRemoveEndpoint', async () => {
    const compiled = await openReady({}, [entry('m1', 'Catan', 'Standard')]);

    compiled.querySelector<HTMLButtonElement>('[data-testid="remove-proposal"]')!.click();
    await settle();

    http
      .expectOne({ method: 'DELETE', url: '/api/lan-parties/lp1/proposals/m1' })
      .flush(null, { status: 204, statusText: 'No Content' });
    await settle();
  });

  it('removeButton_Ended_IsHidden', async () => {
    const compiled = await openReady({ isEnded: true }, [entry('m1', 'Catan', 'Standard')]);

    expect(compiled.querySelector('[data-testid="remove-proposal"]')).toBeNull();
  });

  it('proposals_LoadFails_RetryButtonLoadsAgain', async () => {
    await open('lp1');
    http.expectOne('/api/lan-parties/lp1').flush({ lanParty: lanParty('lp1', 'Winter-LAN') });
    http
      .expectOne('/api/lan-parties/lp1/ranking')
      .flush({ title: 'LanParty.Unexpected' }, { status: 500, statusText: 'Error' });
    const compiled = await settle();

    button(compiled, 'Vorschläge erneut laden')!.click();
    http
      .expectOne('/api/lan-parties/lp1/ranking')
      .flush({ entries: [entry('m1', 'Catan', 'Standard')] });
    const reloaded = await settle();

    expect(reloaded.querySelector('[data-testid="proposals-failed"]')).toBeNull();
    expect(reloaded.querySelector('[data-testid="proposal-label"]')?.textContent?.trim()).toBe(
      'Catan (Standard)',
    );
  });

  it('canVote_VotingOpen_ShowsVoteButtons', async () => {
    const compiled = await openReady({ votingIsOpen: true }, [entry('m1', 'Catan', 'Standard')]);

    expect(compiled.querySelector('[data-testid="vote-up"]')).not.toBeNull();
    expect(compiled.querySelector('[data-testid="cast-veto"]')).not.toBeNull();
  });

  it('canVote_VotingClosed_HidesVoteButtons', async () => {
    const compiled = await openReady({ votingIsOpen: false }, [entry('m1', 'Catan', 'Standard')]);

    expect(compiled.querySelector('[data-testid="vote-up"]')).toBeNull();
    expect(compiled.querySelector('[data-testid="cast-veto"]')).toBeNull();
  });

  it('canVote_Ended_HidesVoteButtons', async () => {
    const compiled = await openReady({ votingIsOpen: true, isEnded: true }, [
      entry('m1', 'Catan', 'Standard'),
    ]);

    expect(compiled.querySelector('[data-testid="vote-up"]')).toBeNull();
    expect(compiled.querySelector('[data-testid="cast-veto"]')).toBeNull();
  });

  it('voteButton_Click_CallsVoteEndpoint', async () => {
    const compiled = await openReady({}, [entry('m1', 'Catan', 'Standard')]);

    compiled.querySelector<HTMLButtonElement>('[data-testid="vote-up"]')!.click();
    await settle();

    const request = http.expectOne({
      method: 'POST',
      url: '/api/lan-parties/lp1/proposals/m1/my-vote',
    });
    expect(request.request.body).toEqual({ voteDirection: 0 });
    request.flush(null, { status: 204, statusText: 'No Content' });
    await settle();
  });

  it('castVeto_Succeeds_FocusesRemoveVetoButton', async () => {
    const compiled = await openReady({}, [entry('m1', 'Catan', 'Standard')]);
    document.body.appendChild(compiled);

    const castVeto = compiled.querySelector<HTMLButtonElement>('[data-testid="cast-veto"]')!;
    castVeto.focus();
    castVeto.click();
    http
      .expectOne({ method: 'PUT', url: '/api/lan-parties/lp1/my-veto' })
      .flush(null, { status: 204, statusText: 'No Content' });
    live.emitLanPartyChanged('lp1');
    await answer('lp1', { lanParty: lanParty('lp1', 'Winter-LAN') }, 200, 'OK', [
      { ...entry('m1', 'Catan', 'Standard'), vetoCount: 1, vetoedByMe: true },
    ]);

    const removeVeto = compiled.querySelector('[data-testid="remove-veto"]');
    expect(removeVeto).not.toBeNull();
    expect(document.activeElement).toBe(removeVeto);
    compiled.remove();
  });

  it('vetoButton_Click_CallsVetoEndpoint', async () => {
    const compiled = await openReady({}, [entry('m1', 'Catan', 'Standard')]);

    compiled.querySelector<HTMLButtonElement>('[data-testid="cast-veto"]')!.click();
    await settle();

    http
      .expectOne({ method: 'PUT', url: '/api/lan-parties/lp1/my-veto' })
      .flush(null, { status: 204, statusText: 'No Content' });
    await settle();
  });

  it('removeVetoButton_Click_CallsRemoveVetoEndpoint', async () => {
    const compiled = await openReady({}, [
      { ...entry('m1', 'Catan', 'Standard'), vetoCount: 1, vetoedByMe: true },
    ]);

    compiled.querySelector<HTMLButtonElement>('[data-testid="remove-veto"]')!.click();
    await settle();

    http
      .expectOne({ method: 'DELETE', url: '/api/lan-parties/lp1/my-veto' })
      .flush(null, { status: 204, statusText: 'No Content' });
    await settle();
  });

  const twoModerators: Partial<LanPartyDto> = {
    votingIsOpen: false,
    participants: [
      { userId: 'user-me', name: 'Alice', isModerator: true },
      { userId: 'u2', name: 'Bob', isModerator: false },
      { userId: 'u3', name: 'Carla', isModerator: true },
    ],
  };

  it.each([
    { action: 'appoint', text: 'Ernennen: Bob', method: 'PUT', userId: 'u2' },
    { action: 'dismiss', text: 'Entlassen: Carla', method: 'DELETE', userId: 'u3' },
  ])('$action_Other_CallsEndpointWithoutDialog', async ({ text, method, userId }) => {
    const compiled = await openReady(twoModerators);

    button(compiled, text)!.click();
    await settle();

    expect(modal.opened).toEqual([]);
    expect(button(compiled, text)!.disabled).toBe(true);
    http
      .expectOne({ method, url: `/api/lan-parties/lp1/moderators/${userId}` })
      .flush(null, { status: 204, statusText: 'No Content' });
    await settle();
    expect(button(compiled, text)!.disabled).toBe(false);
  });

  it('dismiss_Self_OpensDialogWithoutCall', async () => {
    const compiled = await openReady(twoModerators);

    button(compiled, 'Entlassen: Alice')!.click();
    await settle();

    expect(modal.opened).toEqual([ConfirmModerationDialog]);
    expect(modal.options!.injector!.get(MODERATION_TARGET)).toEqual({
      kind: 'dismissSelf',
      userId: 'user-me',
    });
    http.expectNone('/api/lan-parties/lp1/moderators/user-me');
  });

  it('end_Click_OpensDialogWithNameAndPageStoreWithoutCall', async () => {
    const compiled = await openReady(twoModerators);

    button(compiled, 'Veranstaltung beenden')!.click();
    await settle();

    expect(modal.opened).toEqual([ConfirmModerationDialog]);
    const injector = modal.options!.injector!;
    expect(injector.get(MODERATION_TARGET)).toEqual({ kind: 'end', name: 'Winter-LAN' });
    const state = injector.get(LanPartyDetailsStore).state();
    expect(state.kind === 'ready' && state.lanParty.id).toBe('lp1');
    http.expectNone('/api/lan-parties/lp1/end');
  });

  it('moderationDialog_WhileSending_BlocksDismiss', async () => {
    const compiled = await openReady(twoModerators);
    button(compiled, 'Veranstaltung beenden')!.click();
    const beforeDismiss = modal.options!.beforeDismiss!;

    expect(beforeDismiss()).toBe(true);
    modal.sending.set(true);
    expect(beforeDismiss()).toBe(false);
  });
});
