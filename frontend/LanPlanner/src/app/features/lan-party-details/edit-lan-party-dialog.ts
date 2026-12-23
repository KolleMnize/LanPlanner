import { Component, computed, inject, InjectionToken, signal } from '@angular/core';
import { form, FormField, required, validate } from '@angular/forms/signals';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { formatDate } from '../../core/dates/format-date';
import { Problem } from '../../core/errors/problem-details';
import { MAX_LAN_PARTY_NAME_LENGTH } from '../lan-parties/create-lan-party-dialog';
import { lanPartyFieldErrorFor } from '../lan-parties/lan-parties.store';
import { isEditingOver, LanPartyDetailsStore } from './lan-party-details.store';
import { KeepFocus } from '../../core/focus/keep-focus';

/** Werte der Veranstaltung beim Öffnen des Dialogs. Start und Ende als `yyyy-MM-dd`. */
export interface EditLanPartyTarget {
  readonly name: string;
  readonly start: string;
  readonly end: string;
}

/** Startwerte für {@link EditLanPartyDialog}. Die Seite stellt sie über den Injector des Dialogs bereit. */
export const EDIT_LAN_PARTY_TARGET = new InjectionToken<EditLanPartyTarget>(
  'EDIT_LAN_PARTY_TARGET',
);

/** Id der Überschrift, für `ariaLabelledBy` beim Öffnen. */
export const EDIT_LAN_PARTY_TITLE_ID = 'edit-lan-party-dialog-title';

/**
 * Inhalt des Dialogs „Veranstaltung bearbeiten“ (Rest von S14, #181), nur für Moderatoren.
 * Das Formular arbeitet auf einer Kopie der Startwerte: Lädt die Seite dahinter neu, bleibt die Eingabe
 * stehen. Weil das Backend immer alle drei Werte schreibt, zeigt der Dialog dann einen Hinweis mit den
 * gespeicherten Werten (Entscheidung 2 in #181). Unveränderte Werte schließen ihn ohne Aufruf.
 */
@Component({
  selector: 'app-edit-lan-party-dialog',
  hostDirectives: [KeepFocus],
  imports: [FormField],
  template: `
    <form (submit)="send($event)" novalidate>
      <div class="modal-header">
        <h2 class="modal-title h5" [id]="titleId">Veranstaltung bearbeiten</h2>
        <button
          type="button"
          class="btn-close"
          aria-label="Schließen"
          [disabled]="sending()"
          (click)="cancel()"
        ></button>
      </div>
      <div class="modal-body">
        <!-- Steht immer im DOM, damit Screenreader den Hinweis vorlesen, sobald er erscheint. -->
        <div role="status">
          @if (changedMeanwhile(); as saved) {
            <div class="alert alert-info text-break" data-testid="changed-hint">
              Zwischenzeitlich geändert. Gespeichert ist jetzt: {{ saved.name }},
              {{ saved.period }}.
              @if (!inputUnchanged()) {
                Mit „Speichern“ überschreibst du das.
              }
            </div>
          }
        </div>
        <div class="mb-3">
          <label for="edit-lan-party-name" class="form-label">Name</label>
          <input
            id="edit-lan-party-name"
            type="text"
            class="form-control"
            autocomplete="off"
            ngbAutofocus
            [formField]="lanPartyForm.name"
            [class.is-invalid]="nameError()"
            [attr.aria-invalid]="nameError() ? 'true' : null"
            [attr.aria-describedby]="
              nameError() ? 'edit-lan-party-name-error' : 'edit-lan-party-name-hint'
            "
            (input)="nameError.set(null)"
          />
          @if (nameError(); as error) {
            <div id="edit-lan-party-name-error" class="invalid-feedback">{{ error }}</div>
          } @else {
            <div id="edit-lan-party-name-hint" class="form-text">
              Höchstens {{ maxLength }} Zeichen.
            </div>
          }
        </div>
        <div class="mb-3">
          <label for="edit-lan-party-start" class="form-label">Start</label>
          <input
            id="edit-lan-party-start"
            type="date"
            class="form-control"
            [formField]="lanPartyForm.start"
            (input)="endError.set(null)"
          />
        </div>
        <div>
          <label for="edit-lan-party-end" class="form-label">Ende</label>
          <input
            id="edit-lan-party-end"
            type="date"
            class="form-control"
            [formField]="lanPartyForm.end"
            [class.is-invalid]="endError()"
            [attr.aria-invalid]="endError() ? 'true' : null"
            [attr.aria-describedby]="endError() ? 'edit-lan-party-end-error' : null"
            (input)="endError.set(null)"
          />
          @if (endError(); as error) {
            <div id="edit-lan-party-end-error" class="invalid-feedback">{{ error }}</div>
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
          Speichern
        </button>
      </div>
    </form>
  `,
})
export class EditLanPartyDialog {
  private readonly store = inject(LanPartyDetailsStore);
  private readonly activeModal = inject(NgbActiveModal);
  private readonly target = inject(EDIT_LAN_PARTY_TARGET);

