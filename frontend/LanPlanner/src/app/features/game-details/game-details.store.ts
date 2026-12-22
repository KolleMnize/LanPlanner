import { DestroyRef, inject, Service, signal, WritableSignal } from '@angular/core';
import { Api } from '../../api/api';
import {
  addGameMode,
  changeGameRating,
  getGame,
  rateGame,
  removeGameRating,
  reportGameOwnership,
  withdrawGameOwnership,
} from '../../api/functions';
import { GameDto, GameModeDto } from '../../api/models';
import { ErrorService } from '../../core/errors/error.service';
import { Problem, readProblem } from '../../core/errors/problem-details';
import { LiveService } from '../../core/live/live.service';
import { fieldErrorFor } from '../catalog/catalog.store';
import { ratingAction } from './rating-action';

/** Toast für `Game.ActorAlreadyRated`, z. B. aus einem zweiten Tab (#167). */
export const ALREADY_RATED_TEXT =
  'Du hast dieses Spiel schon bewertet. Die Seite wurde neu geladen.';

/** Toast für `Game.ActorRatingNotFound`, z. B. aus einem zweiten Tab (#167). */
export const RATING_NOT_FOUND_TEXT =
  'Du hast dieses Spiel nicht bewertet. Die Seite wurde neu geladen.';

/** Toast für `Game.ActorOwnershipAlreadyReported`, z. B. aus einem zweiten Tab (#171). */
export const ALREADY_OWNED_TEXT =
  'Du hast schon angegeben, dass du dieses Spiel besitzt. Die Seite wurde neu geladen.';

/** Toast für `Game.ActorOwnershipNotFound`, z. B. aus einem zweiten Tab (#171). */
export const OWNERSHIP_NOT_FOUND_TEXT =
  'Du hast nicht angegeben, dass du dieses Spiel besitzt. Die Seite wurde neu geladen.';

/** Zustand der Detailseite eines Spiels. `game.gameModes` ist nach Name sortiert. */
export type GameDetailsState =
  | { kind: 'loading' }
  | { kind: 'notFound' }
  | { kind: 'failed' }
  | { kind: 'ready'; game: GameDto };

/** Sperre für eine Art von Aufruf (Bewertung oder Besitz), siehe `runLocked`. */
interface ReloadLock {
  readonly busy: WritableSignal<boolean>;
  /**
   * Nummer der Anfrage, die bei Ende des Aufrufs zuletzt gestartet war. `busy` endet erst,
   * wenn eine spätere Anfrage fertig ist: erst dann stimmt der eigene Eintrag in `state` wieder (#168).
   * `null`, solange nichts auf ein Neuladen wartet.
   */
  lockedAfter: number | null;
}

/**
 * Store der Detailseite eines Spiels (F26). Wird in `providers` der Seite bereitgestellt und lebt so lange wie sie.
 * Lädt bei `CatalogChanged` für dieses Spiel und nach einem Reconnect neu (F27, A7).
 */
@Service({ autoProvided: false })
export class GameDetailsStore {
  private readonly api = inject(Api);
  private readonly errors = inject(ErrorService);
  private readonly _state = signal<GameDetailsState>({ kind: 'loading' });
  /** Bewertung und Besitz sperren sich nicht gegenseitig (#171). */
  private readonly ratingLock: ReloadLock = { busy: signal(false), lockedAfter: null };
  private readonly ownershipLock: ReloadLock = { busy: signal(false), lockedAfter: null };
  /** Id des Spiels, das zuletzt geladen wurde. Nur für dieses Spiel zählen Live-Signale. */
  private gameId: string | null = null;
  /** Nummer der jüngsten Anfrage. Ältere Antworten werden verworfen, damit nie veraltete Daten gewinnen. */
  private latestRequest = 0;

