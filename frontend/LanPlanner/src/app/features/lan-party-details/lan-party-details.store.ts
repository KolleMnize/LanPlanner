import { DestroyRef, inject, Service, signal } from '@angular/core';
import { Api } from '../../api/api';
import {
  appointLanPartyModerator,
  changeLanPartyDetails,
  closeLanPartyVoting,
  dismissLanPartyModerator,
  endLanParty,
  getLanParty,
  leaveLanParty,
  openLanPartyVoting,
} from '../../api/functions';
import { LanPartyDto } from '../../api/models';
import { ErrorService } from '../../core/errors/error.service';
import { Problem, readProblem } from '../../core/errors/problem-details';
import { LiveService } from '../../core/live/live.service';
import { lanPartyFieldErrorFor } from '../lan-parties/lan-parties.store';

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

/** Toast, wenn die Veranstaltung beim Bearbeiten schon beendet ist (`LanParty.Ended`, Annahme 5 in #181). */
export const EDIT_ENDED_TEXT = 'Die Veranstaltung ist beendet. Ändern geht nicht mehr.';

/** Toast, wenn der Aufrufer beim Bearbeiten kein Moderator ist (`LanParty.NotAModerator`, Annahme 5 in #181). */
export const EDIT_NOT_A_MODERATOR_TEXT = 'Nur Moderatoren können die Veranstaltung bearbeiten.';

/** Toasts für die fachlichen Fehler beim Ernennen und Entlassen, nach Fehlercode (Annahme 5 in #183). */
export const MODERATOR_ERROR_TEXTS: ReadonlyMap<string, string> = new Map([
  ['LanParty.Ended', 'Die Veranstaltung ist beendet. Moderatoren lassen sich nicht mehr ändern.'],
  ['LanParty.NotAModerator', 'Nur Moderatoren können Moderatoren ernennen oder entlassen.'],
  ['LanParty.TargetNotParticipant', 'Diese Person nimmt nicht mehr teil.'],
  ['LanParty.TargetAlreadyModerator', 'Diese Person ist schon Moderator.'],
  ['LanParty.TargetNotModerator', 'Diese Person ist kein Moderator mehr.'],
  ['LanParty.LastModerator', 'Der letzte Moderator kann nicht entlassen werden.'],
]);

/** Toasts für die fachlichen Fehler beim Beenden, nach Fehlercode (Annahme 5 in #183). */
export const END_ERROR_TEXTS: ReadonlyMap<string, string> = new Map([
  ['LanParty.VotingNotClosed', 'Die Abstimmung ist noch offen. Schließ sie zuerst.'],
  ['LanParty.Ended', 'Die Veranstaltung ist schon beendet.'],
  ['LanParty.NotAModerator', 'Nur Moderatoren können die Veranstaltung beenden.'],
]);

/**
 * `true`, wenn nach diesem Problem kein Bearbeiten mehr möglich ist: Veranstaltung beendet oder weg,
 * oder der Aufrufer ist kein Moderator mehr (Annahme 4 in #181).
 */
