import { DestroyRef, inject, Service, signal } from '@angular/core';
import { Api } from '../../api/api';
import {
  closeLanPartyVoting,
  getLanParty,
  leaveLanParty,
  openLanPartyVoting,
} from '../../api/functions';
import { LanPartyDto } from '../../api/models';
import { ErrorService } from '../../core/errors/error.service';
import { Problem, readProblem } from '../../core/errors/problem-details';
import { LiveService } from '../../core/live/live.service';

/** Zustand der Detailseite einer Veranstaltung. `participants` in der Reihenfolge des Backends. */
export type LanPartyDetailsState =
  | { kind: 'loading' }
  | { kind: 'notFound' }
  | { kind: 'forbidden' }
  | { kind: 'failed' }
  | { kind: 'ready'; lanParty: LanPartyDto };

/** Toast, wenn der letzte Moderator gehen will (`LanParty.LastModerator`, Annahme 3 in #155). */
export const LAST_MODERATOR_TEXT =
  'Du bist der letzte Moderator und kannst die Veranstaltung nicht verlassen.';

/** Toast, wenn die Veranstaltung schon beendet ist (`LanParty.Ended`, Annahme 3 in #155). */
export const ENDED_TEXT = 'Die Veranstaltung ist beendet. Verlassen geht nicht mehr.';

/** `true`, wenn `userId` in `lanParty` Moderator ist (A20). */
export function isModerator(lanParty: LanPartyDto, userId: string): boolean {
  return lanParty.participants.some(
    (participant) => participant.userId === userId && participant.isModerator,
  );
}

/** Richtung beim Umschalten der Abstimmung. */
export type VotingDirection = 'open' | 'close';

/** Toast, wenn die Abstimmung beim Öffnen schon offen ist (`LanParty.VotingNotClosed`, Annahme 2 in #158). */
export const VOTING_ALREADY_OPEN_TEXT = 'Die Abstimmung ist schon offen.';

/** Toast, wenn die Abstimmung beim Schließen schon geschlossen ist (`LanParty.VotingNotOpen`, Annahme 2 in #158). */
export const VOTING_ALREADY_CLOSED_TEXT = 'Die Abstimmung ist schon geschlossen.';

/** Toast, wenn die Veranstaltung beendet ist (`LanParty.Ended`, Annahme 2 in #158). */
export const VOTING_ENDED_TEXT =
  'Die Veranstaltung ist beendet. Die Abstimmung lässt sich nicht mehr ändern.';

/** Toast, wenn der Aufrufer kein Moderator ist (`LanParty.NotAModerator`, Annahme 2 in #158). */
export const NOT_A_MODERATOR_TEXT = 'Nur Moderatoren können die Abstimmung öffnen oder schließen.';

/**
 * Store der Detailseite einer Veranstaltung (F26). Wird in `providers` der Seite bereitgestellt und lebt so lange wie sie.
 * Lädt bei `LanPartyChanged` für diese Veranstaltung und nach einem Reconnect neu (F27, A7).
 * Der Beitritt zur Hub-Gruppe ist Sache der Seite.
 */
@Service({ autoProvided: false })
export class LanPartyDetailsStore {
  private readonly api = inject(Api);
  private readonly errors = inject(ErrorService);
  private readonly _state = signal<LanPartyDetailsState>({ kind: 'loading' });
  private readonly _votingSending = signal(false);
  /** Id der Veranstaltung, die zuletzt geladen wurde. Nur für diese zählen Live-Signale. */
  private lanPartyId: string | null = null;
  /** Nummer der jüngsten Anfrage. Ältere Antworten werden verworfen, damit nie veraltete Daten gewinnen. */
  private latestRequest = 0;

  readonly state = this._state.asReadonly();
  /** `true`, solange das Öffnen oder Schließen der Abstimmung läuft. */
  readonly votingSending = this._votingSending.asReadonly();

  constructor() {
    const live = inject(LiveService);
    const unsubscribeLanPartyChanged = live.onLanPartyChanged((changedLanPartyId) => {
      if (changedLanPartyId === this.lanPartyId) {
        void this.load(changedLanPartyId);
      }
    });
    const unsubscribeReconnected = live.onReconnected(() => {
      if (this.lanPartyId !== null) {
        void this.load(this.lanPartyId);
      }
    });
    inject(DestroyRef).onDestroy(() => {
      unsubscribeLanPartyChanged();
      unsubscribeReconnected();
    });
  }

