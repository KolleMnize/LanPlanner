import { Component, computed, inject, InjectionToken, signal } from '@angular/core';
import { form, FormField, min, required, validate } from '@angular/forms/signals';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { Problem } from '../../core/errors/problem-details';
import { fieldErrorFor } from '../catalog/catalog.store';
import { GameDetailsStore } from './game-details.store';
import { KeepFocus } from '../../core/focus/keep-focus';

/** Modus, dessen Spieleranzahl geändert wird, mit den Werten beim Öffnen des Dialogs. */
export interface MaxPlayersTarget {
  readonly gameModeId: string;
  readonly modeName: string;
  readonly maxPlayers: number;
}

/** Startwerte für {@link ChangeMaxPlayersDialog}. Die Seite stellt sie über den Injector des Dialogs bereit. */
export const MAX_PLAYERS_TARGET = new InjectionToken<MaxPlayersTarget>('MAX_PLAYERS_TARGET');

/** Id der Überschrift, für `ariaLabelledBy` beim Öffnen. */
export const CHANGE_MAX_PLAYERS_TITLE_ID = 'change-max-players-dialog-title';

/** Text am Feld, wenn das Backend keinen Text mitschickt. */
export const FALLBACK_MAX_PLAYERS_ERROR_TEXT = 'Diese Spieleranzahl geht nicht.';

/**
 * Inhalt des Dialogs „Spieleranzahl ändern“ (Rest von S10, #174). Wird von der Detailseite als `NgbModal`
 * geöffnet. Der Startwert ist eine Kopie: Lädt die Seite dahinter neu, bleibt die Eingabe stehen.
 * Ein unveränderter Wert schließt den Dialog ohne Aufruf.
 */
@Component({
  selector: 'app-change-max-players-dialog',
  hostDirectives: [KeepFocus],
  imports: [FormField],
  template: `
    <form (submit)="send($event)" novalidate>
      <div class="modal-header">
        <h2 class="modal-title h5" [id]="titleId">Spieleranzahl ändern</h2>
        <button
          type="button"
          class="btn-close"
          aria-label="Schließen"
          [disabled]="sending()"
          (click)="cancel()"
        ></button>
      </div>
      <div class="modal-body">
        <label for="change-max-players" class="form-label">Spieleranzahl</label>
        <input
          id="change-max-players"
          type="number"
          class="form-control"
          step="1"
          ngbAutofocus
          [formField]="maxPlayersForm.maxPlayers"
          [class.is-invalid]="maxPlayersError()"
          [attr.aria-invalid]="maxPlayersError() ? 'true' : null"
          [attr.aria-describedby]="
            maxPlayersError() ? 'change-max-players-error' : 'change-max-players-hint'
          "
          (input)="maxPlayersError.set(null)"
        />
        @if (maxPlayersError(); as error) {
          <div id="change-max-players-error" class="invalid-feedback">{{ error }}</div>
        } @else {
          <div id="change-max-players-hint" class="form-text">
            Für den Modus „{{ modeName }}“, mindestens 1.
          </div>
        }
      </div>
      <div class="modal-footer">
        <button
          type="button"
          class="btn btn-outline-light"
          [disabled]="sending()"
          (click)="cancel()"
        >
          Abbrechen
        </button>
        <button
          type="submit"
          data-focus-key="submit"
          class="btn btn-primary"
          [disabled]="!canSend()"
        >
          Speichern
        </button>
      </div>
    </form>
  `,
})
export class ChangeMaxPlayersDialog {
  private readonly store = inject(GameDetailsStore);
  private readonly activeModal = inject(NgbActiveModal);
  private readonly target = inject(MAX_PLAYERS_TARGET);

  protected readonly titleId = CHANGE_MAX_PLAYERS_TITLE_ID;
  protected readonly modeName = this.target.modeName;
  protected readonly model = signal<{ maxPlayers: number | null }>({
    maxPlayers: this.target.maxPlayers,
  });
  protected readonly maxPlayersForm = form(this.model, (path) => {
    required(path.maxPlayers);
    min(path.maxPlayers, 1);
    validate(path.maxPlayers, ({ value }) => {
      const maxPlayers = value();
      return maxPlayers === null || Number.isInteger(maxPlayers) ? null : { kind: 'integer' };
    });
  });
  private readonly _sending = signal(false);
  /** Ob gerade gesendet wird. Öffentlich, damit die Seite Esc/Hintergrund dann sperren kann. */
  readonly sending = this._sending.asReadonly();
  /** Fehlertext vom Backend, am Feld angezeigt. */
  protected readonly maxPlayersError = signal<string | null>(null);
  protected readonly canSend = computed(() => this.maxPlayersForm().valid() && !this.sending());

  protected cancel(): void {
    this.activeModal.dismiss();
  }

  protected async send(event: Event): Promise<void> {
    event.preventDefault();
    const { maxPlayers } = this.model();
    if (!this.canSend() || maxPlayers === null) {
      return;
    }
    if (maxPlayers === this.target.maxPlayers) {
      this.activeModal.close();
      return;
    }

    this.maxPlayersError.set(null);
    this._sending.set(true);
    let problem: Problem | null;
    try {
      problem = await this.store.changeMaxPlayers(this.target.gameModeId, maxPlayers);
    } finally {
      // Auch bei einem unerwarteten Fehler wieder freigeben, sonst bleibt der Dialog gesperrt.
      this._sending.set(false);
    }

    if (problem === null) {
      this.activeModal.close();
    } else if (problem.status === 404) {
      // Spiel oder Modus gibt es nicht mehr. Der Toast kam schon vom Store.
      this.activeModal.dismiss();
    } else if (fieldErrorFor(problem) !== null) {
      // Es gibt nur ein Feld, darum zählt hier jeder fachliche Fehler dazu.
      this.maxPlayersError.set(problem.message ?? FALLBACK_MAX_PLAYERS_ERROR_TEXT);
    }
  }
}
