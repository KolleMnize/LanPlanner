import { TestBed } from '@angular/core/testing';
import { ErrorService } from '../errors/error.service';
import { LIVE_CONNECTION_FACTORY, LiveConnection, LiveService } from './live.service';

/** Fake-Verbindung: merkt sich Handler und `invoke`-Aufrufe und lässt `start()` nach Vorgabe scheitern. */
class FakeConnection implements LiveConnection {
  readonly handlers = new Map<string, (...args: unknown[]) => void>();
  reconnected: (() => void) | null = null;
  closed: ((error?: Error) => void) | null = null;
  startCalls = 0;
  /** So viele `start()`-Aufrufe scheitern, bevor einer gelingt. */
  failingStarts = 0;
  /** Aufrufe am Hub als `Methode:Id`, in der Reihenfolge der Aufrufe. */
  readonly invokeCalls: string[] = [];
  /** Gesetzt: jeder `invoke` scheitert mit diesem Fehler. */
  invokeError: Error | null = null;
  /** Protokoll von `invoke` und Benachrichtigungen, um die Reihenfolge zu prüfen. */
  log: string[] | null = null;
  /** `true`: `invoke` bleibt offen, bis `releaseInvoke()` den ältesten offenen Aufruf erfüllt. */
  holdInvokes = false;
  private readonly heldInvokes: (() => void)[] = [];

  on(methodName: string, handler: (...args: unknown[]) => void): void {
    this.handlers.set(methodName, handler);
  }

  onreconnected(callback: () => void): void {
    this.reconnected = callback;
  }

  onclose(callback: (error?: Error) => void): void {
    this.closed = callback;
  }

  start(): Promise<void> {
    this.startCalls++;
    return this.startCalls <= this.failingStarts
      ? Promise.reject(new Error('Hub nicht erreichbar'))
      : Promise.resolve();
  }

  invoke<T = unknown>(methodName: string, ...args: unknown[]): Promise<T> {
    const call = `${methodName}:${String(args[0])}`;
    this.invokeCalls.push(call);
    this.log?.push(call);
    if (this.invokeError) {
      return Promise.reject(this.invokeError);
    }
    if (this.holdInvokes) {
      return new Promise<T>((resolve) => this.heldInvokes.push(() => resolve(undefined as T)));
    }
    return Promise.resolve(undefined as T);
  }

  releaseInvoke(): void {
    this.heldInvokes.shift()?.();
  }

  emit(methodName: string, ...args: unknown[]): void {
    this.handlers.get(methodName)?.(...args);
  }
}

