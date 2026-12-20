import { TestBed } from '@angular/core/testing';
import { LIVE_CONNECTION_FACTORY, LiveConnection, LiveService } from './live.service';

/** Fake-Verbindung: merkt sich die Handler und lässt `start()` nach Vorgabe scheitern. */
class FakeConnection implements LiveConnection {
  readonly handlers = new Map<string, (...args: unknown[]) => void>();
  reconnected: (() => void) | null = null;
  closed: ((error?: Error) => void) | null = null;
  startCalls = 0;
  /** So viele `start()`-Aufrufe scheitern, bevor einer gelingt. */
  failingStarts = 0;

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
});
