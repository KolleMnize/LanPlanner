import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { createEnvironmentInjector, EnvironmentInjector } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { LanPartyListItemDto } from '../../api/models';
import { ErrorService } from '../../core/errors/error.service';
import { FakeLiveService } from '../../core/live/fake-live.service';
import { LiveService } from '../../core/live/live.service';
import { LanPartiesStore, lanPartyFieldErrorFor } from './lan-parties.store';

const LIST_URL = '/api/lan-parties';

function lanParty(name: string): LanPartyListItemDto {
  return {
    id: `id-${name}`,
    name,
    isParticipant: false,
    isEnded: false,
    start: null,
    end: null,
    votingIsOpen: null,
  };
}

describe('LanPartiesStore', () => {
  let http: HttpTestingController;
  let errors: ErrorService;
  let live: FakeLiveService;
  /** Eigener Injector für den Store, wie die Seite ihn über `providers` bekommt. */
  let storeInjector: EnvironmentInjector;
  let store: LanPartiesStore;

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
      [LanPartiesStore],
      TestBed.inject(EnvironmentInjector),
    );
    store = storeInjector.get(LanPartiesStore);
  });

  afterEach(() => http.verify());

  /** Beantwortet den offenen Listen-Aufruf und wartet, bis `done` fertig ist. */
  async function answer(
    done: Promise<void>,
    body: object | null,
    status = 200,
    statusText = 'OK',
  ): Promise<void> {
    http.expectOne({ method: 'GET', url: LIST_URL }).flush(body, { status, statusText });
    await done;
  }

  /** Wartet, bis offene Promises im Store weitergelaufen sind. */
  async function settle(): Promise<void> {
    await new Promise((resolve) => setTimeout(resolve));
  }

  /** Beantwortet den offenen Beitritt zu `lanPartyId` mit Erfolg. */
  function flushJoin(lanPartyId: string): void {
    http
      .expectOne({ method: 'PUT', url: `${LIST_URL}/${lanPartyId}/my-participation` })
      .flush(null, { status: 204, statusText: 'No Content' });
  }

  it('load_Ok_SetsReadyInBackendOrder', async () => {
    await answer(store.load(), {
      lanParties: [lanParty('Zocken'), lanParty('alpha'), lanParty('Mitte')],
    });

    const state = store.state();
    expect(state.kind).toBe('ready');
    expect(state.kind === 'ready' && state.lanParties.map((l) => l.name)).toEqual([
      'Zocken',
      'alpha',
      'Mitte',
    ]);
  });

  it('load_ServerError_SetsFailedAndShowsToast', async () => {
    await answer(
      store.load(),
      { title: 'LanParty.Unexpected', detail: 'Datenbank weg.' },
      500,
      'Error',
    );

    expect(store.state()).toEqual({ kind: 'failed' });
    expect(errors.messages().map((m) => m.text)).toEqual(['Datenbank weg.']);
  });

  it('load_WhileLoading_SetsLoading', () => {
    void store.load();

    expect(store.state()).toEqual({ kind: 'loading' });
    http.expectOne(LIST_URL).flush({ lanParties: [] });
  });

  it('load_SilentReloadFails_KeepsOldDataAndShowsToast', async () => {
    await answer(store.load(), { lanParties: [lanParty('LAN')] });

    const reload = store.load();
    expect(store.state().kind).toBe('ready');
    await answer(reload, { title: 'LanParty.Unexpected', detail: 'Kaputt.' }, 500, 'Error');

    expect(store.state()).toEqual({ kind: 'ready', lanParties: [lanParty('LAN')] });
    expect(errors.messages().map((m) => m.text)).toEqual(['Kaputt.']);
  });

  it('load_OlderResponseArrivesLast_KeepsNewerData', async () => {
    const first = store.load();
    const second = store.load();
    const [firstRequest, secondRequest] = http.match(LIST_URL);

    secondRequest.flush({ lanParties: [lanParty('Neu')] });
    await second;
    firstRequest.flush({ lanParties: [lanParty('Alt')] });
    await first;

    expect(store.state()).toEqual({ kind: 'ready', lanParties: [lanParty('Neu')] });
  });

  it('reconnected_Received_LoadsAgain', () => {
    live.emitReconnected();

    http.expectOne({ method: 'GET', url: LIST_URL }).flush({ lanParties: [] });
  });

  it('destroy_ThenReconnected_DoesNotLoadAgain', () => {
    storeInjector.destroy();

    live.emitReconnected();

    http.expectNone(LIST_URL);
  });

  it('createLanParty_Ok_PostsBodyReturnsIdAndLoadsAgain', async () => {
    const done = store.createLanParty('Winter-LAN', '2026-12-24', '2026-12-26');
    const request = http.expectOne({ method: 'POST', url: LIST_URL });
    request.flush({ lanPartyId: 'l1' }, { status: 201, statusText: 'Created' });

    expect(request.request.body).toEqual({
      name: 'Winter-LAN',
      start: '2026-12-24',
      end: '2026-12-26',
    });
    expect(await done).toEqual({ lanPartyId: 'l1' });
    http.expectOne({ method: 'GET', url: LIST_URL }).flush({ lanParties: [] });
  });

  it('createLanParty_NameTooLong_ReturnsProblemWithoutToastOrReload', async () => {
    const done = store.createLanParty('x', '2026-12-24', '2026-12-26');
    http
      .expectOne({ method: 'POST', url: LIST_URL })
      .flush(
        { title: 'LanParty.NameTooLong', detail: 'Zu lang.' },
        { status: 400, statusText: 'Bad Request' },
      );

    expect(await done).toEqual({ status: 400, code: 'LanParty.NameTooLong', message: 'Zu lang.' });
    expect(errors.messages()).toEqual([]);
    http.expectNone(LIST_URL);
  });

  it('createLanParty_NameRequired_ReturnsProblemWithoutToast', async () => {
    const done = store.createLanParty('', '2026-12-24', '2026-12-26');
    http
      .expectOne({ method: 'POST', url: LIST_URL })
      .flush(
        { title: 'LanParty.NameRequired', detail: 'Name fehlt.' },
        { status: 400, statusText: 'Bad Request' },
      );

    expect(await done).toEqual({
      status: 400,
      code: 'LanParty.NameRequired',
      message: 'Name fehlt.',
    });
    expect(errors.messages()).toEqual([]);
  });

  it('createLanParty_EndBeforeStart_ReturnsProblemWithoutToast', async () => {
    const done = store.createLanParty('LAN', '2026-12-26', '2026-12-24');
    http
      .expectOne({ method: 'POST', url: LIST_URL })
      .flush(
        { title: 'LanParty.EndBeforeStart', detail: 'Ende vor Start.' },
        { status: 400, statusText: 'Bad Request' },
      );

    expect(await done).toEqual({
      status: 400,
      code: 'LanParty.EndBeforeStart',
      message: 'Ende vor Start.',
    });
    expect(errors.messages()).toEqual([]);
  });

  it('createLanParty_ServerError_ReturnsProblemAndShowsToast', async () => {
    const done = store.createLanParty('LAN', '2026-12-24', '2026-12-26');
    http
      .expectOne({ method: 'POST', url: LIST_URL })
      .flush(
        { title: 'LanParty.Unexpected', detail: 'Kaputt.' },
        { status: 500, statusText: 'Error' },
      );

    expect(await done).toEqual({ status: 500, code: 'LanParty.Unexpected', message: 'Kaputt.' });
    expect(errors.messages().map((m) => m.text)).toEqual(['Kaputt.']);
  });

  it('join_Ok_PutsParticipationAndLoadsAgain', async () => {
    const done = store.join('l1');
    http
      .expectOne({ method: 'PUT', url: `${LIST_URL}/l1/my-participation` })
      .flush(null, { status: 204, statusText: 'No Content' });
    await settle();

    await answer(done, { lanParties: [lanParty('LAN')] });

    expect(store.state()).toEqual({ kind: 'ready', lanParties: [lanParty('LAN')] });
    expect(errors.messages()).toEqual([]);
  });

  it('join_Ended_ShowsToastAndLoadsAgain', async () => {
    const done = store.join('l1');
    http
      .expectOne({ method: 'PUT', url: `${LIST_URL}/l1/my-participation` })
      // Endpunkt ohne Antwort-Body: der Client fordert Text an, der Fehler kommt also als Text.
      .flush(JSON.stringify({ title: 'LanParty.Ended', detail: 'Schon beendet.' }), {
        status: 409,
        statusText: 'Conflict',
      });
    await settle();

    await answer(done, { lanParties: [] });

    expect(errors.messages().map((m) => m.text)).toEqual(['Schon beendet.']);
  });

  it('join_WhileSending_SetsJoiningId', async () => {
    const done = store.join('l1');

    expect(store.joiningId()).toBe('l1');
    flushJoin('l1');
    await settle();
    // Auch während des Neuladens gesperrt: der alte Knopf ist noch zu sehen.
    expect(store.joiningId()).toBe('l1');
    await answer(done, { lanParties: [] });
  });

  it('join_WhileSending_IgnoresSecondCall', async () => {
    const done = store.join('l1');

    await store.join('l1');
    await store.join('l2');

    // `expectOne` schlägt fehl, wenn es einen zweiten Aufruf für `l1` gibt, `verify` bei einem für `l2`.
    flushJoin('l1');
    await settle();
    await answer(done, { lanParties: [] });
  });

  it('join_Succeeds_ClearsJoiningId', async () => {
    const done = store.join('l1');
    flushJoin('l1');
    await settle();

    await answer(done, { lanParties: [] });

    expect(store.joiningId()).toBeNull();
  });

  it('join_Fails_ClearsJoiningIdAndShowsToast', async () => {
    const done = store.join('l1');
    http
      .expectOne({ method: 'PUT', url: `${LIST_URL}/l1/my-participation` })
      .flush(JSON.stringify({ title: 'LanParty.Ended', detail: 'Schon beendet.' }), {
        status: 409,
        statusText: 'Conflict',
      });
    await settle();

    await answer(done, { lanParties: [] });

    expect(store.joiningId()).toBeNull();
    expect(errors.messages().map((m) => m.text)).toEqual(['Schon beendet.']);
  });
});

