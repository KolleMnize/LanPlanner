import { Component, computed, inject, InjectionToken, signal } from '@angular/core';
import { form, FormField, validate } from '@angular/forms/signals';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { Problem } from '../../core/errors/problem-details';
import { fieldErrorFor } from '../catalog/catalog.store';
import { MAX_GAME_NAME_LENGTH } from '../catalog/create-game-dialog';
import { MAX_GAME_MODE_NAME_LENGTH } from './add-game-mode-form';
import { GameDetailsStore } from './game-details.store';
import { KeepFocus } from '../../core/focus/keep-focus';

/** Was umbenannt wird, mit dem Namen beim Öffnen des Dialogs. */
export type RenameTarget =
  | { readonly kind: 'game'; readonly name: string }
  | { readonly kind: 'mode'; readonly gameModeId: string; readonly name: string };

/** Startwerte für {@link RenameDialog}. Die Seite stellt sie über den Injector des Dialogs bereit. */
export const RENAME_TARGET = new InjectionToken<RenameTarget>('RENAME_TARGET');

/** Id der Überschrift, für `ariaLabelledBy` beim Öffnen. */
export const RENAME_TITLE_ID = 'rename-dialog-title';

/**
 * Inhalt des Dialogs „Spiel umbenennen“ oder „Modus umbenennen“ (Rest von S10, #174).
 * Wird von der Detailseite als `NgbModal` geöffnet. Der Startwert ist eine Kopie: Lädt die Seite
 * dahinter neu, bleibt die Eingabe stehen. Ein unveränderter Name schließt den Dialog ohne Aufruf.
 */
@Component({
  selector: 'app-rename-dialog',
  hostDirectives: [KeepFocus],
  imports: [FormField],
  template: `
    <form (submit)="send($event)" novalidate>
      <div class="modal-header">
        <h2 class="modal-title h5" [id]="titleId">{{ title }}</h2>
        <button
          type="button"
          class="btn-close"
          aria-label="Schließen"
          [disabled]="sending()"
          (click)="cancel()"
        ></button>
      </div>
      <div class="modal-body">
        <label for="rename-name" class="form-label">Name</label>
        <input
          id="rename-name"
          type="text"
          class="form-control"
          autocomplete="off"
          ngbAutofocus
          [formField]="renameForm.name"
          [class.is-invalid]="nameError()"
          [attr.aria-invalid]="nameError() ? 'true' : null"
          [attr.aria-describedby]="nameError() ? 'rename-name-error' : 'rename-name-hint'"
          (input)="nameError.set(null)"
        />
        @if (nameError(); as error) {
          <div id="rename-name-error" class="invalid-feedback">{{ error }}</div>
        } @else {
          <div id="rename-name-hint" class="form-text">Höchstens {{ maxLength }} Zeichen.</div>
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
export class RenameDialog {
  private readonly store = inject(GameDetailsStore);
  private readonly activeModal = inject(NgbActiveModal);
  private readonly target = inject(RENAME_TARGET);

  protected readonly titleId = RENAME_TITLE_ID;
  protected readonly title = this.target.kind === 'game' ? 'Spiel umbenennen' : 'Modus umbenennen';
  protected readonly maxLength =
    this.target.kind === 'game' ? MAX_GAME_NAME_LENGTH : MAX_GAME_MODE_NAME_LENGTH;
  protected readonly model = signal({ name: this.target.name });
  protected readonly renameForm = form(this.model, (path) => {
    // Leerzeichen am Rand zählen nicht, wie im Backend. `maxLength` aus Signal Forms würde sie mitzählen.
    validate(path.name, ({ value }) => {
      const length = value().trim().length;
      if (length === 0) {
        return { kind: 'required' };
      }
      return length > this.maxLength ? { kind: 'maxLength' } : null;
    });
  });
  private readonly _sending = signal(false);
  /** Ob gerade gesendet wird. Öffentlich, damit die Seite Esc/Hintergrund dann sperren kann. */
  readonly sending = this._sending.asReadonly();
  /** Fehlertext vom Backend (z. B. Name vergeben), am Feld angezeigt. */
  protected readonly nameError = signal<string | null>(null);
  protected readonly canSend = computed(() => this.renameForm().valid() && !this.sending());

  protected cancel(): void {
    this.activeModal.dismiss();
  }

  protected async send(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.canSend()) {
      return;
    }
    const name = this.model().name.trim();
    if (name === this.target.name) {
      this.activeModal.close();
      return;
    }

    this.nameError.set(null);
    this._sending.set(true);
    let problem: Problem | null;
    try {
      problem = await this.save(name);
    } finally {
      // Auch bei einem unerwarteten Fehler wieder freigeben, sonst bleibt der Dialog gesperrt.
      this._sending.set(false);
    }

    if (problem === null) {
      this.activeModal.close();
    } else if (problem.status === 404) {
      // Spiel oder Modus gibt es nicht mehr. Der Toast kam schon vom Store.
      this.activeModal.dismiss();
    } else {
      this.nameError.set(fieldErrorFor(problem)?.text ?? null);
    }
  }

  private save(name: string): Promise<Problem | null> {
    return this.target.kind === 'game'
      ? this.store.renameGame(name)
      : this.store.renameMode(this.target.gameModeId, name);
  }
}
