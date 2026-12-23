import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { createEnvironmentInjector, EnvironmentInjector } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { LanPartyDto, RankingEntryDto } from '../../api/models';
import { FALLBACK_ERROR_TEXT, ErrorService } from '../../core/errors/error.service';
import { FakeLiveService } from '../../core/live/fake-live.service';
import { LiveService } from '../../core/live/live.service';
import { LanPartyDetailsStore } from './lan-party-details.store';
import { VOTE_DOWN, VOTE_UP } from './lan-party-proposal-list';
import {
  ALREADY_PROPOSED_TEXT,
  ALREADY_VETOED_TEXT,
  ALREADY_VOTED_TEXT,
  GAME_MODE_NOT_FOUND_TEXT,
  LanPartyProposalsStore,
  NOT_PROPOSED_TEXT,
  NOT_VETOED_TEXT,
  NOT_VOTED_TEXT,
  PROPOSAL_NOT_A_MODERATOR_TEXT,
  PROPOSAL_NOT_A_PARTICIPANT_TEXT,
  PROPOSAL_VOTING_NOT_OPEN_TEXT,
} from './lan-party-proposals.store';

function lanPartyUrl(id: string): string {
  return `/api/lan-parties/${id}`;
}

function rankingUrl(id: string): string {
  return `${lanPartyUrl(id)}/ranking`;
}

function proposalUrl(id: string, gameModeId: string): string {
  return `${lanPartyUrl(id)}/proposals/${gameModeId}`;
}

function myVoteUrl(id: string, gameModeId: string): string {
  return `${proposalUrl(id, gameModeId)}/my-vote`;
}

function myVetoUrl(id: string): string {
  return `${lanPartyUrl(id)}/my-veto`;
}

function entry(
  gameModeId: string,
  gameName: string | null,
  gameModeName: string | null,
  myVote: number | null = null,
): RankingEntryDto {
  return {
    gameModeId,
    gameName,
    gameModeName,
    averageStars: null,
    ratingCount: 0,
    ownerCount: 0,
    participantCount: 1,
    isInLibrary: gameName !== null,
    score: 0,
    upVotes: 0,
    downVotes: 0,
    vetoCount: 0,
    myVote,
    vetoedByMe: false,
  };
}

function lanParty(id: string): LanPartyDto {
  return {
    id,
    name: 'Winter-LAN',
    start: '2026-12-24',
    end: '2026-12-26',
    isEnded: false,
    votingIsOpen: true,
    participants: [{ userId: 'user-me', name: 'Alice', isModerator: true }],
    proposedGameModeIds: [],
  };
}

