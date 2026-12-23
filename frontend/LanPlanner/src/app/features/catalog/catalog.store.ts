import { DestroyRef, inject, Service, signal } from '@angular/core';
import { Api } from '../../api/api';
import { createGame, getGameCatalog } from '../../api/functions';
import { GameCatalogItemDto } from '../../api/models';
import { ErrorService } from '../../core/errors/error.service';
import { Problem, readProblem } from '../../core/errors/problem-details';
import { LiveService } from '../../core/live/live.service';

/** Zustand des Spielekatalogs. `games` ist nach Name sortiert. */
export type CatalogState =
  | { kind: 'loading' }
  | { kind: 'failed' }
  | { kind: 'ready'; games: readonly GameCatalogItemDto[] };

/** Text am Feld, wenn das Backend keinen Text mitschickt (wie im Namensdialog). */
export const FALLBACK_FIELD_ERROR_TEXT = 'Dieser Name geht nicht.';

/** Fachlicher Fehler, der an einem Formularfeld erscheint (A22). */
export interface FieldError {
  field: 'name' | 'maxPlayers';
  text: string;
}

/** Fehlercodes, die zum Feld „Spieleranzahl“ gehören. */
const MAX_PLAYERS_CODES: readonly (string | null)[] = [
  'Game.MaxPlayersInvalid',
  'Game.ModeMaxPlayersUnchanged',
];

/**
 * Ordnet ein Problem beim Anlegen oder Ändern eines Spiels oder Modus einem Feld zu.
 * Nur fachliche 400/409 gehören ans Feld, `…ConcurrentlyModified` nicht (Toast, A22).
 * Codes aus `MAX_PLAYERS_CODES` gehören zur Spieleranzahl, alles andere zum Namen.
 * @returns `null`, wenn das Problem als Toast erscheinen soll.
 */
export function fieldErrorFor(problem: Problem): FieldError | null {
  if (problem.status !== 400 && problem.status !== 409) {
    return null;
  }
  if (problem.code?.endsWith('ConcurrentlyModified')) {
    return null;
  }
  return {
    field: MAX_PLAYERS_CODES.includes(problem.code) ? 'maxPlayers' : 'name',
    text: problem.message ?? FALLBACK_FIELD_ERROR_TEXT,
  };
}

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

  /**
   * Legt ein Spiel mit Standardmodus an. Den Katalog lädt danach `CatalogChanged` neu (F27).
   * @returns die neue `gameId` bei Erfolg, sonst das Problem. Feldfehler (siehe `fieldErrorFor`)
   *   erzeugen keinen Toast, alle anderen erscheinen zusätzlich als Toast.
   */
  async createGame(name: string, maxPlayers: number): Promise<{ gameId: string } | Problem> {
    try {
      const result = await this.api.invoke(createGame, { body: { name, maxPlayers } });
      return { gameId: result.gameId };
    } catch (error) {
      const problem = readProblem(error);
      if (fieldErrorFor(problem) === null) {
        this.errors.show(problem);
      }
      return problem;
    }
  }
}

function sortByName(games: readonly GameCatalogItemDto[]): GameCatalogItemDto[] {
  return [...games].sort((a, b) => a.name.localeCompare(b.name, 'de', { sensitivity: 'base' }));
}