  /**
   * Lädt die Veranstaltung `lanPartyId`. Sind von ihr schon Daten da, lädt er still neu:
   * kein Ladezustand, und bei einem Fehler bleiben die alten Daten stehen.
   * 404 ergibt `notFound`, 403 `LanParty.NotAParticipant` ergibt `forbidden` (R1), beides ohne Toast.
   * Andere Fehler erscheinen als Toast.
   */
  async load(lanPartyId: string): Promise<void> {
    const request = ++this.latestRequest;
    const hasData = lanPartyId === this.lanPartyId && this._state().kind === 'ready';
    this.lanPartyId = lanPartyId;
    if (!hasData) {
      this._state.set({ kind: 'loading' });
    }
    try {
      const result = await this.api.invoke(getLanParty, { id: lanPartyId });
      if (request !== this.latestRequest) {
        return;
      }
      this._state.set({ kind: 'ready', lanParty: result.lanParty });
    } catch (error) {
      if (request !== this.latestRequest) {
        return;
      }
      const problem = readProblem(error);
      if (problem.status === 404) {
        this._state.set({ kind: 'notFound' });
        return;
      }
      if (problem.status === 403 && problem.code === 'LanParty.NotAParticipant') {
        this._state.set({ kind: 'forbidden' });
        return;
      }
      this.errors.show(problem);
      if (!hasData) {
        this._state.set({ kind: 'failed' });
      }
    }
  }

  /**
   * Verlässt die geladene Veranstaltung.
   * @returns `true` bei Erfolg. Fehler erscheinen als Toast, danach lädt der Store neu.
   */
  async leave(): Promise<boolean> {
    const lanPartyId = this.lanPartyId;
    if (lanPartyId === null) {
      throw new Error('leave vor load aufgerufen.');
    }
    try {
      await this.api.invoke(leaveLanParty, { id: lanPartyId });
      return true;
    } catch (error) {
      this.errors.show(withLeaveText(readProblem(error)));
      void this.load(lanPartyId);
      return false;
    }
  }

  /**
   * Öffnet die Abstimmung der geladenen Veranstaltung. Bei Erfolg lädt der Store nicht selbst neu,
   * das Signal `LanPartyChanged` kommt über den Hub (A7).
   * @returns `true` bei Erfolg. Fehler erscheinen als Toast, danach lädt der Store neu.
   */
  openVoting(): Promise<boolean> {
    return this.changeVoting('open');
  }

  /**
   * Schließt die Abstimmung der geladenen Veranstaltung. Verhalten wie {@link openVoting}.
   * @returns `true` bei Erfolg. Fehler erscheinen als Toast, danach lädt der Store neu.
   */
  closeVoting(): Promise<boolean> {
    return this.changeVoting('close');
  }

  private async changeVoting(direction: VotingDirection): Promise<boolean> {
    const lanPartyId = this.lanPartyId;
    if (lanPartyId === null) {
      throw new Error(`${direction}Voting vor load aufgerufen.`);
    }
    this._votingSending.set(true);
    try {
      const endpoint = direction === 'open' ? openLanPartyVoting : closeLanPartyVoting;
      await this.api.invoke(endpoint, { id: lanPartyId });
      return true;
    } catch (error) {
      this.errors.show(withVotingText(readProblem(error), direction));
      void this.load(lanPartyId);
      return false;
    } finally {
      this._votingSending.set(false);
    }
  }
}

/** Eigene Texte für die fachlichen Fehler beim Verlassen; `ErrorService` bleibt unverändert. */
function withLeaveText(problem: Problem): Problem {
  if (problem.code === 'LanParty.LastModerator') {
    return { ...problem, message: LAST_MODERATOR_TEXT };
  }
  if (problem.code === 'LanParty.Ended') {
    return { ...problem, message: ENDED_TEXT };
  }
  return problem;
}

/** Eigene Texte für die fachlichen Fehler beim Öffnen und Schließen der Abstimmung (Annahme 2 in #158). */
function withVotingText(problem: Problem, direction: VotingDirection): Problem {
  if (direction === 'open' && problem.code === 'LanParty.VotingNotClosed') {
    return { ...problem, message: VOTING_ALREADY_OPEN_TEXT };
  }
  if (direction === 'close' && problem.code === 'LanParty.VotingNotOpen') {
    return { ...problem, message: VOTING_ALREADY_CLOSED_TEXT };
  }
  if (problem.code === 'LanParty.Ended') {
    return { ...problem, message: VOTING_ENDED_TEXT };
  }
  if (problem.code === 'LanParty.NotAModerator') {
    return { ...problem, message: NOT_A_MODERATOR_TEXT };
  }
  return problem;
}
