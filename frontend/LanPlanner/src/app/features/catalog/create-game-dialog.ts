import { Component, computed, inject, signal } from '@angular/core';
import { form, FormField, maxLength, min, required, validate } from '@angular/forms/signals';
import { Router } from '@angular/router';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { CatalogStore, fieldErrorFor } from './catalog.store';
import { KeepFocus } from '../../core/focus/keep-focus';

/** Höchstlänge des Spielnamens, wie `GameName.MaxLength` im Backend. */
export const MAX_GAME_NAME_LENGTH = 100;

/**
 * Inhalt des Dialogs „Spiel anlegen“ (S10). Wird vom Katalog als schließbares `NgbModal` geöffnet,
 * mit dem Injector der Katalogseite, damit hier deren `CatalogStore` ankommt.
 * Nach Erfolg schließt er sich und öffnet die Detailseite des neuen Spiels.
 */
@Component({
  selector: 'app-create-game-dialog',
  hostDirectives: [KeepFocus],
  imports: [FormField],
  template: `
    <form (submit)="send($event)" novalidate>
      <div class="modal-header">
        <h2 class="modal-title h5" id="create-game-dialog-title">Spiel anlegen</h2>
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
          <label for="create-game-name" class="form-label">Name</label>
          <input
            id="create-game-name"
            type="text"
            class="form-control"
            autocomplete="off"
            [formField]="gameForm.name"
            [class.is-invalid]="nameError()"
            [attr.aria-invalid]="nameError() ? 'true' : null"
            [attr.aria-describedby]="
              nameError() ? 'create-game-name-error' : 'create-game-name-hint'
            "
            (input)="nameError.set(null)"
          />
          @if (nameError(); as error) {
            <div id="create-game-name-error" class="invalid-feedback">{{ error }}</div>
          } @else {
            <div id="create-game-name-hint" class="form-text">
              Höchstens {{ maxLength }} Zeichen.
            </div>
          }
        </div>
        <div>
          <label for="create-game-max-players" class="form-label">Spieleranzahl</label>
          <input
            id="create-game-max-players"
            type="number"
            class="form-control"
            step="1"
            [formField]="gameForm.maxPlayers"
            [class.is-invalid]="maxPlayersError()"
            [attr.aria-invalid]="maxPlayersError() ? 'true' : null"
            [attr.aria-describedby]="
              maxPlayersError() ? 'create-game-max-players-error' : 'create-game-max-players-hint'
            "
            (input)="maxPlayersError.set(null)"
          />
          @if (maxPlayersError(); as error) {
            <div id="create-game-max-players-error" class="invalid-feedback">{{ error }}</div>
          } @else {
            <div id="create-game-max-players-hint" class="form-text">
              Für den Modus „Standard“, mindestens 1.
            </div>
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
export class CreateGameDialog {
  private readonly store = inject(CatalogStore);
  private readonly activeModal = inject(NgbActiveModal);
  private readonly router = inject(Router);

  protected readonly maxLength = MAX_GAME_NAME_LENGTH;
  protected readonly model = signal<{ name: string; maxPlayers: number | null }>({
    name: '',
    maxPlayers: 1,
  });
  protected readonly gameForm = form(this.model, (path) => {
    required(path.name);
    maxLength(path.name, MAX_GAME_NAME_LENGTH);
    required(path.maxPlayers);
    min(path.maxPlayers, 1);
    validate(path.maxPlayers, ({ value }) => {
      const maxPlayers = value();
      return maxPlayers === null || Number.isInteger(maxPlayers) ? null : { kind: 'integer' };
    });
  });
  private readonly _sending = signal(false);
  /** Ob gerade gesendet wird. Öffentlich, damit der Katalog Esc/Hintergrund dann sperren kann. */
  readonly sending = this._sending.asReadonly();
  /** Fehlertexte vom Backend (z. B. Name vergeben), am jeweiligen Feld angezeigt. */
  protected readonly nameError = signal<string | null>(null);
  protected readonly maxPlayersError = signal<string | null>(null);
  protected readonly canSend = computed(() => this.gameForm().valid() && !this.sending());

  protected cancel(): void {
    this.activeModal.dismiss();
  }

  protected async send(event: Event): Promise<void> {
    event.preventDefault();
    const { name, maxPlayers } = this.model();
    if (!this.canSend() || maxPlayers === null) {
      return;
    }

    this.nameError.set(null);
    this.maxPlayersError.set(null);
    this._sending.set(true);
    const result = await this.store.createGame(name, maxPlayers);
    this._sending.set(false);

    if ('gameId' in result) {
      this.activeModal.close();
      void this.router.navigate(['/katalog', result.gameId]);
      return;
    }
    const fieldError = fieldErrorFor(result);
    if (fieldError?.field === 'name') {
      this.nameError.set(fieldError.text);
    } else if (fieldError?.field === 'maxPlayers') {
      this.maxPlayersError.set(fieldError.text);
    }
  }
}
