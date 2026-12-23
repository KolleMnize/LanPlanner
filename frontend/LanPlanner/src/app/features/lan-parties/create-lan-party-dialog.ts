import { Component, computed, inject, signal } from '@angular/core';
import { form, FormField, maxLength, required } from '@angular/forms/signals';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { LanPartiesStore, lanPartyFieldErrorFor } from './lan-parties.store';
import { KeepFocus } from '../../core/focus/keep-focus';

/** Höchstlänge des Veranstaltungsnamens, wie `LanPartyName.MaxLength` im Backend. */
export const MAX_LAN_PARTY_NAME_LENGTH = 100;

/**
 * Inhalt des Dialogs „Veranstaltung anlegen“ (S13). Wird von der Seite „Veranstaltungen“ als
 * schließbares `NgbModal` geöffnet, mit dem Injector der Seite, damit hier deren `LanPartiesStore` ankommt.
 * Start und Ende sind anfangs leer. „Ende vor Start“ prüft nur das Backend (Entscheidung 3 in #150).
 * Nach Erfolg schließt er sich, ohne zu navigieren (Annahme 5).
 */
@Component({
  selector: 'app-create-lan-party-dialog',
  hostDirectives: [KeepFocus],
  imports: [FormField],
  template: `
    <form (submit)="send($event)" novalidate>
      <div class="modal-header">
        <h2 class="modal-title h5" id="create-lan-party-dialog-title">Veranstaltung anlegen</h2>
        <button
          type="button"
          class="btn-close"
          aria-label="Schließen"
          [disabled]="sending()"
          (click)="cancel()"
        ></button>
      </div>
      <div class="modal-body">
        <div class="mb-3">
          <label for="create-lan-party-name" class="form-label">Name</label>
          <input
            id="create-lan-party-name"
            type="text"
            class="form-control"
            autocomplete="off"
            [formField]="lanPartyForm.name"
            [class.is-invalid]="nameError()"
            [attr.aria-invalid]="nameError() ? 'true' : null"
            [attr.aria-describedby]="
              nameError() ? 'create-lan-party-name-error' : 'create-lan-party-name-hint'
            "
            (input)="nameError.set(null)"
          />
          @if (nameError(); as error) {
            <div id="create-lan-party-name-error" class="invalid-feedback">{{ error }}</div>
          } @else {
            <div id="create-lan-party-name-hint" class="form-text">
              Höchstens {{ maxLength }} Zeichen.
            </div>
          }
        </div>
        <div class="mb-3">
          <label for="create-lan-party-start" class="form-label">Start</label>
          <input
            id="create-lan-party-start"
            type="date"
            class="form-control"
            [formField]="lanPartyForm.start"
            (input)="endError.set(null)"
          />
        </div>
        <div>
          <label for="create-lan-party-end" class="form-label">Ende</label>
          <input
            id="create-lan-party-end"
            type="date"
            class="form-control"
            [formField]="lanPartyForm.end"
            [class.is-invalid]="endError()"
            [attr.aria-invalid]="endError() ? 'true' : null"
            [attr.aria-describedby]="endError() ? 'create-lan-party-end-error' : null"
            (input)="endError.set(null)"
          />
          @if (endError(); as error) {
            <div id="create-lan-party-end-error" class="invalid-feedback">{{ error }}</div>
          }
        </div>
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
          Anlegen
        </button>
      </div>
    </form>
  `,
})
export class CreateLanPartyDialog {
  private readonly store = inject(LanPartiesStore);
  private readonly activeModal = inject(NgbActiveModal);

  protected readonly maxLength = MAX_LAN_PARTY_NAME_LENGTH;
  /** Start und Ende als `yyyy-MM-dd`, wie `<input type="date">` sie liefert; leer, solange nichts gewählt ist. */
  protected readonly model = signal({ name: '', start: '', end: '' });
  protected readonly lanPartyForm = form(this.model, (path) => {
    required(path.name);
    maxLength(path.name, MAX_LAN_PARTY_NAME_LENGTH);
    required(path.start);
    required(path.end);
  });
  private readonly _sending = signal(false);
  /** Ob gerade gesendet wird. Öffentlich, damit die Seite Esc/Hintergrund dann sperren kann. */
  readonly sending = this._sending.asReadonly();
  /** Fehlertexte vom Backend, am jeweiligen Feld angezeigt (Annahme 7). */
  protected readonly nameError = signal<string | null>(null);
  protected readonly endError = signal<string | null>(null);
  protected readonly canSend = computed(() => this.lanPartyForm().valid() && !this.sending());

  protected cancel(): void {
    this.activeModal.dismiss();
  }

  protected async send(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.canSend()) {
      return;
    }
    const { name, start, end } = this.model();

    this.nameError.set(null);
    this.endError.set(null);
    this._sending.set(true);
    const result = await this.store.createLanParty(name, start, end);
    this._sending.set(false);

    if ('lanPartyId' in result) {
      this.activeModal.close();
      return;
    }
    const fieldError = lanPartyFieldErrorFor(result);
    if (fieldError?.field === 'name') {
      this.nameError.set(fieldError.text);
    } else if (fieldError?.field === 'end') {
      this.endError.set(fieldError.text);
    }
  }
}
