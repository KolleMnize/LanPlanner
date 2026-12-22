import { DestroyRef, inject, Service, signal } from '@angular/core';
import { Api } from '../../api/api';
import {
  castLanPartyVeto,
  castLanPartyVote,
  changeLanPartyVote,
  getLanPartyRanking,
  proposeGameMode,
  removeLanPartyProposal,
  removeLanPartyVeto,
  removeLanPartyVote,
} from '../../api/functions';
import { RankingEntryDto } from '../../api/models';
import { ErrorService } from '../../core/errors/error.service';
import { Problem, readProblem } from '../../core/errors/problem-details';
import { LiveService } from '../../core/live/live.service';
import { LanPartyDetailsStore } from './lan-party-details.store';
import { ALREADY_VETOED_HINT, voteAction } from './lan-party-proposal-list';

/** Zustand der Vorschlagsliste. `entries` in der Reihenfolge des Ranking-Endpunkts (Entscheidung 1 in #160). */
export type ProposalsState =
  { kind: 'loading' } | { kind: 'failed' } | { kind: 'ready'; entries: RankingEntryDto[] };

/** Toast für `LanParty.GameModeAlreadyProposed` (Annahme 6 in #160). */
export const ALREADY_PROPOSED_TEXT = 'Dieser Modus ist schon vorgeschlagen.';

/** Toast für `LanParty.VotingNotOpen` bei allen Aktionen der Vorschläge (Annahme 6 in #160, Annahme 3 in #164). */
export const PROPOSAL_VOTING_NOT_OPEN_TEXT = 'Die Abstimmung ist nicht offen.';

/** Toast für `Game.ModeNotFound` beim Vorschlagen, Abstimmen und Veto (Annahme 6 in #160, Annahme 3 in #164). */
export const GAME_MODE_NOT_FOUND_TEXT = 'Diesen Modus gibt es nicht mehr.';

/** Toast für `LanParty.NotAModerator` beim Entfernen (Annahme 6 in #160). */
export const PROPOSAL_NOT_A_MODERATOR_TEXT = 'Nur Moderatoren können Vorschläge entfernen.';

/** Toast für `LanParty.GameModeNotProposed` beim Entfernen, Abstimmen und Veto (Annahme 6 in #160, Annahme 3 in #164). */
export const NOT_PROPOSED_TEXT = 'Dieser Vorschlag ist schon entfernt.';

/** Toast für `LanParty.NotAParticipant` bei allen Aktionen der Vorschläge (Annahme 6 in #160, Annahme 3 in #164). */
export const PROPOSAL_NOT_A_PARTICIPANT_TEXT = 'Du nimmst an dieser Veranstaltung nicht teil.';

/** Toast für `LanParty.AlreadyVoted` (Annahme 3 in #164). */
export const ALREADY_VOTED_TEXT = 'Du hast hier schon abgestimmt.';

/** Toast für `LanParty.NotVoted` (Annahme 3 in #164). */
export const NOT_VOTED_TEXT = 'Du hast hier nicht abgestimmt.';

/** Toast für `LanParty.UserAlreadyVetoed`, gleicher Text wie der Hinweis am Knopf (Annahme 3 in #164). */
export const ALREADY_VETOED_TEXT = ALREADY_VETOED_HINT;

/** Toast für `LanParty.NotVetoed` (Annahme 3 in #164). */
export const NOT_VETOED_TEXT = 'Du hast kein Veto gesetzt.';

/**
 * Store der Vorschläge einer Veranstaltung (S16, Annahme 1 in #160). Die Namen kommen aus dem Ranking,
 * weil `LanPartyDto` nur Ids liefert. Wird in `providers` der Detailseite bereitgestellt, neben
 * `LanPartyDetailsStore`. Lädt bei `LanPartyChanged` für diese Veranstaltung, bei jedem `CatalogChanged`
 * (Sterne und Namen im Ranking, Entscheidung 2 in #162) und nach einem Reconnect neu (A7).
 */
@Service({ autoProvided: false })
export class LanPartyProposalsStore {
  private readonly api = inject(Api);
  private readonly errors = inject(ErrorService);
  private readonly details = inject(LanPartyDetailsStore);
  private readonly _state = signal<ProposalsState>({ kind: 'loading' });
  private readonly _removingId = signal<string | null>(null);
  private readonly _busyId = signal<string | null>(null);
  /** Id der Veranstaltung, die zuletzt geladen wurde. Nur für diese zählen Live-Signale. */
  private lanPartyId: string | null = null;
  /** Nummer der jüngsten Anfrage. Ältere Antworten werden verworfen. */
  private latestRequest = 0;

