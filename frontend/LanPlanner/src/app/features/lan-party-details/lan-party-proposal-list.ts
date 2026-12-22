import { Component, input, output } from '@angular/core';
import { RankingEntryDto } from '../../api/models';

/** Text für einen Vorschlag, dessen Spiel oder Modus es nicht mehr gibt (F15). */
export const UNAVAILABLE_TEXT = 'nicht mehr vorhanden';

/** „Spielname (Modus)“, oder {@link UNAVAILABLE_TEXT}, wenn ein Name fehlt. */
export function proposalLabel(entry: RankingEntryDto): string {
  return entry.gameName === null || entry.gameModeName === null
    ? UNAVAILABLE_TEXT
    : `${entry.gameName} (${entry.gameModeName})`;
}

/**
 * Vorschläge einer Veranstaltung als Liste (S16). Zeigt nur an und lädt nicht.
 * Moderatoren sehen je Eintrag „Entfernen“ (A20), ohne Bestätigung (Entscheidung 3 in #160).
 * Der Klick meldet nur `remove`, den Aufruf macht die Seite.
 */
@Component({
  selector: 'app-lan-party-proposal-list',
  template: `
    @if (entries().length === 0) {
      <p class="text-body-secondary" data-testid="no-proposals">Noch keine Vorschläge.</p>
    } @else {
      <ul class="list-group">
        @for (entry of entries(); track entry.gameModeId) {
          @let label = labelOf(entry);
          <li
            class="list-group-item d-flex justify-content-between align-items-center"
            data-testid="proposal"
          >
            <span data-testid="proposal-label">{{ label }}</span>
            @if (canRemove()) {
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
            }
          </li>
        }
      </ul>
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
}
