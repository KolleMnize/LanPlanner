import { Component, computed, inject, Injector } from '@angular/core';
import { NgbModal, NgbModalRef } from '@ng-bootstrap/ng-bootstrap';
import { KeepFocus } from '../../core/focus/keep-focus';
import { CatalogStore } from './catalog.store';
import { CatalogTable } from './catalog-table';
import { CreateGameDialog } from './create-game-dialog';

/** Seite „Katalog“: alle Spiele, lädt bei Live-Signalen von selbst neu. */
@Component({
  selector: 'app-catalog',
  imports: [CatalogTable],
  providers: [CatalogStore],
  hostDirectives: [KeepFocus],
  template: `
    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
      <h1 class="h3 mb-0" tabindex="-1" data-focus-fallback>Katalog</h1>
      <button type="button" class="btn btn-primary" (click)="openCreateGame()">
        Spiel anlegen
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
          <p>Der Katalog konnte nicht geladen werden.</p>
          <button
            type="button"
            class="btn btn-outline-light"
            data-focus-key="retry"
            (click)="retry()"
          >
            Erneut versuchen
          </button>
        </div>
      }
      @case ('ready') {
        @let games = readyGames();
        @if (games.length === 0) {
          <p data-testid="empty">Noch keine Spiele.</p>
        } @else {
          <app-catalog-table [games]="games" />
        }
      }
    }
  `,
})
export class Catalog {
  private readonly store = inject(CatalogStore);
  private readonly modal = inject(NgbModal);
  private readonly injector = inject(Injector);

  protected readonly state = this.store.state;

  constructor() {
    void this.store.load();
  }

  protected readonly readyGames = computed(() => {
    const state = this.state();
    return state.kind === 'ready' ? state.games : [];
  });

  protected retry(): void {
    void this.store.load();
  }

  /**
   * Öffnet „Spiel anlegen“. Der Injector der Seite reicht ihren `CatalogStore` an den Dialog weiter.
   * Während gesendet wird, lässt sich der Dialog nicht per Esc oder Hintergrund schließen.
   */
  protected openCreateGame(): void {
    const ref: NgbModalRef = this.modal.open(CreateGameDialog, {
      injector: this.injector,
      ariaLabelledBy: 'create-game-dialog-title',
      beforeDismiss: () => !(ref.componentInstance as CreateGameDialog).sending(),
    });
  }
}
