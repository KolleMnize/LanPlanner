import { Component, computed, inject, signal } from '@angular/core';
import { form, FormField, maxLength, required } from '@angular/forms/signals';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { CurrentUserService } from './current-user.service';
import { KeepFocus } from '../focus/keep-focus';

/** Höchstlänge des Namens, nur im Frontend geprüft (A9). */
export const MAX_NAME_LENGTH = 30;

/**
 * Inhalt des Namensdialogs beim ersten Login (F4, A18). Wird als `NgbModal` geöffnet,
 * das sich nicht schließen lässt; nur eine erfolgreiche Registrierung schließt es.
 */
@Component({
  selector: 'app-name-dialog',
  hostDirectives: [KeepFocus],
  imports: [FormField],
  template: `
    <form (submit)="send($event)" novalidate>
      <div class="modal-header">
        <h2 class="modal-title h5" id="name-dialog-title">Willkommen bei LanPlanner</h2>
      </div>
      <div class="modal-body">
        <label for="name-dialog-input" class="form-label">Wie sollen dich die anderen sehen?</label>
        <input
          id="name-dialog-input"
          type="text"
          class="form-control"
          autocomplete="nickname"
          [formField]="nameForm.name"
          [class.is-invalid]="serverError()"
          [attr.aria-invalid]="serverError() ? 'true' : null"
          [attr.aria-describedby]="serverError() ? 'name-dialog-error' : 'name-dialog-hint'"
          (input)="serverError.set(null)"
        />
        @if (serverError(); as error) {
          <div id="name-dialog-error" class="invalid-feedback">{{ error }}</div>
        } @else {
          <div id="name-dialog-hint" class="form-text">Höchstens {{ maxLength }} Zeichen.</div>
        }
      </div>
      <div class="modal-footer">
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
export class NameDialog {
  private readonly currentUser = inject(CurrentUserService);
  private readonly activeModal = inject(NgbActiveModal);

  protected readonly maxLength = MAX_NAME_LENGTH;
  protected readonly model = signal({ name: '' });
  protected readonly nameForm = form(this.model, (path) => {
    required(path.name);
    maxLength(path.name, MAX_NAME_LENGTH);
  });
  protected readonly sending = signal(false);
  /** Fehlertext vom Backend (z. B. Name vergeben), am Feld angezeigt. */
  protected readonly serverError = signal<string | null>(null);
  protected readonly canSend = computed(() => this.nameForm().valid() && !this.sending());

  protected async send(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.canSend()) {
      return;
    }

    this.sending.set(true);
    const problem = await this.currentUser.register(this.model().name);
    this.sending.set(false);

    if (problem === null) {
      this.activeModal.close();
    } else if (problem.status === 400 || problem.status === 409) {
      this.serverError.set(problem.message ?? 'Dieser Name geht nicht.');
    }
  }
}
