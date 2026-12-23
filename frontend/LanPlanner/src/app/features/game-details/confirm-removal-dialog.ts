import { Component, inject, InjectionToken, signal } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { GameDetailsStore } from './game-details.store';

/** Was gelöscht oder entfernt wird, mit dem Namen beim Öffnen des Dialogs. */
export type RemovalTarget =
  | { readonly kind: 'game'; readonly name: string }
  | { readonly kind: 'mode'; readonly gameModeId: string; readonly name: string };

/** Ziel für {@link ConfirmRemovalDialog}. Die Seite stellt es über den Injector des Dialogs bereit. */
export const REMOVAL_TARGET = new InjectionToken<RemovalTarget>('REMOVAL_TARGET');

/** Id der Überschrift, für `ariaLabelledBy` beim Öffnen. */
export const REMOVAL_TITLE_ID = 'confirm-removal-dialog-title';

/**
 * Bestätigung für „Spiel löschen“ und „Modus entfernen“ (S12, #179). Wird von der Detailseite als
 * `NgbModal` geöffnet. Erfolg: `close()`. Fehler: `dismiss()`, der Toast kam schon vom Store.
 */
@Component({
  selector: 'app-confirm-removal-dialog',
  template: `
    <div class="modal-header">
      <h2 class="modal-title h5" [id]="titleId">
        {{ target.kind === 'game' ? 'Spiel löschen' : 'Modus entfernen' }}
      </h2>
      <button
        type="button"
        class="btn-close"
        aria-label="Schließen"
        [disabled]="sending()"
        (click)="cancel()"
      ></button>
    </div>
    <div class="modal-body">
      <p class="mb-0 text-break" data-testid="question">
        @if (target.kind === 'game') {
          Willst du „{{ target.name }}“ wirklich löschen?
        } @else {
          Willst du den Modus „{{ target.name }}“ wirklich entfernen?
        }
      </p>
    </div>
    <div class="modal-footer">
      <button type="button" class="btn btn-outline-light" [disabled]="sending()" (click)="cancel()">
        Abbrechen
      </button>
      <button type="button" class="btn btn-danger" [disabled]="sending()" (click)="confirm()">
        {{ target.kind === 'game' ? 'Löschen' : 'Entfernen' }}
      </button>
    </div>
  `,
})
export class ConfirmRemovalDialog {
  private readonly store = inject(GameDetailsStore);
  private readonly activeModal = inject(NgbActiveModal);

  protected readonly target = inject(REMOVAL_TARGET);
  protected readonly titleId = REMOVAL_TITLE_ID;
  private readonly _sending = signal(false);
  /** Ob gerade gesendet wird. Öffentlich, damit die Seite Esc/Hintergrund dann sperren kann. */
  readonly sending = this._sending.asReadonly();

  protected cancel(): void {
    this.activeModal.dismiss();
  }

  protected async confirm(): Promise<void> {
    if (this.sending()) {
      return;
    }
    this._sending.set(true);
    let removed: boolean;
    try {
      removed = await this.remove();
    } finally {
      // Auch bei einem unerwarteten Fehler wieder freigeben, sonst bleibt der Dialog gesperrt.
      this._sending.set(false);
    }

    if (removed) {
      this.activeModal.close();
    } else {
      this.activeModal.dismiss();
    }
  }

  private remove(): Promise<boolean> {
    return this.target.kind === 'game'
      ? this.store.deleteGame()
      : this.store.removeMode(this.target.gameModeId);
  }
}