describe('LanPartyProposalsStore', () => {
  let http: HttpTestingController;
  let errors: ErrorService;
  let live: FakeLiveService;
  /** Eigener Injector für beide Stores, wie die Seite sie über `providers` bekommt. */
  let storeInjector: EnvironmentInjector;
  let store: LanPartyProposalsStore;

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
      [LanPartyDetailsStore, LanPartyProposalsStore],
      TestBed.inject(EnvironmentInjector),
    );
    store = storeInjector.get(LanPartyProposalsStore);
  });

  afterEach(() => http.verify());

  /** Beantwortet den offenen GET des Rankings für `id` und wartet, bis `done` fertig ist. */
  async function answer(
    done: Promise<void>,
    id: string,
    body: object | null,
    status = 200,
    statusText = 'OK',
  ): Promise<void> {
    http.expectOne({ method: 'GET', url: rankingUrl(id) }).flush(body, { status, statusText });
    await done;
  }

  /** Lädt `entries` für `lp1`, damit Aktionen eine Id haben. */
  async function loaded(entries: RankingEntryDto[] = []): Promise<void> {
    await answer(store.load('lp1'), 'lp1', { entries });
  }

  /** Beantwortet einen offenen PUT oder DELETE auf den Vorschlag und liefert das Ergebnis. */
  async function answerProposal(
    done: Promise<boolean>,
    method: 'PUT' | 'DELETE',
    gameModeId: string,
    body: object | null,
    status = 204,
    statusText = 'No Content',
  ): Promise<boolean> {
    http
      .expectOne({ method, url: proposalUrl('lp1', gameModeId) })
      .flush(body === null ? null : JSON.stringify(body), { status, statusText });
    return done;
  }

  /** Beantwortet den offenen Aufruf `method` auf `url`, liefert das Ergebnis und den gesendeten Body. */
  async function answerAction(
    done: Promise<boolean>,
    method: 'POST' | 'PUT' | 'DELETE',
    url: string,
    error: { code: string; status: number; statusText: string } | null = null,
  ): Promise<{ ok: boolean; body: unknown }> {
    const request = http.expectOne({ method, url });
    const body = request.request.body;
    if (error === null) {
      request.flush(null, { status: 204, statusText: 'No Content' });
    } else {
      request.flush(JSON.stringify({ title: error.code, detail: 'x' }), {
        status: error.status,
        statusText: error.statusText,
      });
    }
    return { ok: await done, body };
  }

  /** Erwartet das Neuladen von Vorschlägen und Details nach einem Fehler und beantwortet beides. */
  function expectReloadOfBoth(): void {
    http.expectOne({ method: 'GET', url: rankingUrl('lp1') }).flush({ entries: [] });
    http.expectOne({ method: 'GET', url: lanPartyUrl('lp1') }).flush({ lanParty: lanParty('lp1') });
  }

  function toastTexts(): string[] {
    return errors.messages().map((m) => m.text);
  }

  it('load_Ok_ShowsEntries', async () => {
    const entries = [entry('m1', 'Catan', 'Standard'), entry('m2', null, null)];

    await loaded(entries);

    expect(store.state()).toEqual({ kind: 'ready', entries });
  });

  it('load_Empty_ShowsEmpty', async () => {
    await loaded([]);

    expect(store.state()).toEqual({ kind: 'ready', entries: [] });
  });

  it('load_ServerError_ShowsFailed', async () => {
    await answer(
      store.load('lp1'),
      'lp1',
      { title: 'LanParty.Unexpected', detail: 'Datenbank weg.' },
      500,
      'Error',
    );

    expect(store.state()).toEqual({ kind: 'failed' });
    expect(toastTexts()).toEqual(['Datenbank weg.']);
  });

  it('load_NotAParticipant_FailsWithoutToast', async () => {
    await answer(store.load('lp1'), 'lp1', { title: 'LanParty.NotAParticipant' }, 403, 'Forbidden');

    expect(store.state()).toEqual({ kind: 'failed' });
    expect(errors.messages()).toEqual([]);
  });

  it('load_ForbiddenOtherCode_ShowsToast', async () => {
    await answer(
      store.load('lp1'),
      'lp1',
      { title: 'LanParty.Other', detail: 'Verboten.' },
      403,
      'Forbidden',
    );

    expect(store.state()).toEqual({ kind: 'failed' });
    expect(toastTexts()).toEqual(['Verboten.']);
  });

  it('load_NotFound_FailsWithoutToast', async () => {
    await answer(store.load('lp1'), 'lp1', { title: 'LanParty.NotFound' }, 404, 'Not Found');

    expect(store.state()).toEqual({ kind: 'failed' });
    expect(errors.messages()).toEqual([]);
  });

  it('load_SilentReloadFails_KeepsOldDataAndShowsToast', async () => {
    const entries = [entry('m1', 'Catan', 'Standard')];
    await loaded(entries);

    const reload = store.load('lp1');
    expect(store.state().kind).toBe('ready');
    await answer(reload, 'lp1', { title: 'LanParty.Unexpected', detail: 'Kaputt.' }, 500, 'Error');

    expect(store.state()).toEqual({ kind: 'ready', entries });
    expect(toastTexts()).toEqual(['Kaputt.']);
  });

  it('load_OlderResponseArrivesLast_KeepsNewerData', async () => {
    const first = store.load('lp1');
    const second = store.load('lp1');
    const [firstRequest, secondRequest] = http.match(rankingUrl('lp1'));

    secondRequest.flush({ entries: [entry('m2', 'Neu', 'Standard')] });
    await second;
    firstRequest.flush({ entries: [entry('m1', 'Alt', 'Standard')] });
    await first;

    expect(store.state()).toEqual({ kind: 'ready', entries: [entry('m2', 'Neu', 'Standard')] });
  });

  it('lanPartyChanged_SameLanParty_LoadsAgainSilently', async () => {
    await loaded([entry('m1', 'Catan', 'Standard')]);

    live.emitLanPartyChanged('lp1');

    expect(store.state().kind).toBe('ready');
    const fresh = [entry('m2', 'Doom', 'Deathmatch')];
    http.expectOne({ method: 'GET', url: rankingUrl('lp1') }).flush({ entries: fresh });
    await Promise.resolve();
    await Promise.resolve();
    expect(store.state()).toEqual({ kind: 'ready', entries: fresh });
  });

  it('lanPartyChanged_OtherLanParty_DoesNotLoad', async () => {
    await loaded();

    live.emitLanPartyChanged('lp2');

    http.expectNone(rankingUrl('lp1'));
    http.expectNone(rankingUrl('lp2'));
  });

  it('reconnected_LoadsAgainSilently', async () => {
    await loaded([entry('m1', 'Catan', 'Standard')]);

    live.emitReconnected();

    expect(store.state().kind).toBe('ready');
    http.expectOne({ method: 'GET', url: rankingUrl('lp1') }).flush({ entries: [] });
  });

  it('destroy_LanPartyChanged_DoesNotLoad', async () => {
    await loaded();

    storeInjector.destroy();
    live.emitLanPartyChanged('lp1');

    http.expectNone(rankingUrl('lp1'));
  });

  it('catalogChanged_LanPartyLoaded_LoadsAgainSilently', async () => {
    await loaded([entry('m1', 'Catan', 'Standard')]);

    live.emitCatalogChanged('g1');

    expect(store.state().kind).toBe('ready');
    const fresh = [entry('m1', 'Catan Neu', 'Standard')];
    http.expectOne({ method: 'GET', url: rankingUrl('lp1') }).flush({ entries: fresh });
    await Promise.resolve();
    await Promise.resolve();
    expect(store.state()).toEqual({ kind: 'ready', entries: fresh });
  });

  it('catalogChanged_NoLanPartyLoaded_DoesNotLoad', () => {
    live.emitCatalogChanged('g1');

    http.expectNone(rankingUrl('lp1'));
  });

  it('catalogChanged_AfterDestroy_DoesNotLoad', async () => {
    await loaded();

    storeInjector.destroy();
    live.emitCatalogChanged('g1');

    http.expectNone(rankingUrl('lp1'));
  });

  it('propose_Ok_CallsEndpointWithoutReload', async () => {
    await loaded();

    const proposed = await answerProposal(store.propose('m1'), 'PUT', 'm1', null);

    expect(proposed).toBe(true);
    http.expectNone(rankingUrl('lp1'));
    http.expectNone(lanPartyUrl('lp1'));
    expect(errors.messages()).toEqual([]);
  });

  it('propose_AlreadyProposed_ShowsToastAndLoadsAgain', async () => {
    await loaded();

    const proposed = await answerProposal(
      store.propose('m1'),
      'PUT',
      'm1',
      { title: 'LanParty.GameModeAlreadyProposed', detail: 'Already.' },
      409,
      'Conflict',
    );

    expect(proposed).toBe(false);
    expect(toastTexts()).toEqual([ALREADY_PROPOSED_TEXT]);
    expectReloadOfBoth();
  });

  it('propose_VotingNotOpen_ShowsToastAndLoadsAgain', async () => {
    await loaded();

    const proposed = await answerProposal(
      store.propose('m1'),
      'PUT',
      'm1',
      { title: 'LanParty.VotingNotOpen', detail: 'Closed.' },
      409,
      'Conflict',
    );

    expect(proposed).toBe(false);
    expect(toastTexts()).toEqual([PROPOSAL_VOTING_NOT_OPEN_TEXT]);
    expectReloadOfBoth();
  });

  it('propose_GameModeNotFound_ShowsToastAndLoadsAgain', async () => {
    await loaded();

    const proposed = await answerProposal(
      store.propose('m1'),
      'PUT',
      'm1',
      { title: 'Game.ModeNotFound', detail: 'Not found.' },
      404,
      'Not Found',
    );

    expect(proposed).toBe(false);
    expect(toastTexts()).toEqual([GAME_MODE_NOT_FOUND_TEXT]);
    expectReloadOfBoth();
  });

  it('propose_NotAParticipant_ShowsToastAndLoadsAgain', async () => {
    await loaded();

    const proposed = await answerProposal(
      store.propose('m1'),
      'PUT',
      'm1',
      { title: 'LanParty.NotAParticipant', detail: 'No.' },
      403,
      'Forbidden',
    );

    expect(proposed).toBe(false);
    expect(toastTexts()).toEqual([PROPOSAL_NOT_A_PARTICIPANT_TEXT]);
    expectReloadOfBoth();
  });

  it('propose_ServerError_ShowsDefaultToastAndLoadsAgain', async () => {
    await loaded();

    const proposed = await answerProposal(store.propose('m1'), 'PUT', 'm1', null, 500, 'Error');

    expect(proposed).toBe(false);
    expect(toastTexts()).toEqual([FALLBACK_ERROR_TEXT]);
    expectReloadOfBoth();
  });

  it('propose_BeforeLoad_Throws', async () => {
    await expect(store.propose('m1')).rejects.toThrow('propose vor load aufgerufen.');
  });

  it('remove_Ok_CallsEndpointWithoutReload', async () => {
    await loaded([entry('m1', 'Catan', 'Standard')]);

    const removed = await answerProposal(store.remove('m1'), 'DELETE', 'm1', null);

    expect(removed).toBe(true);
    http.expectNone(rankingUrl('lp1'));
    http.expectNone(lanPartyUrl('lp1'));
    expect(errors.messages()).toEqual([]);
  });

  it('remove_NotAModerator_ShowsToastAndLoadsAgain', async () => {
    await loaded();

    const removed = await answerProposal(
      store.remove('m1'),
      'DELETE',
      'm1',
      { title: 'LanParty.NotAModerator', detail: 'No.' },
      403,
      'Forbidden',
    );

    expect(removed).toBe(false);
    expect(toastTexts()).toEqual([PROPOSAL_NOT_A_MODERATOR_TEXT]);
    expectReloadOfBoth();
  });

  it('remove_VotingNotOpen_ShowsToastAndLoadsAgain', async () => {
    await loaded();

    const removed = await answerProposal(
      store.remove('m1'),
      'DELETE',
      'm1',
      { title: 'LanParty.VotingNotOpen', detail: 'Closed.' },
      409,
      'Conflict',
    );

    expect(removed).toBe(false);
    expect(toastTexts()).toEqual([PROPOSAL_VOTING_NOT_OPEN_TEXT]);
    expectReloadOfBoth();
  });

  it('remove_GameModeNotProposed_ShowsToastAndLoadsAgain', async () => {
    await loaded();

    const removed = await answerProposal(
      store.remove('m1'),
      'DELETE',
      'm1',
      { title: 'LanParty.GameModeNotProposed', detail: 'Gone.' },
      404,
      'Not Found',
    );

    expect(removed).toBe(false);
    expect(toastTexts()).toEqual([NOT_PROPOSED_TEXT]);
    expectReloadOfBoth();
  });

  it('removingId_DuringCall_IsSet', async () => {
    await loaded();

    const removing = store.remove('m1');
    expect(store.removingId()).toBe('m1');
    await answerProposal(removing, 'DELETE', 'm1', null);

    expect(store.removingId()).toBeNull();
  });

  it('removingId_AfterError_IsNull', async () => {
    await loaded();

    const removing = store.remove('m1');
    expect(store.removingId()).toBe('m1');
    await answerProposal(removing, 'DELETE', 'm1', null, 500, 'Error');

    expect(store.removingId()).toBeNull();
    expectReloadOfBoth();
  });

  it('vote_NoVote_CallsCastWithDirection', async () => {
    await loaded([entry('m1', 'Catan', 'Standard')]);

    const result = await answerAction(store.vote('m1', VOTE_DOWN), 'POST', myVoteUrl('lp1', 'm1'));

    expect(result.ok).toBe(true);
    expect(result.body).toEqual({ voteDirection: VOTE_DOWN });
  });

  it('vote_SameDirection_CallsRemove', async () => {
    await loaded([entry('m1', 'Catan', 'Standard', VOTE_UP)]);

    const result = await answerAction(store.vote('m1', VOTE_UP), 'DELETE', myVoteUrl('lp1', 'm1'));

    expect(result.ok).toBe(true);
  });

  it('vote_OtherDirection_CallsChange', async () => {
    await loaded([entry('m1', 'Catan', 'Standard', VOTE_UP)]);

    const result = await answerAction(store.vote('m1', VOTE_DOWN), 'PUT', myVoteUrl('lp1', 'm1'));

    expect(result.ok).toBe(true);
  });

  it('vote_Success_DoesNotReload', async () => {
    await loaded([entry('m1', 'Catan', 'Standard')]);

    await answerAction(store.vote('m1', VOTE_UP), 'POST', myVoteUrl('lp1', 'm1'));

    http.expectNone(rankingUrl('lp1'));
    http.expectNone(lanPartyUrl('lp1'));
    expect(errors.messages()).toEqual([]);
  });

  it('vote_Fails_ShowsToastAndReloadsBoth', async () => {
    await loaded([entry('m1', 'Catan', 'Standard')]);

    const result = await answerAction(store.vote('m1', VOTE_UP), 'POST', myVoteUrl('lp1', 'm1'), {
      code: 'LanParty.VotingNotOpen',
      status: 409,
      statusText: 'Conflict',
    });

    expect(result.ok).toBe(false);
    expect(toastTexts()).toEqual([PROPOSAL_VOTING_NOT_OPEN_TEXT]);
    expectReloadOfBoth();
  });

  it('vote_WhileSending_SetsBusyId', async () => {
    await loaded([entry('m1', 'Catan', 'Standard')]);

    const voting = store.vote('m1', VOTE_UP);

    expect(store.busyId()).toBe('m1');
    await answerAction(voting, 'POST', myVoteUrl('lp1', 'm1'));
  });

  it('vote_Done_ClearsBusyId', async () => {
    await loaded([entry('m1', 'Catan', 'Standard')]);

    await answerAction(store.vote('m1', VOTE_UP), 'POST', myVoteUrl('lp1', 'm1'));

    expect(store.busyId()).toBeNull();
  });

  it('vote_Fails_ClearsBusyId', async () => {
    await loaded([entry('m1', 'Catan', 'Standard')]);

    await answerAction(store.vote('m1', VOTE_UP), 'POST', myVoteUrl('lp1', 'm1'), {
      code: 'Unknown',
      status: 500,
      statusText: 'Error',
    });

    expect(store.busyId()).toBeNull();
    expectReloadOfBoth();
  });

  it('vote_BeforeLoad_Throws', async () => {
    await expect(store.vote('m1', VOTE_UP)).rejects.toThrow('vote vor load aufgerufen.');
  });

  it('castVeto_CallsCastWithGameModeId', async () => {
    await loaded([entry('m1', 'Catan', 'Standard')]);

    const vetoing = store.castVeto('m1');
    expect(store.busyId()).toBe('m1');
    const result = await answerAction(vetoing, 'PUT', myVetoUrl('lp1'));

    expect(result.ok).toBe(true);
    expect(result.body).toEqual({ gameModeId: 'm1' });
    expect(store.busyId()).toBeNull();
    http.expectNone(rankingUrl('lp1'));
  });

  it('castVeto_Fails_ShowsToastAndReloadsBoth', async () => {
    await loaded([entry('m1', 'Catan', 'Standard')]);

    const result = await answerAction(store.castVeto('m1'), 'PUT', myVetoUrl('lp1'), {
      code: 'LanParty.UserAlreadyVetoed',
      status: 409,
      statusText: 'Conflict',
    });

    expect(result.ok).toBe(false);
    expect(toastTexts()).toEqual([ALREADY_VETOED_TEXT]);
    expectReloadOfBoth();
  });

  it('removeVeto_CallsRemove', async () => {
    await loaded([entry('m1', null, null)]);

    const removing = store.removeVeto('m1');
    expect(store.busyId()).toBe('m1');
    const result = await answerAction(removing, 'DELETE', myVetoUrl('lp1'));

    expect(result.ok).toBe(true);
    expect(store.busyId()).toBeNull();
    http.expectNone(rankingUrl('lp1'));
  });

  it('removeVeto_Fails_ShowsToastAndReloadsBoth', async () => {
    await loaded([entry('m1', 'Catan', 'Standard')]);

    const result = await answerAction(store.removeVeto('m1'), 'DELETE', myVetoUrl('lp1'), {
      code: 'LanParty.NotVetoed',
      status: 409,
      statusText: 'Conflict',
    });

    expect(result.ok).toBe(false);
    expect(toastTexts()).toEqual([NOT_VETOED_TEXT]);
    expectReloadOfBoth();
  });

  it('failed_AlreadyVoted_ShowsOwnText', async () => {
    await loaded([entry('m1', 'Catan', 'Standard')]);

    await answerAction(store.vote('m1', VOTE_UP), 'POST', myVoteUrl('lp1', 'm1'), {
      code: 'LanParty.AlreadyVoted',
      status: 409,
      statusText: 'Conflict',
    });

    expect(toastTexts()).toEqual([ALREADY_VOTED_TEXT]);
    expectReloadOfBoth();
  });

  it('failed_NotVoted_ShowsOwnText', async () => {
    await loaded([entry('m1', 'Catan', 'Standard', VOTE_UP)]);

    await answerAction(store.vote('m1', VOTE_UP), 'DELETE', myVoteUrl('lp1', 'm1'), {
      code: 'LanParty.NotVoted',
      status: 409,
      statusText: 'Conflict',
    });

    expect(toastTexts()).toEqual([NOT_VOTED_TEXT]);
    expectReloadOfBoth();
  });
});
