import { Component, computed, input, output } from '@angular/core';
import { LanPartyDto } from '../../api/models';
import { formatDate } from '../../core/dates/format-date';
import { isModerator, VotingDirection } from './lan-party-details.store';

/**
 * Details einer Veranstaltung: Name, Zeitraum, Status und Teilnehmer. Zeigt nur an und lädt nicht.
 * Teilnehmer nach Name sortiert (Annahme 5 in #155), die eigene Zeile wird über `currentUserId` erkannt.
 * Moderatoren sehen beim Status einen Knopf zum Öffnen oder Schließen der Abstimmung (A20), nicht bei
 * beendeter Veranstaltung. Der Klick meldet nur `toggleVoting`, den Aufruf macht die Seite.
 * Unter denselben Bedingungen steht neben dem Namen „Bearbeiten“ (Entscheidung 3 in #181).
 */
@Component({
  selector: 'app-lan-party-details-view',
  template: `
    <div class="d-flex flex-wrap align-items-center gap-2 mb-3">
      <h1 class="h3 mb-0 text-break">{{ lanParty().name }}</h1>
      @if (canModerate()) {
        <button
          type="button"
          class="btn btn-sm btn-outline-primary"
          data-testid="edit"
          (click)="edit.emit()"
        >
          Bearbeiten<span class="visually-hidden">: Veranstaltung {{ lanParty().name }}</span>
        </button>
      }
    </div>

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
        @if (canModerate()) {
          <button
            type="button"
            class="btn btn-sm btn-outline-primary ms-3"
            data-testid="toggle-voting"
            [disabled]="votingSending()"
            (click)="toggleVoting.emit(lanParty().votingIsOpen ? 'close' : 'open')"
          >
            {{ lanParty().votingIsOpen ? 'Abstimmung schließen' : 'Abstimmung öffnen' }}
          </button>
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
  /** Sperrt den Knopf, solange das Öffnen oder Schließen läuft. */
  readonly votingSending = input(false);
  /** Moderator will die Abstimmung öffnen (`'open'`) oder schließen (`'close'`). */
  readonly toggleVoting = output<VotingDirection>();
  /** Moderator will Name und Zeitraum ändern. */
  readonly edit = output<void>();

  /** Eigener Eintrag ist Moderator und die Veranstaltung läuft noch. */
  protected readonly canModerate = computed(
    () => !this.lanParty().isEnded && isModerator(this.lanParty(), this.currentUserId()),
  );

  protected readonly period = computed(
    () => `${formatDate(this.lanParty().start)} – ${formatDate(this.lanParty().end)}`,
  );

  protected readonly sortedParticipants = computed(() =>
    [...this.lanParty().participants].sort((a, b) =>
      a.name.localeCompare(b.name, 'de', { sensitivity: 'base' }),
    ),
  );
}