  readonly state = this._state.asReadonly();
  /** `true` ab einem Aufruf zur eigenen Bewertung, bis das Spiel danach neu geladen ist. */
  readonly ratingBusy = this.ratingLock.busy.asReadonly();
  /** `true` ab einem Aufruf zum eigenen Besitz, bis das Spiel danach neu geladen ist. */
  readonly ownershipBusy = this.ownershipLock.busy.asReadonly();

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
    } finally {
      if (request === this.latestRequest) {
        this.releaseLock(this.ratingLock, request);
        this.releaseLock(this.ownershipLock, request);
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

  /**
   * Klick auf `stars` bei der bisherigen Bewertung `myStars`. {@link ratingAction} entscheidet:
   * bewerten (`POST`), ändern (`PUT`) oder nichts. Nach Erfolg lädt `CatalogChanged` neu (A7).
   * @returns `true` bei Erfolg oder ohne Aufruf, `false` bei einem Fehler (Toast, danach Neuladen).
   */
  async rate(myStars: number | null, stars: number): Promise<boolean> {
    const id = this.requireGameId('rate');
    switch (ratingAction(myStars, stars)) {
      case 'rate':
        return this.runLocked(this.ratingLock, id, () =>
          this.api.invoke(rateGame, { id, body: { stars } }),
        );
      case 'change':
        return this.runLocked(this.ratingLock, id, () =>
          this.api.invoke(changeGameRating, { id, body: { newStars: stars } }),
        );
      case 'none':
        return true;
    }
  }

  /** Entfernt die eigene Bewertung. Nach Erfolg lädt `CatalogChanged` neu (A7). */
  async removeRating(): Promise<boolean> {
    const id = this.requireGameId('removeRating');
    return this.runLocked(this.ratingLock, id, () => this.api.invoke(removeGameRating, { id }));
  }

  /**
   * Meldet, dass der Gamer das Spiel besitzt. Nach Erfolg lädt `CatalogChanged` neu (A7).
   * @returns `true` bei Erfolg, `false` bei einem Fehler (Toast, danach Neuladen).
   */
  async reportOwnership(): Promise<boolean> {
    const id = this.requireGameId('reportOwnership');
    return this.runLocked(this.ownershipLock, id, () =>
      this.api.invoke(reportGameOwnership, { id }),
    );
  }

  /** Zieht den eigenen Besitz zurück. Ergebnis und Neuladen wie bei {@link reportOwnership}. */
  async withdrawOwnership(): Promise<boolean> {
    const id = this.requireGameId('withdrawOwnership');
    return this.runLocked(this.ownershipLock, id, () =>
      this.api.invoke(withdrawGameOwnership, { id }),
    );
  }

  /**
   * Führt `call` aus und setzt `lock.busy`. Die Sperre endet erst mit dem nächsten Neuladen, das danach
   * startet: bei Erfolg über `CatalogChanged` (A7) oder nach einem Reconnect, bei einem Fehler über das
   * eigene Neuladen nach dem Toast. So kann kein zweiter Klick mit veraltetem eigenem Eintrag losgehen.
   */
  private async runLocked(
    lock: ReloadLock,
    gameId: string,
    call: () => Promise<unknown>,
  ): Promise<boolean> {
    lock.busy.set(true);
    try {
      await call();
      lock.lockedAfter = this.latestRequest;
      return true;
    } catch (error) {
      this.errors.show(withOwnText(readProblem(error)));
      lock.lockedAfter = this.latestRequest;
      void this.load(gameId);
      return false;
    }
  }

  /** Hebt `lock` auf, wenn `request` nach dem Ende des gesperrten Aufrufs gestartet wurde. */
  private releaseLock(lock: ReloadLock, request: number): void {
    if (lock.lockedAfter !== null && request > lock.lockedAfter) {
      lock.lockedAfter = null;
      lock.busy.set(false);
    }
  }

  private requireGameId(method: string): string {
    if (this.gameId === null) {
      throw new Error(`${method} vor load aufgerufen.`);
    }
    return this.gameId;
  }
}

const OWN_TEXTS: Readonly<Record<string, string>> = {
  'Game.ActorAlreadyRated': ALREADY_RATED_TEXT,
  'Game.ActorRatingNotFound': RATING_NOT_FOUND_TEXT,
  'Game.ActorOwnershipAlreadyReported': ALREADY_OWNED_TEXT,
  'Game.ActorOwnershipNotFound': OWNERSHIP_NOT_FOUND_TEXT,
};

/** Eigene Texte für die fachlichen Fehler von Bewertung und Besitz; `ErrorService` bleibt unverändert. */
function withOwnText(problem: Problem): Problem {
  const message = problem.code === null ? undefined : OWN_TEXTS[problem.code];
  return message === undefined ? problem : { ...problem, message };
}

function withModesSortedByName(game: GameDto): GameDto {
  return { ...game, gameModes: sortByName(game.gameModes) };
}

function sortByName(modes: readonly GameModeDto[]): GameModeDto[] {
  return [...modes].sort((a, b) => a.name.localeCompare(b.name, 'de', { sensitivity: 'base' }));
}
