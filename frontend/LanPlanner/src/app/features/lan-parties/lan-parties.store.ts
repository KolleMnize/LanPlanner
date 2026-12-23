import { DestroyRef, inject, Service, signal } from '@angular/core';
import { Api } from '../../api/api';
import { createLanParty, getLanParties, joinLanParty } from '../../api/functions';
import { LanPartyListItemDto } from '../../api/models';
import { ErrorService } from '../../core/errors/error.service';
import { Problem, readProblem } from '../../core/errors/problem-details';
import { LiveService } from '../../core/live/live.service';

/** Zustand der Veranstaltungsliste. `lanParties` in der Reihenfolge des Backends. */
export type LanPartiesState =
  | { kind: 'loading' }
  | { kind: 'failed' }
  | { kind: 'ready'; lanParties: readonly LanPartyListItemDto[] };

/** Text am Feld, wenn das Backend keinen Text mitschickt. */
export const FALLBACK_LAN_PARTY_FIELD_ERROR_TEXT = 'Diese Eingabe geht nicht.';

/** Fachlicher Fehler, der beim Anlegen oder Bearbeiten einer Veranstaltung an einem Feld erscheint (A22). */
export interface LanPartyFieldError {
  field: 'name' | 'end';
  text: string;
}

/**
 * Ordnet ein Problem beim Anlegen oder Bearbeiten einer Veranstaltung einem Feld zu (Annahme 7 in #150).
 * Nur fachliche 400/409 gehören ans Feld, `…ConcurrentlyModified` (A22) und `LanParty.Ended` (#181) nicht.
 * `LanParty.EndBeforeStart` gehört zum Ende, alles andere zum Namen.
 * @returns `null`, wenn das Problem als Toast erscheinen soll.
 */
export function lanPartyFieldErrorFor(problem: Problem): LanPartyFieldError | null {
  if (problem.status !== 400 && problem.status !== 409) {
    return null;
  }
  if (problem.code?.endsWith('ConcurrentlyModified') || problem.code === 'LanParty.Ended') {
    return null;
  }
  return {
    field: problem.code === 'LanParty.EndBeforeStart' ? 'end' : 'name',
    text: problem.message ?? FALLBACK_LAN_PARTY_FIELD_ERROR_TEXT,
  };
}

/**
 * Store der Seite „Veranstaltungen“. Wird in `providers` der Seite bereitgestellt und lebt so lange wie sie.
 * Kein Live-Update (Entscheidung 1 in #150): lädt beim Öffnen, nach eigenen Aktionen und nach einem
 * Reconnect neu.
 */
@Service({ autoProvided: false })
export class LanPartiesStore {
  private readonly api = inject(Api);
  private readonly errors = inject(ErrorService);
  private readonly _state = signal<LanPartiesState>({ kind: 'loading' });
  private readonly _joiningId = signal<string | null>(null);
  /** Nummer der jüngsten Anfrage. Ältere Antworten werden verworfen, damit nie veraltete Daten gewinnen. */
  private latestRequest = 0;

  readonly state = this._state.asReadonly();
  /** Id der Veranstaltung, der gerade beigetreten wird, sonst `null`. */
  readonly joiningId = this._joiningId.asReadonly();

  constructor() {
    const unsubscribeReconnected = inject(LiveService).onReconnected(() => void this.load());
    inject(DestroyRef).onDestroy(() => unsubscribeReconnected());
  }

  /**
   * Lädt die Liste. Sind schon Daten da, lädt sie still neu: kein Ladezustand, und bei einem
   * Fehler bleiben die alten Daten stehen. Fehler erscheinen als Toast.
   */
  async load(): Promise<void> {
    const request = ++this.latestRequest;
    const hasData = this._state().kind === 'ready';
    if (!hasData) {
      this._state.set({ kind: 'loading' });
    }
    try {
      const result = await this.api.invoke(getLanParties);
      if (request !== this.latestRequest) {
        return;
      }
      this._state.set({ kind: 'ready', lanParties: result.lanParties });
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
   * Legt eine Veranstaltung an und lädt nach Erfolg die Liste neu.
   * @param start Erster Tag, `yyyy-MM-dd`.
   * @param end Letzter Tag, `yyyy-MM-dd`.
   * @returns die neue `lanPartyId` bei Erfolg, sonst das Problem. Feldfehler (siehe
   *   `lanPartyFieldErrorFor`) erzeugen keinen Toast, alle anderen erscheinen zusätzlich als Toast.
   */
  async createLanParty(
    name: string,
    start: string,
    end: string,
  ): Promise<{ lanPartyId: string } | Problem> {
    try {
      const result = await this.api.invoke(createLanParty, { body: { name, start, end } });
      void this.load();
      return { lanPartyId: result.lanPartyId };
    } catch (error) {
      const problem = readProblem(error);
      if (lanPartyFieldErrorFor(problem) === null) {
        this.errors.show(problem);
      }
      return problem;
    }
  }

  /**
   * Tritt einer Veranstaltung bei. Fehler erscheinen als Toast; die Liste lädt danach in jedem Fall neu.
   * Läuft schon ein Beitritt, passiert nichts (Doppelklick). `joiningId` bleibt bis nach dem Neuladen
   * gesetzt, sonst wäre der alte Knopf „Beitreten“ kurz wieder klickbar.
   */
  async join(lanPartyId: string): Promise<void> {
    if (this._joiningId() !== null) {
      return;
    }
    this._joiningId.set(lanPartyId);
    try {
      try {
        await this.api.invoke(joinLanParty, { id: lanPartyId });
      } catch (error) {
        this.errors.show(readProblem(error));
      }
      await this.load();
    } finally {
      this._joiningId.set(null);
    }
  }
}
