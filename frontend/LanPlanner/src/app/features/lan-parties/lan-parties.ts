import { Component, computed, inject, Injector } from '@angular/core';
import { NgbModal, NgbModalRef } from '@ng-bootstrap/ng-bootstrap';
import { CreateLanPartyDialog } from './create-lan-party-dialog';
import { LanPartiesStore } from './lan-parties.store';
import { LanPartyTable } from './lan-party-table';

/** Seite „Veranstaltungen“: alle Veranstaltungen, anlegen und beitreten. Kein Live-Update. */
@Component({
  selector: 'app-lan-parties',
  imports: [LanPartyTable],
  providers: [LanPartiesStore],
  template: `
    <div class="d-flex justify-content-between align-items-center mb-3">
      <h1 class="h3 mb-0">Veranstaltungen</h1>
      <button type="button" class="btn btn-primary" (click)="openCreateLanParty()">
        Veranstaltung anlegen
      </button>
    </div>
    @switch (state().kind) {
      @case ('loading') {
        <div class="d-flex justify-content-center py-5">
          <div class="spinner-border" role="status">
            <span class="visually-hidden">Lädt …</span>
          </div>
        </div>
      }
      @case ('failed') {
        <div class="alert alert-danger" role="alert">
          <p>Die Veranstaltungen konnten nicht geladen werden.</p>
          <button type="button" class="btn btn-outline-light" (click)="retry()">
            Erneut versuchen
          </button>
        </div>
      }
      @case ('ready') {
        @let lanParties = readyLanParties();
        @if (lanParties.length === 0) {
          <p data-testid="empty">Noch keine Veranstaltungen.</p>
        } @else {
          <app-lan-party-table [lanParties]="lanParties" (join)="join($event)" />
        }
      }
    }
  `,
})
export class LanParties {
  private readonly store = inject(LanPartiesStore);
  private readonly modal = inject(NgbModal);
  private readonly injector = inject(Injector);

  protected readonly state = this.store.state;

  constructor() {
    void this.store.load();
  }

  protected readonly readyLanParties = computed(() => {
    const state = this.state();
    return state.kind === 'ready' ? state.lanParties : [];
  });

  protected retry(): void {
    void this.store.load();
  }

  protected join(lanPartyId: string): void {
    void this.store.join(lanPartyId);
  }

  /**
   * Öffnet „Veranstaltung anlegen“. Der Injector der Seite reicht ihren `LanPartiesStore` an den Dialog weiter.
   * Während gesendet wird, lässt sich der Dialog nicht per Esc oder Hintergrund schließen.
   */
  protected openCreateLanParty(): void {
    const ref: NgbModalRef = this.modal.open(CreateLanPartyDialog, {
      injector: this.injector,
      ariaLabelledBy: 'create-lan-party-dialog-title',
      beforeDismiss: () => !(ref.componentInstance as CreateLanPartyDialog).sending(),
    });
  }
}
