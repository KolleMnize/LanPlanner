import { Component, computed, input, output } from '@angular/core';
import { RankingEntryDto } from '../../api/models';
import { formatStars } from '../catalog/catalog-table';

/** Text für einen Vorschlag, dessen Spiel oder Modus es nicht mehr gibt (F15). */
export const UNAVAILABLE_TEXT = 'nicht mehr vorhanden';

/** `true`, wenn Spiel oder Modus nicht mehr vorhanden ist (F15). */
export function isUnavailable(entry: RankingEntryDto): boolean {
  return entry.gameName === null || entry.gameModeName === null;
}

/** „Spielname (Modus)“, oder {@link UNAVAILABLE_TEXT}, wenn ein Name fehlt. */
export function proposalLabel(entry: RankingEntryDto): string {
  return isUnavailable(entry) ? UNAVAILABLE_TEXT : `${entry.gameName} (${entry.gameModeName})`;
}

/**
 * Anteil der Teilnehmer, die das Spiel besitzen: „38 % (3 von 8)“, auf ganze Prozent gerundet (#185).
 * „–“, wenn das Spiel nicht mehr vorhanden ist. Das Ranking sehen nur Teilnehmer (R1),
 * deshalb ist `participantCount` nie 0.
 */
export function ownerShareText(entry: RankingEntryDto): string {
  if (isUnavailable(entry)) {
    return '–';
  }
  const percent = Math.round((entry.ownerCount / entry.participantCount) * 100);
  return `${percent} % (${entry.ownerCount} von ${entry.participantCount})`;
}

/** Werte von `myVote` aus dem Backend (`VoteDirection`: Up = 0, Down = 1). */
export const VOTE_UP = 0;
export const VOTE_DOWN = 1;

/** Text für „Deine Stimme“: `👍` bei {@link VOTE_UP}, `👎` bei {@link VOTE_DOWN}, `–` ohne Stimme (Annahme 4 in #162). */
export function myVoteText(myVote: number | null): string {
  return myVote === VOTE_UP ? '👍' : myVote === VOTE_DOWN ? '👎' : '–';
}

/** Vorlesetext für „Deine Stimme“ (Annahme 4 in #162). */
export function myVoteLabel(myVote: number | null): string {
  return `Deine Stimme: ${myVote === VOTE_UP ? 'dafür' : myVote === VOTE_DOWN ? 'dagegen' : 'keine'}`;
}

/** Aktion für einen Klick auf 👍 oder 👎. */
export type VoteAction = 'cast' | 'change' | 'remove';

/** Klick auf 👍 ({@link VOTE_UP}) oder 👎 ({@link VOTE_DOWN}) in der Zeile `gameModeId`. */
export interface VoteRequest {
  readonly gameModeId: string;
  readonly direction: number;
}

/**
 * Aktion für einen Klick auf `direction` bei der bisherigen Stimme `myVote` (Entscheidung 1 in #164):
 * ohne Stimme abgeben, gleiche Richtung entfernen, andere Richtung umdrehen.
 */
export function voteAction(myVote: number | null, direction: number): VoteAction {
  if (myVote === null) {
    return 'cast';
  }
  return myVote === direction ? 'remove' : 'change';
}

/** Hinweis am gesperrten Knopf „Veto“, wenn der Gamer schon ein Veto hat (Annahme 5 in #164). */
export const ALREADY_VETOED_HINT = 'Du hast schon ein Veto gesetzt.';

