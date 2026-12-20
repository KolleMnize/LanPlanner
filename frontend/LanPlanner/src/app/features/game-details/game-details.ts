import { Component, computed, effect, inject, untracked } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { map } from 'rxjs';
import { CurrentUserService } from '../../core/current-user/current-user.service';
import { GameDetailsView } from './game-details-view';
import { GameDetailsStore } from './game-details.store';

/** Seite „Spieldetails“ (`katalog/:id`): lädt bei Live-Signalen für dieses Spiel von selbst neu. */
@Component({
  selector: 'app-game-details',
  imports: [GameDetailsView, RouterLink],
  providers: [GameDetailsStore],
  template: `
    <a routerLink="/katalog" class="d-inline-block mb-3">Zurück zum Katalog</a>
    @switch (state().kind) {
      @case ('loading') {
        <div class="d-flex justify-content-center py-5">
          <div class="spinner-border" role="status">
            <span class="visually-hidden">Lädt …</span>
          </div>
        </div>
      }
      @case ('notFound') {
        <p data-testid="not-found">Spiel nicht gefunden.</p>
      }
      @case ('failed') {
        <div class="alert alert-danger" role="alert">
          <p>Das Spiel konnte nicht geladen werden.</p>
          <button type="button" class="btn btn-outline-light" (click)="retry()">
            Erneut versuchen
          </button>
        </div>
      }
      @case ('ready') {
        @let game = readyGame();
        @let me = myUserId();
        @if (game && me) {
          <app-game-details-view [game]="game" [myUserId]="me" />
        }
      }
    }
  `,
})
export class GameDetails {
  private readonly store = inject(GameDetailsStore);
  private readonly currentUser = inject(CurrentUserService);
  private readonly gameId = toSignal(
    inject(ActivatedRoute).paramMap.pipe(map((params) => params.get('id') ?? '')),
    { requireSync: true },
  );

  protected readonly state = this.store.state;
  /** Eigene Id aus `/me`. Die Shell zeigt Features nur bei `ready`, `null` kommt hier nicht vor. */
  protected readonly myUserId = computed(() => this.currentUser.user()?.id ?? null);

  constructor() {
    // Lädt beim Öffnen und bei jedem Wechsel der Id (`katalog/a` → `katalog/b`).
    // `untracked`: `load` liest den Zustand, der Effekt soll nur auf die Id reagieren.
    effect(() => {
      const gameId = this.gameId();
      untracked(() => void this.store.load(gameId));
    });
  }

  protected readonly readyGame = computed(() => {
    const state = this.state();
    return state.kind === 'ready' ? state.game : null;
  });

  protected retry(): void {
    void this.store.load(this.gameId());
  }
}
