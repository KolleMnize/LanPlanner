import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LanPartyListItemDto } from '../../api/models';
import { formatDate } from '../../core/dates/format-date';

/** Zeitraum „24.12.2026 – 26.12.2026“, „–“ ohne Daten (Nicht-Teilnehmer, R1). */
export function formatPeriod(lanParty: LanPartyListItemDto): string {
  if (lanParty.start === null || lanParty.end === null) {
    return '–';
  }
  return `${formatDate(lanParty.start)} – ${formatDate(lanParty.end)}`;
}

/**
 * Tabelle der Veranstaltungen. Zeigt nur an und meldet Klicks auf „Beitreten“, lädt nicht.
 * Beendete Veranstaltungen sind ausgegraut und ohne „Beitreten“ (Entscheidung 4 in #150).
 */
@Component({
  selector: 'app-lan-party-table',
  imports: [RouterLink],
  template: `
    <div class="table-responsive">
      <table class="table table-hover align-middle">
        <caption class="visually-hidden">
          Alle Veranstaltungen
        </caption>
        <thead>
          <tr>
            <th scope="col">Name</th>
            <th scope="col">Zeitraum</th>
            <th scope="col">Status</th>
            <th scope="col">Aktion</th>
          </tr>
        </thead>
        <tbody>
          @for (lanParty of lanParties(); track lanParty.id) {
            <tr data-testid="lan-party-row" [attr.data-ended]="lanParty.isEnded ? 'true' : null">
              <td [class.text-body-secondary]="lanParty.isEnded">
                @if (lanParty.isParticipant) {
                  <a [routerLink]="['/veranstaltungen', lanParty.id]">{{ lanParty.name }}</a>
                } @else {
                  {{ lanParty.name }}
                }
              </td>
              <td
                class="text-nowrap"
                [class.text-body-secondary]="lanParty.isEnded"
                data-testid="period"
              >
                {{ formatPeriod(lanParty) }}
              </td>
              <td [class.text-body-secondary]="lanParty.isEnded" data-testid="status">
                @if (lanParty.isEnded) {
                  <span class="badge text-bg-secondary">beendet</span>
                } @else if (lanParty.votingIsOpen === true) {
                  Abstimmung offen
                } @else if (lanParty.votingIsOpen === false) {
                  Abstimmung geschlossen
                }
              </td>
              <td [class.text-body-secondary]="lanParty.isEnded">
                @if (lanParty.isParticipant) {
                  <span class="badge text-bg-success" data-testid="participant-badge"
                    >du nimmst teil</span
                  >
                } @else if (!lanParty.isEnded) {
                  <button
                    type="button"
                    class="btn btn-sm btn-outline-primary"
                    data-testid="join-button"
                    [attr.data-focus-key]="'join-' + lanParty.id"
                    [disabled]="joiningId() !== null"
                    (click)="join.emit(lanParty.id)"
                  >
                    Beitreten<span class="visually-hidden">: {{ lanParty.name }}</span>
                  </button>
                }
              </td>
            </tr>
          }
        </tbody>
      </table>
    </div>
  `,
})
export class LanPartyTable {
  readonly lanParties = input.required<readonly LanPartyListItemDto[]>();
  /** Id der Veranstaltung, der gerade beigetreten wird. Sperrt alle Knöpfe „Beitreten“. */
  readonly joiningId = input<string | null>(null);
  /** Gibt die `id` der Veranstaltung aus, der man beitreten will. */
  readonly join = output<string>();

  protected readonly formatPeriod = formatPeriod;
}