  readonly state = this._state.asReadonly();
  /** Id des Modus, dessen Vorschlag gerade entfernt wird, sonst `null`. */
  readonly removingId = this._removingId.asReadonly();
  /** Id des Modus, dessen Stimme oder Veto gerade gesendet wird, sonst `null`. */
  readonly busyId = this._busyId.asReadonly();

  constructor() {
    const live = inject(LiveService);
    const unsubscribeLanPartyChanged = live.onLanPartyChanged((changedLanPartyId) => {
      if (changedLanPartyId === this.lanPartyId) {
        void this.load(changedLanPartyId);
      }
    });
    const unsubscribeCatalogChanged = live.onCatalogChanged(() => {
      if (this.lanPartyId !== null) {
        void this.load(this.lanPartyId);
      }
    });
    const unsubscribeReconnected = live.onReconnected(() => {
      if (this.lanPartyId !== null) {
        void this.load(this.lanPartyId);
      }
    });
    inject(DestroyRef).onDestroy(() => {
      unsubscribeLanPartyChanged();
      unsubscribeCatalogChanged();
      unsubscribeReconnected();
    });
  }

  /**
   * Lädt die Vorschläge der Veranstaltung `lanPartyId`. Sind schon Daten da, lädt er still neu:
   * kein Ladezustand, und bei einem Fehler bleiben die alten Daten stehen.
   * 404 und 403 `LanParty.NotAParticipant` ergeben `failed` ohne Toast, weil die Detailseite diese Fälle
   * schon anzeigt (gleiche Prüfung wie in `LanPartyDetailsStore`).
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
      const result = await this.api.invoke(getLanPartyRanking, { id: lanPartyId });
      if (request !== this.latestRequest) {
        return;
      }
      this._state.set({ kind: 'ready', entries: result.entries });
    } catch (error) {
      if (request !== this.latestRequest) {
        return;
      }
      const problem = readProblem(error);
      if (
        problem.status === 404 ||
        (problem.status === 403 && problem.code === 'LanParty.NotAParticipant')
      ) {
        this._state.set({ kind: 'failed' });
        return;
      }
      this.errors.show(problem);
      if (!hasData) {
        this._state.set({ kind: 'failed' });
      }
    }
  }

  /**
   * Schlägt den Modus `gameModeId` vor. Bei Erfolg lädt der Store nicht selbst neu,
   * `LanPartyChanged` kommt über den Hub (A7).
   * @returns `true` bei Erfolg. Fehler: Toast, danach laden Vorschläge und Details neu.
   */
  async propose(gameModeId: string): Promise<boolean> {
    const lanPartyId = this.requireLanPartyId('propose');
    try {
      await this.api.invoke(proposeGameMode, { id: lanPartyId, gameModeId });
      return true;
    } catch (error) {
      this.failed(lanPartyId, error);
      return false;
    }
  }

  /**
   * Entfernt den Vorschlag für `gameModeId` (nur Moderatoren, A20). Verhalten wie {@link propose}.
   * Solange der Aufruf läuft, steht `removingId` auf `gameModeId`.
   * @returns `true` bei Erfolg. Fehler: Toast, danach laden Vorschläge und Details neu.
   */
  async remove(gameModeId: string): Promise<boolean> {
    const lanPartyId = this.requireLanPartyId('remove');
    this._removingId.set(gameModeId);
    try {
      await this.api.invoke(removeLanPartyProposal, { id: lanPartyId, gameModeId });
      return true;
    } catch (error) {
      this.failed(lanPartyId, error);
      return false;
    } finally {
      this._removingId.set(null);
    }
  }