export function isEditingOver(problem: Problem): boolean {
  return (
    problem.status === 404 ||
    problem.code === 'LanParty.Ended' ||
    problem.code === 'LanParty.NotAModerator'
  );
}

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
  private readonly _moderatorBusyId = signal<string | null>(null);
  /** Id der Veranstaltung, die zuletzt geladen wurde. Nur für diese zählen Live-Signale. */
  private lanPartyId: string | null = null;
  /** Nummer der jüngsten Anfrage. Ältere Antworten werden verworfen, damit nie veraltete Daten gewinnen. */
  private latestRequest = 0;

  readonly state = this._state.asReadonly();
  /** `true`, solange das Öffnen oder Schließen der Abstimmung läuft. */
  readonly votingSending = this._votingSending.asReadonly();
  /** Id des Teilnehmers, dessen Rolle gerade geändert wird, sonst `null`. */
  readonly moderatorBusyId = this._moderatorBusyId.asReadonly();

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
   * Ändert Name, Start und Ende der geladenen Veranstaltung. Das Backend schreibt immer alle drei Werte.
   * Bei Erfolg lädt der Store nicht selbst neu, das macht `LanPartyChanged` (A7).
   * Feldfehler (siehe `lanPartyFieldErrorFor`) erzeugen keinen Toast, alle anderen schon. Ist die Anzeige
   * nach dem Fehler veraltet, lädt der Store neu.
   * @param start Erster Tag, `yyyy-MM-dd`.
   * @param end Letzter Tag, `yyyy-MM-dd`.
   * @returns `null` bei Erfolg, sonst das Problem.
   */
  async changeDetails(name: string, start: string, end: string): Promise<Problem | null> {
    const lanPartyId = this.lanPartyId;
    if (lanPartyId === null) {
      throw new Error('changeDetails vor load aufgerufen.');
    }
    try {
      await this.api.invoke(changeLanPartyDetails, { id: lanPartyId, body: { name, start, end } });
      return null;
    } catch (error) {
      const problem = readProblem(error);
      if (lanPartyFieldErrorFor(problem) === null) {
        this.errors.show(withEditText(problem));
      }
      if (isEditingOver(problem) || problem.code?.endsWith('ConcurrentlyModified')) {
        void this.load(lanPartyId);
      }
      return problem;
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

  /**
   * Ernennt den Teilnehmer `userId` zum Moderator. Bei Erfolg lädt der Store nicht selbst neu,
   * das macht `LanPartyChanged` (A7).
   * @returns `true` bei Erfolg. Fehler erscheinen als Toast, danach lädt der Store neu.
   */
  appointModerator(userId: string): Promise<boolean> {
    return this.changeModerator(userId, 'appointModerator', (id) =>
      this.api.invoke(appointLanPartyModerator, { id, userId }),
    );
  }

  /**
   * Entlässt den Moderator `userId`, auch sich selbst. Verhalten wie {@link appointModerator}.
   * @returns `true` bei Erfolg. Fehler erscheinen als Toast, danach lädt der Store neu.
   */
  dismissModerator(userId: string): Promise<boolean> {
    return this.changeModerator(userId, 'dismissModerator', (id) =>
      this.api.invoke(dismissLanPartyModerator, { id, userId }),
    );
  }

  /**
   * Beendet die geladene Veranstaltung endgültig. Geht nur bei geschlossener Abstimmung.
   * Neuladen wie bei {@link appointModerator}.
   * @returns `true` bei Erfolg. Fehler erscheinen als Toast, danach lädt der Store neu.
   */
  endLanParty(): Promise<boolean> {
    return this.runModeration('endLanParty', END_ERROR_TEXTS, (id) =>
      this.api.invoke(endLanParty, { id }),
    );
  }

  private async changeModerator(
    userId: string,
    action: string,
    call: (lanPartyId: string) => Promise<void>,
  ): Promise<boolean> {
    this._moderatorBusyId.set(userId);
    try {
      return await this.runModeration(action, MODERATOR_ERROR_TEXTS, call);
    } finally {
      this._moderatorBusyId.set(null);
    }
  }

  /** Ablauf der Moderator-Aktionen. Codes ohne Eintrag in `texts` behalten den Text aus `ErrorService`. */
  private async runModeration(
    action: string,
    texts: ReadonlyMap<string, string>,
    call: (lanPartyId: string) => Promise<void>,
  ): Promise<boolean> {
    const lanPartyId = this.lanPartyId;
    if (lanPartyId === null) {
      throw new Error(`${action} vor load aufgerufen.`);
    }
    try {
      await call(lanPartyId);
      return true;
    } catch (error) {
      const problem = readProblem(error);
      const message = texts.get(problem.code ?? '') ?? problem.message;
      this.errors.show({ ...problem, message });
      void this.load(lanPartyId);
      return false;
    }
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

/** Eigene Texte für die fachlichen Fehler beim Bearbeiten (Annahme 5 in #181). */
function withEditText(problem: Problem): Problem {
  if (problem.code === 'LanParty.Ended') {
    return { ...problem, message: EDIT_ENDED_TEXT };
  }
  if (problem.code === 'LanParty.NotAModerator') {
    return { ...problem, message: EDIT_NOT_A_MODERATOR_TEXT };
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
