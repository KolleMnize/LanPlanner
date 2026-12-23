import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { createEnvironmentInjector, EnvironmentInjector } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { LanPartyDto } from '../../api/models';
import { CONCURRENTLY_MODIFIED_TEXT, ErrorService } from '../../core/errors/error.service';
import { FakeLiveService } from '../../core/live/fake-live.service';
import { Problem } from '../../core/errors/problem-details';
import { LiveService } from '../../core/live/live.service';
import {
  EDIT_ENDED_TEXT,
  EDIT_NOT_A_MODERATOR_TEXT,
  ENDED_TEXT,
  LAST_MODERATOR_TEXT,
  LanPartyDetailsStore,
  NOT_A_MODERATOR_TEXT,
  VOTING_ALREADY_CLOSED_TEXT,
  VOTING_ALREADY_OPEN_TEXT,
  VOTING_ENDED_TEXT,
  VotingDirection,
} from './lan-party-details.store';

function lanPartyUrl(id: string): string {
  return `/api/lan-parties/${id}`;
}

function participationUrl(id: string): string {
  return `${lanPartyUrl(id)}/my-participation`;
}

function votingUrl(id: string, direction: VotingDirection): string {
  return `${lanPartyUrl(id)}/voting/${direction}`;
}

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

describe('LanPartyDetailsStore', () => {
  let http: HttpTestingController;
  let errors: ErrorService;
  let live: FakeLiveService;
  /** Eigener Injector für den Store, wie die Seite ihn über `providers` bekommt. */
  let storeInjector: EnvironmentInjector;
  let store: LanPartyDetailsStore;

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
      [LanPartyDetailsStore],
      TestBed.inject(EnvironmentInjector),
    );
    store = storeInjector.get(LanPartyDetailsStore);
  });

  afterEach(() => http.verify());

  /** Beantwortet den offenen GET für `id` und wartet, bis `done` fertig ist. */
  async function answer(
    done: Promise<void>,
    id: string,
    body: object | null,
    status = 200,
    statusText = 'OK',
  ): Promise<void> {
    http.expectOne({ method: 'GET', url: lanPartyUrl(id) }).flush(body, { status, statusText });
    await done;
  }

  /** Beantwortet den offenen DELETE für `id` und liefert das Ergebnis von `leave`. */
  async function answerLeave(
    done: Promise<boolean>,
    id: string,
    body: object | null,
    status: number,
    statusText: string,
  ): Promise<boolean> {
    http
      .expectOne({ method: 'DELETE', url: participationUrl(id) })
      .flush(body, { status, statusText });
    return done;
  }

  /** Beantwortet den offenen POST zum Öffnen oder Schließen und liefert das Ergebnis. */
  async function answerVoting(
    done: Promise<boolean>,
    id: string,
    direction: VotingDirection,
    body: object | null,
    status: number,
    statusText: string,
  ): Promise<boolean> {
    http
      .expectOne({ method: 'POST', url: votingUrl(id, direction) })
      .flush(body, { status, statusText });
    return done;
  }

  /** Erwartet das Neuladen nach einem Fehler und beantwortet es. */
  function expectReload(id: string): void {
    http.expectOne({ method: 'GET', url: lanPartyUrl(id) }).flush({
      lanParty: lanParty(id, 'Winter-LAN'),
    });
  }

  it('load_Ok_SetsReady', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    expect(store.state()).toEqual({ kind: 'ready', lanParty: lanParty('lp1', 'Winter-LAN') });
  });

  it('load_NotFound_SetsNotFoundWithoutToast', async () => {
    await answer(store.load('lp1'), 'lp1', { title: 'LanParty.NotFound' }, 404, 'Not Found');

    expect(store.state()).toEqual({ kind: 'notFound' });
    expect(errors.messages()).toEqual([]);
  });

  it('load_NotAParticipant_SetsForbiddenWithoutToast', async () => {
    await answer(
      store.load('lp1'),
      'lp1',
      { title: 'LanParty.NotAParticipant', detail: 'Kein Teilnehmer.' },
      403,
      'Forbidden',
    );

    expect(store.state()).toEqual({ kind: 'forbidden' });
    expect(errors.messages()).toEqual([]);
  });

  it('load_NotAParticipantWithData_SetsForbidden', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    await answer(store.load('lp1'), 'lp1', { title: 'LanParty.NotAParticipant' }, 403, 'Forbidden');

    expect(store.state()).toEqual({ kind: 'forbidden' });
  });

  it('load_ServerError_SetsFailedAndShowsToast', async () => {
    await answer(
      store.load('lp1'),
      'lp1',
      { title: 'LanParty.Unexpected', detail: 'Datenbank weg.' },
      500,
      'Error',
    );

    expect(store.state()).toEqual({ kind: 'failed' });
    expect(errors.messages().map((m) => m.text)).toEqual(['Datenbank weg.']);
  });

  it('load_SilentReloadFails_KeepsOldDataAndShowsToast', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    const reload = store.load('lp1');
    expect(store.state().kind).toBe('ready');
    await answer(reload, 'lp1', { title: 'LanParty.Unexpected', detail: 'Kaputt.' }, 500, 'Error');

    expect(store.state()).toEqual({ kind: 'ready', lanParty: lanParty('lp1', 'Winter-LAN') });
    expect(errors.messages().map((m) => m.text)).toEqual(['Kaputt.']);
  });

  it('load_OlderResponseArrivesLast_KeepsNewerData', async () => {
    const first = store.load('lp1');
    const second = store.load('lp1');
    const [firstRequest, secondRequest] = http.match(lanPartyUrl('lp1'));

    secondRequest.flush({ lanParty: lanParty('lp1', 'Neu') });
    await second;
    firstRequest.flush({ lanParty: lanParty('lp1', 'Alt') });
    await first;

    expect(store.state()).toEqual({ kind: 'ready', lanParty: lanParty('lp1', 'Neu') });
  });

  it('load_OlderErrorArrivesLast_KeepsNewerDataWithoutToast', async () => {
    const first = store.load('lp1');
    const second = store.load('lp1');
    const [firstRequest, secondRequest] = http.match(lanPartyUrl('lp1'));

    secondRequest.flush({ lanParty: lanParty('lp1', 'Neu') });
    await second;
    firstRequest.flush(
      { title: 'LanParty.Unexpected', detail: 'Kaputt.' },
      { status: 500, statusText: 'Error' },
    );
    await first;

    expect(store.state()).toEqual({ kind: 'ready', lanParty: lanParty('lp1', 'Neu') });
    expect(errors.messages()).toEqual([]);
  });

  it('load_OtherLanPartyId_SetsLoading', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    const other = store.load('lp2');

    expect(store.state()).toEqual({ kind: 'loading' });
    await answer(other, 'lp2', { lanParty: lanParty('lp2', 'Sommer-LAN') });
  });

  it('lanPartyChanged_SameId_LoadsAgain', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    live.emitLanPartyChanged('lp1');

    http
      .expectOne({ method: 'GET', url: lanPartyUrl('lp1') })
      .flush({ lanParty: lanParty('lp1', 'Winter-LAN') });
  });

  it('lanPartyChanged_OtherId_DoesNotLoad', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    live.emitLanPartyChanged('lp2');

    http.expectNone(lanPartyUrl('lp1'));
    http.expectNone(lanPartyUrl('lp2'));
  });

  it('reconnected_Received_LoadsAgain', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    live.emitReconnected();

    http
      .expectOne({ method: 'GET', url: lanPartyUrl('lp1') })
      .flush({ lanParty: lanParty('lp1', 'Winter-LAN') });
  });

  it('reconnected_BeforeFirstLoad_DoesNotLoad', () => {
    live.emitReconnected();

    http.expectNone(() => true);
  });

  it('destroy_ThenSignals_DoesNotLoadAgain', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    storeInjector.destroy();
    live.emitLanPartyChanged('lp1');
    live.emitReconnected();

    http.expectNone(lanPartyUrl('lp1'));
  });

  it('leave_Ok_DeletesParticipationAndReturnsTrue', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    const left = await answerLeave(store.leave(), 'lp1', null, 204, 'No Content');

    expect(left).toBe(true);
    expect(errors.messages()).toEqual([]);
    http.expectNone(lanPartyUrl('lp1'));
  });

  it('leave_LastModerator_ShowsOwnTextReturnsFalseAndLoadsAgain', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    const left = await answerLeave(
      store.leave(),
      'lp1',
      { title: 'LanParty.LastModerator', detail: 'Letzter Moderator.' },
      409,
      'Conflict',
    );

    expect(left).toBe(false);
    expect(errors.messages().map((m) => m.text)).toEqual([LAST_MODERATOR_TEXT]);
    http.expectOne({ method: 'GET', url: lanPartyUrl('lp1') }).flush({
      lanParty: lanParty('lp1', 'Winter-LAN'),
    });
  });

  it('leave_Ended_ShowsOwnTextReturnsFalseAndLoadsAgain', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    const left = await answerLeave(
      store.leave(),
      'lp1',
      { title: 'LanParty.Ended', detail: 'Beendet.' },
      409,
      'Conflict',
    );

    expect(left).toBe(false);
    expect(errors.messages().map((m) => m.text)).toEqual([ENDED_TEXT]);
    http.expectOne({ method: 'GET', url: lanPartyUrl('lp1') }).flush({
      lanParty: lanParty('lp1', 'Winter-LAN'),
    });
  });

  it('leave_ServerError_ShowsToastAndReturnsFalse', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    const left = await answerLeave(
      store.leave(),
      'lp1',
      { title: 'LanParty.Unexpected', detail: 'Kaputt.' },
      500,
      'Error',
    );

    expect(left).toBe(false);
    expect(errors.messages().map((m) => m.text)).toEqual(['Kaputt.']);
    http.expectOne({ method: 'GET', url: lanPartyUrl('lp1') }).flush({
      lanParty: lanParty('lp1', 'Winter-LAN'),
    });
  });
  it('openVoting_Ok_CallsEndpointWithoutReload', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    const opened = await answerVoting(store.openVoting(), 'lp1', 'open', null, 204, 'No Content');

    expect(opened).toBe(true);
    expect(errors.messages()).toEqual([]);
    http.expectNone(lanPartyUrl('lp1'));
  });

  it('openVoting_VotingNotClosed_ShowsToastAndLoadsAgain', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    const opened = await answerVoting(
      store.openVoting(),
      'lp1',
      'open',
      { title: 'LanParty.VotingNotClosed', detail: 'Voting is not closed.' },
      409,
      'Conflict',
    );

    expect(opened).toBe(false);
    expect(errors.messages().map((m) => m.text)).toEqual([VOTING_ALREADY_OPEN_TEXT]);
    expectReload('lp1');
  });

  it('openVoting_Ended_ShowsToastAndLoadsAgain', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    const opened = await answerVoting(
      store.openVoting(),
      'lp1',
      'open',
      { title: 'LanParty.Ended', detail: 'Ended.' },
      409,
      'Conflict',
    );

    expect(opened).toBe(false);
    expect(errors.messages().map((m) => m.text)).toEqual([VOTING_ENDED_TEXT]);
    expectReload('lp1');
  });

  it('openVoting_NotAModerator_ShowsToastAndLoadsAgain', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    const opened = await answerVoting(
      store.openVoting(),
      'lp1',
      'open',
      { title: 'LanParty.NotAModerator', detail: 'User is not a moderator.' },
      403,
      'Forbidden',
    );

    expect(opened).toBe(false);
    expect(errors.messages().map((m) => m.text)).toEqual([NOT_A_MODERATOR_TEXT]);
    expectReload('lp1');
  });

  it('closeVoting_Ok_CallsEndpointWithoutReload', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    const closed = await answerVoting(store.closeVoting(), 'lp1', 'close', null, 204, 'No Content');

    expect(closed).toBe(true);
    expect(errors.messages()).toEqual([]);
    http.expectNone(lanPartyUrl('lp1'));
  });

  it('closeVoting_VotingNotOpen_ShowsToastAndLoadsAgain', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    const closed = await answerVoting(
      store.closeVoting(),
      'lp1',
      'close',
      { title: 'LanParty.VotingNotOpen', detail: 'Voting is not open.' },
      409,
      'Conflict',
    );

    expect(closed).toBe(false);
    expect(errors.messages().map((m) => m.text)).toEqual([VOTING_ALREADY_CLOSED_TEXT]);
    expectReload('lp1');
  });

  it('closeVoting_ServerError_ShowsDefaultToastAndLoadsAgain', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    const closed = await answerVoting(
      store.closeVoting(),
      'lp1',
      'close',
      { title: 'LanParty.Unexpected', detail: 'Kaputt.' },
      500,
      'Error',
    );

    expect(closed).toBe(false);
    expect(errors.messages().map((m) => m.text)).toEqual(['Kaputt.']);
    expectReload('lp1');
  });

  it('votingSending_DuringCall_IsTrue', async () => {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });

    const opened = store.openVoting();
    expect(store.votingSending()).toBe(true);
    await answerVoting(opened, 'lp1', 'open', null, 204, 'No Content');
    expect(store.votingSending()).toBe(false);

    const closed = store.closeVoting();
    expect(store.votingSending()).toBe(true);
    await answerVoting(closed, 'lp1', 'close', { title: 'X', detail: 'Kaputt.' }, 500, 'Error');
    expect(store.votingSending()).toBe(false);
    expectReload('lp1');
  });

  /** Ruft `changeDetails` für die geladene `lp1` auf und beantwortet den PUT. */
  async function changeDetails(
    body: object | null,
    status: number,
    statusText: string,
  ): Promise<Problem | null> {
    await answer(store.load('lp1'), 'lp1', { lanParty: lanParty('lp1', 'Winter-LAN') });
    const done = store.changeDetails('Neu', '2026-12-27', '2026-12-29');
    const request = http.expectOne({ method: 'PUT', url: lanPartyUrl('lp1') });
    expect(request.request.body).toEqual({ name: 'Neu', start: '2026-12-27', end: '2026-12-29' });
    request.flush(body, { status, statusText });
    return done;
  }

  it('changeDetails_Ok_PutsAllValuesWithoutReload', async () => {
    expect(await changeDetails(null, 204, 'No Content')).toBeNull();

    expect(errors.messages()).toEqual([]);
    http.expectNone(lanPartyUrl('lp1'));
  });

  it.each(['LanParty.NameTooLong', 'LanParty.EndBeforeStart'])(
    'changeDetails_FieldError_ReturnsProblemWithoutToastOrReload (%s)',
    async (code) => {
      const problem = await changeDetails({ title: code, detail: 'Geht nicht.' }, 400, 'Bad');

      expect(problem).toEqual({ status: 400, code, message: 'Geht nicht.' });
      expect(errors.messages()).toEqual([]);
      http.expectNone(lanPartyUrl('lp1'));
    },
  );

  it.each([
    { code: 'LanParty.Ended', status: 409, text: EDIT_ENDED_TEXT },
    { code: 'LanParty.NotAModerator', status: 403, text: EDIT_NOT_A_MODERATOR_TEXT },
    { code: 'LanParty.NotFound', status: 404, text: 'Vom Backend.' },
  ])('changeDetails_EditingOver_ShowsToastAndLoadsAgain ($code)', async (expected) => {
    const { code, status, text } = expected;
    const problem = await changeDetails({ title: code, detail: 'Vom Backend.' }, status, 'Error');

    expect(problem?.code).toBe(code);
    expect(errors.messages().map((m) => m.text)).toEqual([text]);
    expectReload('lp1');
  });

  it('changeDetails_ConcurrentlyModified_ShowsToastAndLoadsAgain', async () => {
    const code = 'LanParty.ConcurrentlyModified';
    const problem = await changeDetails({ title: code, detail: 'Geändert.' }, 409, 'Conflict');

    expect(problem?.code).toBe(code);
    expect(errors.messages().map((m) => m.text)).toEqual([CONCURRENTLY_MODIFIED_TEXT]);
    expectReload('lp1');
  });

  it('changeDetails_ServerError_ShowsToastWithoutReload', async () => {
    const problem = await changeDetails(
      { title: 'LanParty.Unexpected', detail: 'Kaputt.' },
      500,
      'Error',
    );

    expect(problem?.status).toBe(500);
    expect(errors.messages().map((m) => m.text)).toEqual(['Kaputt.']);
    http.expectNone(lanPartyUrl('lp1'));
  });
});