describe('lanPartyFieldErrorFor', () => {
  it('lanPartyFieldErrorFor_EndBeforeStart_ReturnsEndField', () => {
    expect(
      lanPartyFieldErrorFor({ status: 400, code: 'LanParty.EndBeforeStart', message: 'Vorher.' }),
    ).toEqual({ field: 'end', text: 'Vorher.' });
  });

  it('lanPartyFieldErrorFor_NameTooLong_ReturnsNameField', () => {
    expect(
      lanPartyFieldErrorFor({ status: 400, code: 'LanParty.NameTooLong', message: 'Zu lang.' }),
    ).toEqual({ field: 'name', text: 'Zu lang.' });
  });

  it('lanPartyFieldErrorFor_NoMessage_ReturnsFallbackText', () => {
    expect(lanPartyFieldErrorFor({ status: 400, code: null, message: null })).toEqual({
      field: 'name',
      text: 'Diese Eingabe geht nicht.',
    });
  });

  it('lanPartyFieldErrorFor_ConcurrentlyModified_ReturnsNull', () => {
    expect(
      lanPartyFieldErrorFor({
        status: 409,
        code: 'LanParty.ConcurrentlyModified',
        message: 'Geändert.',
      }),
    ).toBeNull();
  });

  it('lanPartyFieldErrorFor_Ended_ReturnsNull', () => {
    expect(
      lanPartyFieldErrorFor({ status: 409, code: 'LanParty.Ended', message: 'Beendet.' }),
    ).toBeNull();
  });

  it('lanPartyFieldErrorFor_ServerError_ReturnsNull', () => {
    expect(lanPartyFieldErrorFor({ status: 500, code: null, message: 'Kaputt.' })).toBeNull();
  });
});