  /**
   * Klick auf 👍 oder 👎 beim Vorschlag `gameModeId` (Entscheidung 1 in #164). Die Aktion bestimmt
   * {@link voteAction} aus `myVote` des geladenen Eintrags: abgeben (`POST`), umdrehen (`PUT`) oder
   * entfernen (`DELETE`). Bei Erfolg kein eigenes Neuladen, `LanPartyChanged` kommt über den Hub (A7).
   * Solange der Aufruf läuft, steht `busyId` auf `gameModeId`.
   * @returns `true` bei Erfolg. Fehler: Toast, danach laden Vorschläge und Details neu.
   */
  async vote(gameModeId: string, direction: number): Promise<boolean> {
    const lanPartyId = this.requireLanPartyId('vote');
    const params = { id: lanPartyId, gameModeId };
    switch (voteAction(this.myVoteOf(gameModeId), direction)) {
      case 'cast':
        return this.runBusy(lanPartyId, gameModeId, () =>
          this.api.invoke(castLanPartyVote, { ...params, body: { voteDirection: direction } }),
        );
      case 'change':
        return this.runBusy(lanPartyId, gameModeId, () =>
          this.api.invoke(changeLanPartyVote, params),
        );
      case 'remove':
        return this.runBusy(lanPartyId, gameModeId, () =>
          this.api.invoke(removeLanPartyVote, params),
        );
    }
  }

  /** Setzt das Veto gegen `gameModeId`. Verhalten wie {@link vote}. */
  async castVeto(gameModeId: string): Promise<boolean> {
    const lanPartyId = this.requireLanPartyId('castVeto');
    return this.runBusy(lanPartyId, gameModeId, () =>
      this.api.invoke(castLanPartyVeto, { id: lanPartyId, body: { gameModeId } }),
    );
  }

  /**
   * Entfernt das eigene Veto. Verhalten wie {@link vote}.
   * `gameModeId` geht nicht an das Backend, sie sperrt nur die Zeile über `busyId`.
   */
  async removeVeto(gameModeId: string): Promise<boolean> {
    const lanPartyId = this.requireLanPartyId('removeVeto');
    return this.runBusy(lanPartyId, gameModeId, () =>
      this.api.invoke(removeLanPartyVeto, { id: lanPartyId }),
    );
  }

  /** Eigene Stimme beim Vorschlag `gameModeId` laut geladenem Ranking, `null` ohne Stimme oder Eintrag. */
  private myVoteOf(gameModeId: string): number | null {
    const state = this._state();
    if (state.kind !== 'ready') {
      return null;
    }
    return state.entries.find((entry) => entry.gameModeId === gameModeId)?.myVote ?? null;
  }

  /** Führt `call` aus, während `busyId` auf `gameModeId` steht. Fehler gehen an {@link failed}. */
  private async runBusy(
    lanPartyId: string,
    gameModeId: string,
    call: () => Promise<unknown>,
  ): Promise<boolean> {
    this._busyId.set(gameModeId);
    try {
      await call();
      return true;
    } catch (error) {
      this.failed(lanPartyId, error);
      return false;
    } finally {
      this._busyId.set(null);
    }
  }

  private requireLanPartyId(method: string): string {
    if (this.lanPartyId === null) {
      throw new Error(`${method} vor load aufgerufen.`);
    }
    return this.lanPartyId;
  }

  /** Toast, danach beide Stores neu laden: bei `VotingNotOpen` hat sich auch der Status geändert. */
  private failed(lanPartyId: string, error: unknown): void {
    this.errors.show(withProposalText(readProblem(error)));
    void this.load(lanPartyId);
    void this.details.load(lanPartyId);
  }
}

const PROPOSAL_TEXTS: Readonly<Record<string, string>> = {
  'LanParty.GameModeAlreadyProposed': ALREADY_PROPOSED_TEXT,
  'LanParty.VotingNotOpen': PROPOSAL_VOTING_NOT_OPEN_TEXT,
  'Game.ModeNotFound': GAME_MODE_NOT_FOUND_TEXT,
  'LanParty.NotAModerator': PROPOSAL_NOT_A_MODERATOR_TEXT,
  'LanParty.GameModeNotProposed': NOT_PROPOSED_TEXT,
  'LanParty.NotAParticipant': PROPOSAL_NOT_A_PARTICIPANT_TEXT,
  'LanParty.AlreadyVoted': ALREADY_VOTED_TEXT,
  'LanParty.NotVoted': NOT_VOTED_TEXT,
  'LanParty.UserAlreadyVetoed': ALREADY_VETOED_TEXT,
  'LanParty.NotVetoed': NOT_VETOED_TEXT,
};

/** Eigene Texte für die fachlichen Fehler der Vorschläge, Stimmen und Vetos; `ErrorService` bleibt unverändert. */
function withProposalText(problem: Problem): Problem {
  const message = problem.code === null ? undefined : PROPOSAL_TEXTS[problem.code];
  return message === undefined ? problem : { ...problem, message };
}