/**
 * Ranking der Vorschläge einer Veranstaltung als Tabelle (S16, ausgebaut in S17 nach F15).
 * Zeigt nur an, sortiert und lädt nicht: die Reihenfolge kommt vom Ranking-Endpunkt.
 * Einträge mit Veto sind ausgegraut und bleiben an ihrer Position. Bei nicht mehr vorhandenen
 * Einträgen stehen Sterne, Bewertungen und Besitz als „–“ (Annahme 3 in #162, Annahme 4 in #185).
 * Moderatoren sehen je Eintrag „Entfernen“ (A20), ohne Bestätigung (Entscheidung 3 in #160).
 * Der Klick meldet nur `remove`, den Aufruf macht die Seite.
 * Ab S18 (#164) gibt es bei `canVote` Knöpfe für Stimme und Veto. Auch sie melden nur `vote`, `castVeto`
 * und `removeVeto`. In Zeilen „nicht mehr vorhanden“ gibt es nur Entfernen (Entscheidung 3 in #164).
 */
@Component({
  selector: 'app-lan-party-proposal-list',
  template: `
    @if (entries().length === 0) {
      <p class="text-body-secondary" data-testid="no-proposals">Noch keine Vorschläge.</p>
    } @else {
      <div class="table-responsive">
        <table class="table align-middle ranking" role="table">
          <caption class="visually-hidden">
            Ranking der Vorschläge
          </caption>
          <thead role="rowgroup">
            <tr role="row">
              <th role="columnheader" scope="col">Spiel (Modus)</th>
              <th role="columnheader" scope="col" class="text-end">Score</th>
              <th role="columnheader" scope="col" class="text-end">Stimmen (dafür / dagegen)</th>
              <th role="columnheader" scope="col" class="text-end">Vetos</th>
              <th role="columnheader" scope="col" class="text-end">Sterne (Schnitt)</th>
              <th role="columnheader" scope="col" class="text-end">Bewertungen</th>
              <th role="columnheader" scope="col" class="text-end">Besitz</th>
              <th role="columnheader" scope="col" class="text-center">Deine Stimme</th>
              <th role="columnheader" scope="col" class="text-center">Dein Veto</th>
              @if (canRemove()) {
                <th role="columnheader" scope="col">
                  <span class="visually-hidden">Aktionen</span>
                </th>
              }
            </tr>
          </thead>
          <tbody role="rowgroup">
            @for (entry of entries(); track entry.gameModeId) {
              @let label = labelOf(entry);
              @let unavailable = isUnavailable(entry);
              @let vetoed = entry.vetoCount > 0;
              <tr role="row" data-testid="proposal">
                <td role="cell" [class.text-body-secondary]="vetoed" data-testid="proposal-label">
                  {{ label }}
                </td>
                <td
                  role="cell"
                  data-label="Score"
                  [class.text-body-secondary]="vetoed"
                  class="text-end"
                  data-testid="score"
                >
                  {{ entry.score }}
                </td>
                <td
                  role="cell"
                  data-label="Stimmen (dafür / dagegen)"
                  [class.text-body-secondary]="vetoed"
                  class="text-end"
                  data-testid="votes"
                >
                  {{ entry.upVotes }} / {{ entry.downVotes }}
                </td>
                <td
                  role="cell"
                  data-label="Vetos"
                  [class.text-body-secondary]="vetoed"
                  class="text-end"
                  data-testid="vetos"
                >
                  {{ entry.vetoCount }}
                </td>
                <td
                  role="cell"
                  data-label="Sterne (Schnitt)"
                  [class.text-body-secondary]="vetoed"
                  class="text-end"
                  data-testid="stars"
                >
                  {{ unavailable ? '–' : formatStars(entry.averageStars) }}
                </td>
                <td
                  role="cell"
                  data-label="Bewertungen"
                  [class.text-body-secondary]="vetoed"
                  class="text-end"
                  data-testid="ratings"
                >
                  {{ unavailable ? '–' : entry.ratingCount }}
                </td>
                <td
                  role="cell"
                  data-label="Besitz"
                  [class.text-body-secondary]="vetoed"
                  class="text-end text-nowrap"
                  data-testid="owner-share"
                >
                  {{ ownerShareOf(entry) }}
                </td>
                @let busy = busyId() === entry.gameModeId;
                <td
                  role="cell"
                  data-label="Deine Stimme"
                  [class.text-body-secondary]="vetoed"
                  class="wide text-center text-nowrap"
                >
                  @if (canVote() && (!unavailable || entry.myVote !== null)) {
                    @if (!unavailable || entry.myVote === VOTE_UP) {
                      <button
                        type="button"
                        class="btn btn-sm"
                        [class.btn-success]="entry.myVote === VOTE_UP"
                        [class.btn-outline-success]="entry.myVote !== VOTE_UP"
                        data-testid="vote-up"
                        [attr.data-focus-key]="'up-' + entry.gameModeId"
                        [attr.aria-pressed]="entry.myVote === VOTE_UP"
                        [disabled]="busy"
                        (click)="vote.emit({ gameModeId: entry.gameModeId, direction: VOTE_UP })"
                      >
                        <span aria-hidden="true">👍</span>
                        <span class="visually-hidden">dafür: {{ label }}</span>
                      </button>
                    }
                    @if (!unavailable || entry.myVote === VOTE_DOWN) {
                      <button
                        type="button"
                        class="btn btn-sm ms-1"
                        [class.btn-danger]="entry.myVote === VOTE_DOWN"
                        [class.btn-outline-danger]="entry.myVote !== VOTE_DOWN"
                        data-testid="vote-down"
                        [attr.data-focus-key]="'down-' + entry.gameModeId"
                        [attr.aria-pressed]="entry.myVote === VOTE_DOWN"
                        [disabled]="busy"
                        (click)="vote.emit({ gameModeId: entry.gameModeId, direction: VOTE_DOWN })"
                      >
                        <span aria-hidden="true">👎</span>
                        <span class="visually-hidden">dagegen: {{ label }}</span>
                      </button>
                    }
                  } @else {
                    <span aria-hidden="true" data-testid="my-vote">{{
                      voteTextOf(entry.myVote)
                    }}</span>
                    <span class="visually-hidden" data-testid="my-vote-label">{{
                      voteLabelOf(entry.myVote)
                    }}</span>
                  }
                </td>
                <td
                  role="cell"
                  data-label="Dein Veto"
                  [class.text-body-secondary]="vetoed"
                  class="wide text-center text-nowrap"
                >
                  @if (canVote() && entry.vetoedByMe) {
                    <button
                      type="button"
                      class="btn btn-sm btn-outline-warning"
                      data-testid="remove-veto"
                      [attr.data-focus-key]="'veto-' + entry.gameModeId"
                      [attr.aria-label]="'Veto gegen ' + label + ' entfernen'"
                      [disabled]="busy"
                      (click)="removeVeto.emit(entry.gameModeId)"
                    >
                      Veto entfernen
                    </button>
                  } @else if (canVote() && !unavailable) {
                    <button
                      type="button"
                      class="btn btn-sm btn-outline-warning"
                      data-testid="cast-veto"
                      [attr.data-focus-key]="'veto-' + entry.gameModeId"
                      [attr.aria-label]="'Veto gegen ' + label"
                      [attr.title]="hasMyVeto() ? ALREADY_VETOED_HINT : null"
                      [disabled]="busy || hasMyVeto()"
                      (click)="castVeto.emit(entry.gameModeId)"
                    >
                      Veto
                    </button>
                  } @else if (entry.vetoedByMe) {
                    <span class="badge text-bg-warning" data-testid="my-veto">Veto</span>
                  }
                </td>
                @if (canRemove()) {
                  <td role="cell" class="wide text-end">
                    <button
                      type="button"
                      class="btn btn-sm btn-outline-danger"
                      data-testid="remove-proposal"
                      [attr.data-focus-key]="'remove-' + entry.gameModeId"
                      [attr.aria-label]="'Vorschlag ' + label + ' entfernen'"
                      [disabled]="removingId() !== null"
                      (click)="remove.emit(entry.gameModeId)"
                    >
                      Entfernen
                    </button>
                  </td>
                }
              </tr>
            }
          </tbody>
        </table>
      </div>
    }
  `,
  // Unter 992 px (Stufe `lg`) wird jede Zeile zur Karte (S20, #188). Das HTML bleibt eine Tabelle.
  // `display: grid/flex` nimmt ihr in manchen Browsern die Bedeutung, darum die Rollen im Template.
  styles: `
    @media (max-width: 991.98px) {
      .ranking thead {
        position: absolute;
        width: 1px;
        height: 1px;
        overflow: hidden;
        clip-path: inset(50%);
      }

      .ranking,
      .ranking tbody {
        display: block;
      }

      .ranking tbody tr {
        display: grid;
        grid-template-columns: 1fr 1fr;
        column-gap: 1rem;
        padding-block: 0.75rem;
        border-bottom: 1px solid var(--bs-border-color);
      }

      .ranking tbody tr:last-child {
        border-bottom: 0;
      }

      .ranking td {
        padding: 0.25rem 0;
        border: 0;
        text-align: start !important;
      }

      /* Name des Vorschlags als Titel der Karte */
      .ranking td:first-child {
        grid-column: 1 / -1;
        font-weight: 600;
        overflow-wrap: anywhere;
      }

      .ranking td[data-label]::before {
        content: attr(data-label);
        display: block;
        color: var(--bs-secondary-color);
        font-size: 0.875rem;
        white-space: normal;
      }

      /* Knöpfe über die ganze Breite: Beschriftung links, Knöpfe rechts */
      .ranking td.wide {
        grid-column: 1 / -1;
        display: flex;
        align-items: center;
        justify-content: flex-end;
        gap: 0.5rem;
      }

      /* „Dein Veto“ ohne Knopf und Badge */
      .ranking td.wide:not(:has(> *)) {
        display: none;
      }

      .ranking td.wide::before {
        margin-inline-end: auto;
      }
    }
  `,
})
export class LanPartyProposalList {
  readonly entries = input.required<RankingEntryDto[]>();
  /** `true` für Moderatoren bei offener Abstimmung. */
  readonly canRemove = input(false);
  /** Id des Modus, dessen Vorschlag gerade entfernt wird. Sperrt alle Knöpfe „Entfernen“. */
  readonly removingId = input<string | null>(null);
  /** Moderator will den Vorschlag für diese `gameModeId` entfernen. */
  readonly remove = output<string>();
  /** `true` bei offener Abstimmung einer laufenden Veranstaltung: Knöpfe für Stimme und Veto. */
  readonly canVote = input(false);
  /** Id des Modus, dessen Stimme oder Veto gerade gesendet wird. Sperrt die Knöpfe dieser Zeile. */
  readonly busyId = input<string | null>(null);
  /** Klick auf 👍 oder 👎. Welche Aktion daraus wird, entscheidet {@link voteAction}. */
  readonly vote = output<VoteRequest>();
  /** Gamer will ein Veto gegen diese `gameModeId` setzen. */
  readonly castVeto = output<string>();
  /** Gamer will sein Veto entfernen. Die `gameModeId` dient nur dazu, die Zeile zu sperren. */
  readonly removeVeto = output<string>();

  /** `true`, wenn der Gamer schon ein Veto hat: dann sind alle Knöpfe „Veto“ gesperrt (Entscheidung 2 in #164). */
  protected readonly hasMyVeto = computed(() => this.entries().some((entry) => entry.vetoedByMe));
  protected readonly VOTE_UP = VOTE_UP;
  protected readonly VOTE_DOWN = VOTE_DOWN;
  protected readonly ALREADY_VETOED_HINT = ALREADY_VETOED_HINT;

  protected readonly labelOf = proposalLabel;
  protected readonly isUnavailable = isUnavailable;
  protected readonly formatStars = formatStars;
  protected readonly ownerShareOf = ownerShareText;
  protected readonly voteTextOf = myVoteText;
  protected readonly voteLabelOf = myVoteLabel;
}