  protected readonly titleId = EDIT_LAN_PARTY_TITLE_ID;
  protected readonly maxLength = MAX_LAN_PARTY_NAME_LENGTH;
  protected readonly model = signal({
    name: this.target.name,
    start: this.target.start,
    end: this.target.end,
  });
  protected readonly lanPartyForm = form(this.model, (path) => {
    // Leerzeichen am Rand zählen nicht, wie in `RenameDialog`.
    validate(path.name, ({ value }) => {
      const length = value().trim().length;
      if (length === 0) {
        return { kind: 'required' };
      }
      return length > MAX_LAN_PARTY_NAME_LENGTH ? { kind: 'maxLength' } : null;
    });
    required(path.start);
    required(path.end);
  });
  private readonly _sending = signal(false);
  /**
   * Ob gerade gesendet wird. Öffentlich, damit die Seite Esc/Hintergrund dann sperren kann.
   * Bleibt nach Erfolg `true`, siehe {@link changedMeanwhile}.
   */
  readonly sending = this._sending.asReadonly();
  /** Fehlertexte vom Backend, am jeweiligen Feld angezeigt. */
  protected readonly nameError = signal<string | null>(null);
  protected readonly endError = signal<string | null>(null);
  protected readonly canSend = computed(() => this.lanPartyForm().valid() && !this.sending());

  /** Ob die Eingabe den Werten beim Öffnen entspricht. „Speichern“ schließt dann ohne Aufruf. */
  protected readonly inputUnchanged = computed(() => {
    const { name, start, end } = this.model();
    return this.isUnchanged(name.trim(), start, end);
  });

  /**
   * Die gespeicherten Werte, wenn sie von denen beim Öffnen abweichen, sonst `null`.
   * Beim Senden immer `null`: `LanPartyChanged` kann vor der HTTP-Antwort ankommen, dann wäre die
   * Abweichung die eigene Änderung. Das gilt auch noch, während der Dialog nach Erfolg ausblendet.
   */
  protected readonly changedMeanwhile = computed(() => {
    const state = this.store.state();
    if (this.sending() || state.kind !== 'ready') {
      return null;
    }
    const { name, start, end } = state.lanParty;
    return this.isUnchanged(name, start, end)
      ? null
      : { name, period: `${formatDate(start)} – ${formatDate(end)}` };
  });

  protected cancel(): void {
    this.activeModal.dismiss();
  }

  protected async send(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.canSend()) {
      return;
    }
    if (this.inputUnchanged()) {
      this.activeModal.close();
      return;
    }
    const { start, end } = this.model();
    const name = this.model().name.trim();

    this.nameError.set(null);
    this.endError.set(null);
    this._sending.set(true);
    let problem: Problem | null | undefined;
    try {
      problem = await this.store.changeDetails(name, start, end);
    } finally {
      // Auch bei einem unerwarteten Fehler (`undefined`) wieder freigeben, nur nach Erfolg nicht.
      if (problem !== null) {
        this._sending.set(false);
      }
    }

    if (problem === null) {
      this.activeModal.close();
    } else if (isEditingOver(problem)) {
      // Den Toast zeigt schon der Store.
      this.activeModal.dismiss();
    } else {
      const fieldError = lanPartyFieldErrorFor(problem);
      if (fieldError?.field === 'name') {
        this.nameError.set(fieldError.text);
      } else if (fieldError?.field === 'end') {
        this.endError.set(fieldError.text);
      }
    }
  }

  private isUnchanged(name: string, start: string, end: string): boolean {
    return name === this.target.name && start === this.target.start && end === this.target.end;
  }
}
