import { Component, computed, inject, signal } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { LanPartyDetailsStore } from './lan-party-details.store';

/**
 * Inhalt des Dialogs „Veranstaltung verlassen“ (Entscheidung 1 in #155). Wird von der Detailseite als
 * `NgbModal` geöffnet, mit dem Injector der Seite, damit hier deren `LanPartyDetailsStore` ankommt.
 * Erfolg: `close()`, die Seite navigiert dann weg. Fehler: `dismiss()`, der Toast kam schon vom Store.
 * „Verlassen“ geht erst, wenn die Veranstaltung geladen ist; vorher kennt der Store ihre Id nicht.
 */
@Component({
  selector: 'app-leave-lan-party-dialog',
  template: `
    <div class="modal-header">
      <h2 class="modal-title h5" id="leave-lan-party-dialog-title">Veranstaltung verlassen</h2>
      <button
        type="button"
        class="btn-close"
        aria-label="Schließen"
        [disabled]="sending()"
        (click)="cancel()"
      ></button>
    </div>
    <div class="modal-body">
      <p class="mb-0" data-testid="question">
        @if (lanPartyName(); as name) {
          Willst du „{{ name }}“ wirklich verlassen?
        } @else {
          Willst du die Veranstaltung wirklich verlassen?
        }
      </p>
    </div>
    <div class="modal-footer">
      <button type="button" class="btn btn-outline-light" [disabled]="sending()" (click)="cancel()">
        Abbrechen
      </button>
      <button type="button" class="btn btn-danger" [disabled]="!canLeave()" (click)="leave()">
        Verlassen
      </button>
    </div>
  `,
})
export class LeaveLanPartyDialog {
  private readonly store = inject(LanPartyDetailsStore);
  private readonly activeModal = inject(NgbActiveModal);

  private readonly _sending = signal(false);
  /** Ob gerade gesendet wird. Öffentlich, damit die Seite Esc/Hintergrund dann sperren kann. */
  readonly sending = this._sending.asReadonly();

  /** Name der geladenen Veranstaltung, `null` ohne `ready`. */
  protected readonly lanPartyName = computed(() => {
    const state = this.store.state();
    return state.kind === 'ready' ? state.lanParty.name : null;
  });

  protected readonly canLeave = computed(() => this.lanPartyName() !== null && !this.sending());

  protected cancel(): void {
    this.activeModal.dismiss();
  }

  protected async leave(): Promise<void> {
    if (!this.canLeave()) {
      return;
    }
    this._sending.set(true);
    let left: boolean;
    try {
      left = await this.store.leave();
    } finally {
      // Auch bei einem unerwarteten Fehler wieder freigeben, sonst bleibt der Dialog gesperrt.
      this._sending.set(false);
    }

    if (left) {
      this.activeModal.close();
    } else {
      this.activeModal.dismiss();
    }
  }
}
