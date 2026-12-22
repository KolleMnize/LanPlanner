import { LiveService } from './live.service';

/**
 * Fake für `LiveService` in Tests: zählt Starts, merkt sich Gruppen-Aufrufe und löst Signale von Hand aus.
 * Bereitstellen mit `{ provide: LiveService, useValue: new FakeLiveService() }`.
 */
export class FakeLiveService implements Pick<
  LiveService,
  | 'start'
  | 'onCatalogChanged'
  | 'onLanPartyChanged'
  | 'joinLanParty'
  | 'leaveLanParty'
  | 'onReconnected'
> {
  startCalls = 0;
  /** Ids aus `joinLanParty`, in der Reihenfolge der Aufrufe. */
  readonly joinCalls: string[] = [];
  /** Ids aus `leaveLanParty`, in der Reihenfolge der Aufrufe. */
  readonly leaveCalls: string[] = [];
  /** `true`: `joinLanParty` bleibt offen, bis `releaseJoins()` aufgerufen wird. */
  holdJoins = false;
  private readonly heldJoins: (() => void)[] = [];
  private readonly catalogChangedHandlers = new Set<(gameId: string) => void>();
  private readonly lanPartyChangedHandlers = new Set<(lanPartyId: string) => void>();
  private readonly reconnectedHandlers = new Set<() => void>();

  start(): Promise<void> {
    this.startCalls++;
    return Promise.resolve();
  }

  onCatalogChanged(handler: (gameId: string) => void): () => void {
    this.catalogChangedHandlers.add(handler);
    return () => this.catalogChangedHandlers.delete(handler);
  }

  onLanPartyChanged(handler: (lanPartyId: string) => void): () => void {
    this.lanPartyChangedHandlers.add(handler);
    return () => this.lanPartyChangedHandlers.delete(handler);
  }

  joinLanParty(lanPartyId: string): Promise<void> {
    this.joinCalls.push(lanPartyId);
    if (!this.holdJoins) {
      return Promise.resolve();
    }
    return new Promise((resolve) => this.heldJoins.push(resolve));
  }

  /** Erfüllt alle offenen `joinLanParty`-Aufrufe (nur bei `holdJoins`). */
  releaseJoins(): void {
    this.heldJoins.splice(0).forEach((resolve) => resolve());
  }

  leaveLanParty(lanPartyId: string): Promise<void> {
    this.leaveCalls.push(lanPartyId);
    return Promise.resolve();
  }

  onReconnected(handler: () => void): () => void {
    this.reconnectedHandlers.add(handler);
    return () => this.reconnectedHandlers.delete(handler);
  }

  emitCatalogChanged(gameId: string): void {
    this.catalogChangedHandlers.forEach((handler) => handler(gameId));
  }

  emitLanPartyChanged(lanPartyId: string): void {
    this.lanPartyChangedHandlers.forEach((handler) => handler(lanPartyId));
  }

  emitReconnected(): void {
    this.reconnectedHandlers.forEach((handler) => handler());
  }
}
