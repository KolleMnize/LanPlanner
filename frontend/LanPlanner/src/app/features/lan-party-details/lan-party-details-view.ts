import { Component, computed, input } from '@angular/core';
import { LanPartyDto } from '../../api/models';
import { formatDate } from '../../core/dates/format-date';

/**
 * Details einer Veranstaltung: Name, Zeitraum, Status und Teilnehmer. Zeigt nur an und lädt nicht.
 * Teilnehmer nach Name sortiert (Annahme 5 in #155), die eigene Zeile wird über `currentUserId` erkannt.
 */
@Component({
  selector: 'app-lan-party-details-view',
  template: `
    <h1 class="h3 mb-3">{{ lanParty().name }}</h1>

    <dl class="row mb-4">
      <dt class="col-sm-4">Zeitraum</dt>
      <dd class="col-sm-8" data-testid="period">{{ period() }}</dd>
      <dt class="col-sm-4">Status</dt>
      <dd class="col-sm-8" data-testid="status">
        @if (lanParty().isEnded) {
          <span class="badge text-bg-secondary">beendet</span>
        } @else if (lanParty().votingIsOpen) {
          Abstimmung offen
        } @else {
          Abstimmung geschlossen
        }
      </dd>
    </dl>

    <section aria-labelledby="participants-heading">
      <h2 id="participants-heading" class="h5">Teilnehmer</h2>
      <div class="table-responsive">
        <table class="table align-middle">
          <thead>
            <tr>
              <th scope="col">Name</th>
              <th scope="col">Rolle</th>
            </tr>
          </thead>
          <tbody>
            @for (participant of sortedParticipants(); track participant.userId) {
              <tr data-testid="participant">
                <td>
                  <span data-testid="participant-name">{{ participant.name }}</span>
                  @if (participant.userId === currentUserId()) {
                    <span class="badge text-bg-success ms-2" data-testid="me-badge">du</span>
                  }
                </td>
                <td>
                  @if (participant.isModerator) {
                    <span class="badge text-bg-primary" data-testid="moderator-badge"
                      >Moderator</span
                    >
                  }
                </td>
              </tr>
            }
          </tbody>
        </table>
      </div>
    </section>
  `,
})
export class LanPartyDetailsView {
  readonly lanParty = input.required<LanPartyDto>();
  readonly currentUserId = input.required<string>();

  protected readonly period = computed(
    () => `${formatDate(this.lanParty().start)} – ${formatDate(this.lanParty().end)}`,
  );

  protected readonly sortedParticipants = computed(() =>
    [...this.lanParty().participants].sort((a, b) =>
      a.name.localeCompare(b.name, 'de', { sensitivity: 'base' }),
    ),
  );
}
