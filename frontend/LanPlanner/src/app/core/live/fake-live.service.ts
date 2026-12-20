import { LiveService } from './live.service';

/**
 * Fake für `LiveService` in Tests: zählt Starts und löst Signale von Hand aus.
 * Bereitstellen mit `{ provide: LiveService, useValue: new FakeLiveService() }`.
 */
export class FakeLiveService implements Pick<
  LiveService,
  'start' | 'onCatalogChanged' | 'onReconnected'
> {
  startCalls = 0;
  private readonly catalogChangedHandlers = new Set<(gameId: string) => void>();
  private readonly reconnectedHandlers = new Set<() => void>();

  start(): Promise<void> {
    this.startCalls++;
    return Promise.resolve();
  }

  onCatalogChanged(handler: (gameId: string) => void): () => void {
    this.catalogChangedHandlers.add(handler);
    return () => this.catalogChangedHandlers.delete(handler);
  }

  onReconnected(handler: () => void): () => void {
    this.reconnectedHandlers.add(handler);
    return () => this.reconnectedHandlers.delete(handler);
  }

  emitCatalogChanged(gameId: string): void {
    this.catalogChangedHandlers.forEach((handler) => handler(gameId));
  }

  emitReconnected(): void {
    this.reconnectedHandlers.forEach((handler) => handler());
  }
}
