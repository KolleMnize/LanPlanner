import { DestroyRef, inject, Service, signal } from '@angular/core';
import { Api } from '../../api/api';
import { addGameMode, getGame } from '../../api/functions';
import { GameDto, GameModeDto } from '../../api/models';
import { ErrorService } from '../../core/errors/error.service';
import { Problem, readProblem } from '../../core/errors/problem-details';
import { LiveService } from '../../core/live/live.service';
import { fieldErrorFor } from '../catalog/catalog.store';

/** Zustand der Detailseite eines Spiels. `game.gameModes` ist nach Name sortiert. */
export type GameDetailsState =
  | { kind: 'loading' }
  | { kind: 'notFound' }
  | { kind: 'failed' }
  | { kind: 'ready'; game: GameDto };

/**
 * Store der Detailseite eines Spiels (F26). Wird in `providers` der Seite bereitgestellt und lebt so lange wie sie.
 * Lädt bei `CatalogChanged` für dieses Spiel und nach einem Reconnect neu (F27, A7).
 */
@Service({ autoProvided: false })
export class GameDetailsStore {
  private readonly api = inject(Api);
  private readonly errors = inject(ErrorService);
  private readonly _state = signal<GameDetailsState>({ kind: 'loading' });
  /** Id des Spiels, das zuletzt geladen wurde. Nur für dieses Spiel zählen Live-Signale. */
  private gameId: string | null = null;
  /** Nummer der jüngsten Anfrage. Ältere Antworten werden verworfen, damit nie veraltete Daten gewinnen. */
  private latestRequest = 0;

  readonly state = this._state.asReadonly();

  constructor() {
    const live = inject(LiveService);
    const unsubscribeCatalogChanged = live.onCatalogChanged((changedGameId) => {
      if (changedGameId === this.gameId) {
        void this.load(changedGameId);
      }
    });
    const unsubscribeReconnected = live.onReconnected(() => {
      if (this.gameId !== null) {
        void this.load(this.gameId);
      }
    });
    inject(DestroyRef).onDestroy(() => {
      unsubscribeCatalogChanged();
      unsubscribeReconnected();
    });
  }

  /**
   * Lädt das Spiel `gameId`. Sind von diesem Spiel schon Daten da, lädt er still neu:
   * kein Ladezustand, und bei einem Fehler bleiben die alten Daten stehen.
   * 404 (Spiel gibt es nicht oder nicht mehr) ergibt `notFound` ohne Toast, andere Fehler erscheinen als Toast.
   */
  async load(gameId: string): Promise<void> {
    const request = ++this.latestRequest;
    const hasData = gameId === this.gameId && this._state().kind === 'ready';
    this.gameId = gameId;
    if (!hasData) {
      this._state.set({ kind: 'loading' });
    }
    try {
      const result = await this.api.invoke(getGame, { id: gameId });
      if (request !== this.latestRequest) {
        return;
      }
      this._state.set({ kind: 'ready', game: withModesSortedByName(result.game) });
    } catch (error) {
      if (request !== this.latestRequest) {
        return;
      }
      const problem = readProblem(error);
      if (problem.status === 404) {
        this._state.set({ kind: 'notFound' });
        return;
      }
      this.errors.show(problem);
      if (!hasData) {
        this._state.set({ kind: 'failed' });
      }
    }
  }

  /**
   * Fügt dem geladenen Spiel einen Modus hinzu. Die Seite lädt danach `CatalogChanged` neu (F27).
   * Bei `…ConcurrentlyModified` kommt kein Signal, darum lädt der Store dann selbst neu (A22).
   * @returns `null` bei Erfolg, sonst das Problem. Feldfehler (siehe `fieldErrorFor`)
   *   erzeugen keinen Toast, alle anderen erscheinen zusätzlich als Toast.
   */
  async addMode(name: string, maxPlayers: number): Promise<Problem | null> {
    const gameId = this.gameId;
    if (gameId === null) {
      throw new Error('addMode vor load aufgerufen.');
    }
    try {
      await this.api.invoke(addGameMode, { id: gameId, body: { gameModeName: name, maxPlayers } });
      return null;
    } catch (error) {
      const problem = readProblem(error);
      if (fieldErrorFor(problem) === null) {
        this.errors.show(problem);
      }
      if (problem.code?.endsWith('ConcurrentlyModified')) {
        void this.load(gameId);
      }
      return problem;
    }
  }
}

function withModesSortedByName(game: GameDto): GameDto {
  return { ...game, gameModes: sortByName(game.gameModes) };
}

function sortByName(modes: readonly GameModeDto[]): GameModeDto[] {
  return [...modes].sort((a, b) => a.name.localeCompare(b.name, 'de', { sensitivity: 'base' }));
}
