import { DestroyRef, inject, Service, signal } from '@angular/core';
import { Api } from '../../api/api';
import { getGameCatalog } from '../../api/functions';
import { GameCatalogItemDto } from '../../api/models';
import { ErrorService } from '../../core/errors/error.service';
import { readProblem } from '../../core/errors/problem-details';
import { LiveService } from '../../core/live/live.service';

/** Zustand des Spielekatalogs. `games` ist nach Name sortiert. */
export type CatalogState =
  | { kind: 'loading' }
  | { kind: 'failed' }
  | { kind: 'ready'; games: readonly GameCatalogItemDto[] };

/**
 * Store der Katalogseite (F26). Wird in `providers` der Seite bereitgestellt und lebt so lange wie sie.
 * Lädt bei `CatalogChanged` und nach einem Reconnect neu (F27, A7).
 */
@Service({ autoProvided: false })
export class CatalogStore {
  private readonly api = inject(Api);
  private readonly errors = inject(ErrorService);
  private readonly _state = signal<CatalogState>({ kind: 'loading' });
  /** Nummer der jüngsten Anfrage. Ältere Antworten werden verworfen, damit nie veraltete Daten gewinnen. */
  private latestRequest = 0;

  readonly state = this._state.asReadonly();

  constructor() {
    const live = inject(LiveService);
    const unsubscribeCatalogChanged = live.onCatalogChanged(() => void this.load());
    const unsubscribeReconnected = live.onReconnected(() => void this.load());
    inject(DestroyRef).onDestroy(() => {
      unsubscribeCatalogChanged();
      unsubscribeReconnected();
    });
  }

  /**
   * Lädt den Katalog. Sind schon Daten da, lädt er still neu (Annahme 2 in #140):
   * kein Ladezustand, und bei einem Fehler bleiben die alten Daten stehen. Fehler erscheinen als Toast.
   */
  async load(): Promise<void> {
    const request = ++this.latestRequest;
    const hasData = this._state().kind === 'ready';
    if (!hasData) {
      this._state.set({ kind: 'loading' });
    }
    try {
      const result = await this.api.invoke(getGameCatalog);
      if (request !== this.latestRequest) {
        return;
      }
      this._state.set({ kind: 'ready', games: sortByName(result.games) });
    } catch (error) {
      if (request !== this.latestRequest) {
        return;
      }
      this.errors.show(readProblem(error));
      if (!hasData) {
        this._state.set({ kind: 'failed' });
      }
    }
  }
}

function sortByName(games: readonly GameCatalogItemDto[]): GameCatalogItemDto[] {
  return [...games].sort((a, b) => a.name.localeCompare(b.name, 'de', { sensitivity: 'base' }));
}
