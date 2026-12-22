import { Component, input, output } from '@angular/core';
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

/**
 * Ranking der Vorschläge einer Veranstaltung als Tabelle (S16, ausgebaut in S17 nach F15).
 * Zeigt nur an, sortiert und lädt nicht: die Reihenfolge kommt vom Ranking-Endpunkt.
 * Einträge mit Veto sind ausgegraut und bleiben an ihrer Position. Bei nicht mehr vorhandenen
 * Einträgen stehen Sterne und Bewertungen als „–“ (Annahme 3 in #162).
 * Moderatoren sehen je Eintrag „Entfernen“ (A20), ohne Bestätigung (Entscheidung 3 in #160).
 * Der Klick meldet nur `remove`, den Aufruf macht die Seite.
 */
@Component({
  selector: 'app-lan-party-proposal-list',
  template: `
    @if (entries().length === 0) {
      <p class="text-body-secondary" data-testid="no-proposals">Noch keine Vorschläge.</p>
    } @else {
      <div class="table-responsive">
        <table class="table align-middle">
          <caption class="visually-hidden">
            Ranking der Vorschläge
          </caption>
          <thead>
            <tr>
              <th scope="col">Spiel (Modus)</th>
              <th scope="col" class="text-end">Score</th>
              <th scope="col" class="text-end">Stimmen (dafür / dagegen)</th>
              <th scope="col" class="text-end">Vetos</th>
              <th scope="col" class="text-end">Sterne (Schnitt)</th>
              <th scope="col" class="text-end">Bewertungen</th>
              <th scope="col" class="text-center">Deine Stimme</th>
              <th scope="col" class="text-center">Dein Veto</th>
              @if (canRemove()) {
                <th scope="col"><span class="visually-hidden">Aktionen</span></th>
              }
            </tr>
          </thead>
          <tbody>
            @for (entry of entries(); track entry.gameModeId) {
              @let label = labelOf(entry);
              @let unavailable = isUnavailable(entry);
              @let vetoed = entry.vetoCount > 0;
              <tr data-testid="proposal">
                <td [class.text-body-secondary]="vetoed" data-testid="proposal-label">
                  {{ label }}
                </td>
                <td [class.text-body-secondary]="vetoed" class="text-end" data-testid="score">
                  {{ entry.score }}
                </td>
                <td [class.text-body-secondary]="vetoed" class="text-end" data-testid="votes">
                  {{ entry.upVotes }} / {{ entry.downVotes }}
                </td>
                <td [class.text-body-secondary]="vetoed" class="text-end" data-testid="vetos">
                  {{ entry.vetoCount }}
                </td>
                <td [class.text-body-secondary]="vetoed" class="text-end" data-testid="stars">
                  {{ unavailable ? '–' : formatStars(entry.averageStars) }}
                </td>
                <td [class.text-body-secondary]="vetoed" class="text-end" data-testid="ratings">
                  {{ unavailable ? '–' : entry.ratingCount }}
                </td>
                <td [class.text-body-secondary]="vetoed" class="text-center">
                  <span aria-hidden="true" data-testid="my-vote">{{
                    voteTextOf(entry.myVote)
                  }}</span>
                  <span class="visually-hidden" data-testid="my-vote-label">{{
                    voteLabelOf(entry.myVote)
                  }}</span>
                </td>
                <td [class.text-body-secondary]="vetoed" class="text-center">
                  @if (entry.vetoedByMe) {
                    <span class="badge text-bg-warning" data-testid="my-veto">Veto</span>
                  }
                </td>
                @if (canRemove()) {
                  <td class="text-end">
                    <button
                      type="button"
                      class="btn btn-sm btn-outline-danger"
                      data-testid="remove-proposal"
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
})
export class LanPartyProposalList {
  readonly entries = input.required<RankingEntryDto[]>();
  /** `true` für Moderatoren bei offener Abstimmung. */
  readonly canRemove = input(false);
  /** Id des Modus, dessen Vorschlag gerade entfernt wird. Sperrt alle Knöpfe „Entfernen“. */
  readonly removingId = input<string | null>(null);
  /** Moderator will den Vorschlag für diese `gameModeId` entfernen. */
  readonly remove = output<string>();

  protected readonly labelOf = proposalLabel;
  protected readonly isUnavailable = isUnavailable;
  protected readonly formatStars = formatStars;
  protected readonly voteTextOf = myVoteText;
  protected readonly voteLabelOf = myVoteLabel;
}
