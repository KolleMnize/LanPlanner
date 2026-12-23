import { Component, computed, input, output } from '@angular/core';
import { LanPartyDto } from '../../api/models';
import { formatDate } from '../../core/dates/format-date';
import { KeepFocus } from '../../core/focus/keep-focus';
import { isModerator, VotingDirection } from './lan-party-details.store';

/**
 * Details einer Veranstaltung: Name, Zeitraum, Status und Teilnehmer. Zeigt nur an und lädt nicht.
 * Teilnehmer nach Name sortiert (Annahme 5 in #155), die eigene Zeile wird über `currentUserId` erkannt.
 * Moderatoren sehen beim Status einen Knopf zum Öffnen oder Schließen der Abstimmung (A20), nicht bei
 * beendeter Veranstaltung. Der Klick meldet nur `toggleVoting`, den Aufruf macht die Seite.
 * Unter denselben Bedingungen steht neben dem Namen „Bearbeiten“ (Entscheidung 3 in #181), beim Status
 * „Veranstaltung beenden“ und je Teilnehmer „Ernennen“ oder „Entlassen“ (#183). Ist einer dieser Knöpfe
 * durch eine Regel gesperrt, steht der Grund als Text daneben.
 */
@Component({
  selector: 'app-lan-party-details-view',
  imports: [KeepFocus],
  template: `
    <div appKeepFocus>
      <div class="d-flex flex-wrap align-items-center gap-2 mb-3">
        <h1 class="h3 mb-0 text-break" tabindex="-1" data-focus-fallback>{{ lanParty().name }}</h1>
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
          <div class="d-flex flex-wrap align-items-center gap-2">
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
                class="btn btn-sm btn-outline-primary"
                data-testid="toggle-voting"
                data-focus-key="toggle-voting"
                [disabled]="votingSending()"
                (click)="toggleVoting.emit(lanParty().votingIsOpen ? 'close' : 'open')"
              >
                {{ lanParty().votingIsOpen ? 'Abstimmung schließen' : 'Abstimmung öffnen' }}
              </button>
              <button
                type="button"
                class="btn btn-sm btn-outline-danger"
                data-testid="end"
                data-focus-key="end"
                [disabled]="lanParty().votingIsOpen"
                [attr.aria-describedby]="lanParty().votingIsOpen ? 'end-hint' : null"
                (click)="end.emit()"
              >
                Veranstaltung beenden
              </button>
            }
          </div>
          @if (canModerate() && lanParty().votingIsOpen) {
            <div id="end-hint" class="form-text">Schließ zuerst die Abstimmung.</div>
          }
        </dd>
      </dl>
    </div>

    <section appKeepFocus aria-labelledby="participants-heading">
      <h2 id="participants-heading" class="h5" tabindex="-1" data-focus-fallback>Teilnehmer</h2>
      <div class="table-responsive">
        <table class="table align-middle">
          <thead>
            <tr>
              <th scope="col">Name</th>
              <th scope="col">Rolle</th>
              @if (canModerate()) {
                <th scope="col"><span class="visually-hidden">Aktionen</span></th>
              }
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
                @if (canModerate()) {
                  <td class="text-end">
                    @if (participant.isModerator) {
                      <button
                        type="button"
                        class="btn btn-sm btn-outline-danger"
                        data-testid="dismiss"
                        [attr.data-focus-key]="'moderator-' + participant.userId"
                        [disabled]="moderatorBusyId() !== null || hasSingleModerator()"
                        [attr.aria-describedby]="
                          hasSingleModerator() ? 'last-moderator-hint' : null
                        "
                        (click)="dismiss.emit(participant.userId)"
                      >
                        Entlassen<span class="visually-hidden">: {{ participant.name }}</span>
                      </button>
                      @if (hasSingleModerator()) {
                        <div id="last-moderator-hint" class="form-text">
                          Du bist der letzte Moderator.
                        </div>
                      }
                    } @else {
                      <button
                        type="button"
                        class="btn btn-sm btn-outline-primary"
                        data-testid="appoint"
                        [attr.data-focus-key]="'moderator-' + participant.userId"
                        [disabled]="moderatorBusyId() !== null"
                        (click)="appoint.emit(participant.userId)"
                      >
                        Ernennen<span class="visually-hidden">: {{ participant.name }}</span>
                      </button>
                    }
                  </td>
                }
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
  /** Id des Teilnehmers, dessen Rolle gerade geändert wird. Sperrt alle Knöpfe „Ernennen“ und „Entlassen“. */
  readonly moderatorBusyId = input<string | null>(null);
  /** Moderator will die Abstimmung öffnen (`'open'`) oder schließen (`'close'`). */
  readonly toggleVoting = output<VotingDirection>();
  /** Moderator will Name und Zeitraum ändern. */
  readonly edit = output<void>();
  /** Moderator will den Teilnehmer mit dieser `userId` ernennen. */
  readonly appoint = output<string>();
  /** Moderator will den Moderator mit dieser `userId` entlassen, auch sich selbst. */
  readonly dismiss = output<string>();
  /** Moderator will die Veranstaltung beenden. */
  readonly end = output<void>();

  /** Eigener Eintrag ist Moderator und die Veranstaltung läuft noch. */
  protected readonly canModerate = computed(
    () => !this.lanParty().isEnded && isModerator(this.lanParty(), this.currentUserId()),
  );

  /**
   * Nur ein Moderator übrig, er lässt sich nicht entlassen (`LanParty.LastModerator`). Die Knöpfe sehen
   * nur Moderatoren, also ist es immer der Betrachter.
   */
  protected readonly hasSingleModerator = computed(
    () =>
      this.lanParty().participants.filter((participant) => participant.isModerator).length === 1,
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
