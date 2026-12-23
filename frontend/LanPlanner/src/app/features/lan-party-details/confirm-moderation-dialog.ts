import { Component, inject, InjectionToken, signal } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { LanPartyDetailsStore } from './lan-party-details.store';

/** Was bestätigt wird: Veranstaltung beenden (mit dem Namen beim Öffnen) oder sich selbst entlassen. */
export type ModerationTarget =
  | { readonly kind: 'end'; readonly name: string }
  | { readonly kind: 'dismissSelf'; readonly userId: string };

/** Ziel für {@link ConfirmModerationDialog}. Die Seite stellt es über den Injector des Dialogs bereit. */
export const MODERATION_TARGET = new InjectionToken<ModerationTarget>('MODERATION_TARGET');

/** Id der Überschrift, für `ariaLabelledBy` beim Öffnen. */
export const MODERATION_TITLE_ID = 'confirm-moderation-dialog-title';

/**
 * Bestätigung für „Veranstaltung beenden“ und die eigene Entlassung als Moderator (S15, #183). Wird von
 * der Detailseite als `NgbModal` geöffnet. Erfolg: `close()`. Fehler: `dismiss()`, der Toast kam schon
 * vom Store.
 */
@Component({
  selector: 'app-confirm-moderation-dialog',
  template: `
    <div class="modal-header">
      <h2 class="modal-title h5" [id]="titleId">
        {{ target.kind === 'end' ? 'Veranstaltung beenden' : 'Als Moderator entlassen' }}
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
        @if (target.kind === 'end') {
          Willst du „{{ target.name }}“ wirklich beenden? Das lässt sich nicht rückgängig machen.
        } @else {
          Willst du dich wirklich als Moderator entlassen? Nur ein anderer Moderator kann dich
          wieder ernennen.
        }
      </p>
    </div>
    <div class="modal-footer">
      <button type="button" class="btn btn-outline-light" [disabled]="sending()" (click)="cancel()">
        Abbrechen
      </button>
      <button type="button" class="btn btn-danger" [disabled]="sending()" (click)="confirm()">
        {{ target.kind === 'end' ? 'Beenden' : 'Entlassen' }}
      </button>
    </div>
  `,
})
export class ConfirmModerationDialog {
  private readonly store = inject(LanPartyDetailsStore);
  private readonly activeModal = inject(NgbActiveModal);

  protected readonly target = inject(MODERATION_TARGET);
  protected readonly titleId = MODERATION_TITLE_ID;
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
    let succeeded: boolean;
    try {
      succeeded = await this.run();
    } finally {
      // Auch bei einem unerwarteten Fehler wieder freigeben, sonst bleibt der Dialog gesperrt.
      this._sending.set(false);
    }

    if (succeeded) {
      this.activeModal.close();
    } else {
      this.activeModal.dismiss();
    }
  }

  private run(): Promise<boolean> {
    return this.target.kind === 'end'
      ? this.store.endLanParty()
      : this.store.dismissModerator(this.target.userId);
  }
}
