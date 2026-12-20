import { Component, computed, inject } from '@angular/core';
import { CatalogStore } from './catalog.store';
import { CatalogTable } from './catalog-table';

/** Seite „Katalog“: alle Spiele, lädt bei Live-Signalen von selbst neu. */
@Component({
  selector: 'app-catalog',
  imports: [CatalogTable],
  providers: [CatalogStore],
  template: `
    <h1 class="h3 mb-3">Katalog</h1>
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
          <button type="button" class="btn btn-outline-light" (click)="retry()">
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
}