describe('LiveService', () => {
  let connection: FakeConnection;
  let createdConnections: number;
  let service: LiveService;

  beforeEach(() => {
    connection = new FakeConnection();
    createdConnections = 0;
    TestBed.configureTestingModule({
      providers: [
        {
          provide: LIVE_CONNECTION_FACTORY,
          useValue: () => {
            createdConnections++;
            return connection;
          },
        },
      ],
    });
    service = TestBed.inject(LiveService);
  });

  /** Lässt offene Promises und Timer einer Runde laufen. */
  function flush(): Promise<void> {
    return new Promise((resolve) => setTimeout(resolve));
  }

  afterEach(() => {
    vi.useRealTimers();
    vi.restoreAllMocks();
  });

  it('start_CatalogChangedReceived_ForwardsGameId', async () => {
    const received: string[] = [];
    service.onCatalogChanged((gameId) => received.push(gameId));
    await service.start();

    connection.emit('CatalogChanged', 'game-1');

    expect(received).toEqual(['game-1']);
  });

  it('start_Reconnected_ForwardsReconnect', async () => {
    let reconnects = 0;
    service.onReconnected(() => reconnects++);
    await service.start();

    connection.reconnected?.();

    expect(reconnects).toBe(1);
  });

  it('onCatalogChanged_Unsubscribed_HandlerNotCalled', async () => {
    const received: string[] = [];
    const unsubscribe = service.onCatalogChanged((gameId) => received.push(gameId));
    await service.start();

    unsubscribe();
    connection.emit('CatalogChanged', 'game-1');

    expect(received).toEqual([]);
  });

  it('onReconnected_Unsubscribed_HandlerNotCalled', async () => {
    let reconnects = 0;
    const unsubscribe = service.onReconnected(() => reconnects++);
    await service.start();

    unsubscribe();
    connection.reconnected?.();

    expect(reconnects).toBe(0);
  });

  it('start_FirstStartFails_RetriesAfterDelays', async () => {
    vi.useFakeTimers();
    vi.spyOn(console, 'error').mockImplementation(() => undefined);
    connection.failingStarts = 2;

    const started = service.start();
    await vi.advanceTimersByTimeAsync(0);
    expect(connection.startCalls).toBe(2);

    await vi.advanceTimersByTimeAsync(1_999);
    expect(connection.startCalls).toBe(2);

    await vi.advanceTimersByTimeAsync(1);
    await started;
    expect(connection.startCalls).toBe(3);
  });

  it('start_CalledTwice_BuildsOneConnection', async () => {
    await service.start();
    await service.start();

    expect(createdConnections).toBe(1);
    expect(connection.startCalls).toBe(1);
  });

  it('onclose_AfterStart_StartsAgainAndForwardsReconnect', async () => {
    vi.spyOn(console, 'error').mockImplementation(() => undefined);
    let reconnects = 0;
    service.onReconnected(() => reconnects++);
    await service.start();

    connection.closed?.(new Error('Server hat geschlossen'));
    await vi.waitFor(() => expect(reconnects).toBe(1));

    expect(connection.startCalls).toBe(2);
  });

  it('onclose_RestartFails_RetriesAfterDelays', async () => {
    vi.useFakeTimers();
    vi.spyOn(console, 'error').mockImplementation(() => undefined);
    let reconnects = 0;
    service.onReconnected(() => reconnects++);
    await service.start();
    connection.failingStarts = 3;

    connection.closed?.();
    await vi.advanceTimersByTimeAsync(0);
    expect(connection.startCalls).toBe(3);

    await vi.advanceTimersByTimeAsync(1_999);
    expect(connection.startCalls).toBe(3);
    expect(reconnects).toBe(0);

    await vi.advanceTimersByTimeAsync(1);
    expect(connection.startCalls).toBe(4);
    expect(reconnects).toBe(1);
  });

  it('start_LanPartyChangedReceived_ForwardsLanPartyId', async () => {
    const received: string[] = [];
    service.onLanPartyChanged((lanPartyId) => received.push(lanPartyId));
    await service.start();

    connection.emit('LanPartyChanged', 'lp-1');

    expect(received).toEqual(['lp-1']);
  });

  it('onLanPartyChanged_Unsubscribed_HandlerNotCalled', async () => {
    const received: string[] = [];
    const unsubscribe = service.onLanPartyChanged((lanPartyId) => received.push(lanPartyId));
    await service.start();

    unsubscribe();
    connection.emit('LanPartyChanged', 'lp-1');

    expect(received).toEqual([]);
  });

  it('start_NoGroups_DoesNotNotifyReconnected', async () => {
    let reconnects = 0;
    service.onReconnected(() => reconnects++);

    await service.start();

    expect(reconnects).toBe(0);
  });

  it('joinLanParty_BeforeStart_ResolvesAndJoinsAfterStartThenNotifies', async () => {
    vi.useFakeTimers();
    vi.spyOn(console, 'error').mockImplementation(() => undefined);
    connection.failingStarts = 2;
    let reconnects = 0;
    service.onReconnected(() => reconnects++);

    await service.joinLanParty('lp-1');
    await vi.advanceTimersByTimeAsync(0);
    expect(connection.startCalls).toBe(2);
    expect(connection.invokeCalls).toEqual([]);
    expect(reconnects).toBe(0);

    await vi.advanceTimersByTimeAsync(2_000);

    expect(connection.startCalls).toBe(3);
    expect(connection.invokeCalls).toEqual(['JoinLanParty:lp-1']);
    expect(reconnects).toBe(1);
  });

  it('leaveLanParty_NotConnected_InvokesNothingAndDoesNotJoinLater', async () => {
    vi.useFakeTimers();
    vi.spyOn(console, 'error').mockImplementation(() => undefined);
    connection.failingStarts = 2;
    let reconnects = 0;
    service.onReconnected(() => reconnects++);
    await service.joinLanParty('lp-1');
    await vi.advanceTimersByTimeAsync(0);

    await service.leaveLanParty('lp-1');
    await vi.advanceTimersByTimeAsync(2_000);

    expect(connection.startCalls).toBe(3);
    expect(connection.invokeCalls).toEqual([]);
    expect(reconnects).toBe(0);
  });

  it('leaveLanParty_AfterJoin_InvokesLeaveLanParty', async () => {
    await service.start();
    await service.joinLanParty('lp-1');

    await service.leaveLanParty('lp-1');

    expect(connection.invokeCalls).toEqual(['JoinLanParty:lp-1', 'LeaveLanParty:lp-1']);
  });

  it('leaveLanParty_NotJoined_InvokesNothing', async () => {
    await service.start();

    await service.leaveLanParty('lp-1');

    expect(connection.invokeCalls).toEqual([]);
  });

  it('leaveLanParty_CalledTwice_InvokesLeaveLanPartyOnce', async () => {
    await service.start();
    await service.joinLanParty('lp-1');

    await service.leaveLanParty('lp-1');
    await service.leaveLanParty('lp-1');

    expect(connection.invokeCalls).toEqual(['JoinLanParty:lp-1', 'LeaveLanParty:lp-1']);
  });

  it('reconnected_JoinedGroups_RejoinsEachBeforeNotifying', async () => {
    await service.start();
    await service.joinLanParty('lp-1');
    await service.joinLanParty('lp-2');
    const log: string[] = [];
    connection.log = log;
    connection.holdInvokes = true;
    service.onReconnected(() => log.push('reconnected'));

    connection.reconnected?.();
    await flush();
    expect(log).toEqual(['JoinLanParty:lp-1']);

    connection.releaseInvoke();
    await flush();
    expect(log).toEqual(['JoinLanParty:lp-1', 'JoinLanParty:lp-2']);

    connection.releaseInvoke();
    await flush();
    expect(log).toEqual(['JoinLanParty:lp-1', 'JoinLanParty:lp-2', 'reconnected']);
  });

  it('reconnected_GroupLeft_DoesNotRejoinIt', async () => {
    await service.start();
    await service.joinLanParty('lp-1');
    await service.joinLanParty('lp-2');
    await service.leaveLanParty('lp-1');
    const log: string[] = [];
    connection.log = log;
    service.onReconnected(() => log.push('reconnected'));

    connection.reconnected?.();
    await vi.waitFor(() => expect(log).toContain('reconnected'));

    expect(log).toEqual(['JoinLanParty:lp-2', 'reconnected']);
  });

  it('onclose_JoinedGroup_RejoinsBeforeNotifying', async () => {
    vi.spyOn(console, 'error').mockImplementation(() => undefined);
    await service.start();
    await service.joinLanParty('lp-1');
    const log: string[] = [];
    connection.log = log;
    connection.holdInvokes = true;
    service.onReconnected(() => log.push('reconnected'));

    connection.closed?.(new Error('Server hat geschlossen'));
    await flush();
    expect(connection.startCalls).toBe(2);
    expect(log).toEqual(['JoinLanParty:lp-1']);

    connection.releaseInvoke();
    await flush();
    expect(log).toEqual(['JoinLanParty:lp-1', 'reconnected']);
  });

  it('onclose_JoinWhileClosed_JoinsOnlyAfterRestart', async () => {
    vi.useFakeTimers();
    vi.spyOn(console, 'error').mockImplementation(() => undefined);
    await service.start();
    connection.failingStarts = 3;
    connection.closed?.();
    await vi.advanceTimersByTimeAsync(0);

    await service.joinLanParty('lp-1');
    expect(connection.invokeCalls).toEqual([]);

    await vi.advanceTimersByTimeAsync(2_000);
    expect(connection.invokeCalls).toEqual(['JoinLanParty:lp-1']);
  });

  it('joinLanParty_InvokeFails_LogsOnlyAndResolves', async () => {
    const consoleError = vi.spyOn(console, 'error').mockImplementation(() => undefined);
    const errors = TestBed.inject(ErrorService);
    await service.start();
    connection.invokeError = new Error('Kein Teilnehmer');

    await service.joinLanParty('lp-1');

    expect(consoleError).toHaveBeenCalled();
    expect(errors.messages()).toEqual([]);
  });

  it('leaveLanParty_InvokeFails_LogsOnlyAndResolves', async () => {
    await service.start();
    await service.joinLanParty('lp-1');
    const consoleError = vi.spyOn(console, 'error').mockImplementation(() => undefined);
    connection.invokeError = new Error('weg');

    await service.leaveLanParty('lp-1');

    expect(consoleError).toHaveBeenCalled();
    expect(TestBed.inject(ErrorService).messages()).toEqual([]);
  });

  it('reconnected_RejoinFails_StillNotifiesAndRejoinsOthers', async () => {
    await service.start();
    await service.joinLanParty('lp-1');
    await service.joinLanParty('lp-2');
    vi.spyOn(console, 'error').mockImplementation(() => undefined);
    connection.invokeError = new Error('Kein Teilnehmer');
    const log: string[] = [];
    connection.log = log;
    service.onReconnected(() => log.push('reconnected'));

    connection.reconnected?.();
    await vi.waitFor(() => expect(log).toContain('reconnected'));

    expect(log).toEqual(['JoinLanParty:lp-1', 'JoinLanParty:lp-2', 'reconnected']);
  });
});
