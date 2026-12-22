import { Component, computed, effect, inject, signal, untracked, viewChild } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { map } from 'rxjs';
import { GameDto } from '../../api/models';
import { CurrentUserService } from '../../core/current-user/current-user.service';
import { FieldError, fieldErrorFor } from '../catalog/catalog.store';
import { AddGameModeForm, NewGameMode } from './add-game-mode-form';
import { GameDetailsView, myStarsOf } from './game-details-view';
import { GameDetailsStore } from './game-details.store';

/** Seite „Spieldetails“ (`katalog/:id`): lädt bei Live-Signalen für dieses Spiel von selbst neu. */
@Component({
  selector: 'app-game-details',
  imports: [AddGameModeForm, GameDetailsView, RouterLink],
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
          <app-game-details-view
            [game]="game"
            [myUserId]="me"
            [ratingBusy]="ratingBusy()"
            (rate)="rate(game, me, $event)"
            (removeRating)="removeRating()"
            [ownershipBusy]="ownershipBusy()"
            (reportOwnership)="reportOwnership()"
            (withdrawOwnership)="withdrawOwnership()"
          >
            <app-add-game-mode-form
              [fieldError]="modeFieldError()"
              [sending]="addingMode()"
              (add)="addMode($event)"
            />
          </app-game-details-view>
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

  private readonly addModeForm = viewChild(AddGameModeForm);

  protected readonly state = this.store.state;
  protected readonly ratingBusy = this.store.ratingBusy;
  protected readonly ownershipBusy = this.store.ownershipBusy;
  protected readonly addingMode = signal(false);
  /** Fachlicher Fehler vom Backend für das Formular „Modus hinzufügen“. */
  protected readonly modeFieldError = signal<FieldError | null>(null);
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

  /** Bewertet mit `stars` oder ändert die eigene Bewertung. Die Anzeige aktualisiert sich über `CatalogChanged` (A7). */
  protected rate(game: GameDto, myUserId: string, stars: number): void {
    void this.store.rate(myStarsOf(game, myUserId), stars);
  }

  /** Entfernt die eigene Bewertung, ohne Bestätigung (#167, Entscheidung 2). */
  protected removeRating(): void {
    void this.store.removeRating();
  }

  /** Meldet den eigenen Besitz. Die Anzeige aktualisiert sich über `CatalogChanged` (A7). */
  protected reportOwnership(): void {
    void this.store.reportOwnership();
  }

  /** Zieht den eigenen Besitz zurück, ohne Bestätigung (#171, Entscheidung 2). */
  protected withdrawOwnership(): void {
    void this.store.withdrawOwnership();
  }

  /** Fügt den Modus hinzu. Die Tabelle aktualisiert sich über `CatalogChanged` (F27). */
  protected async addMode(mode: NewGameMode): Promise<void> {
    this.modeFieldError.set(null);
    this.addingMode.set(true);
    const problem = await this.store.addMode(mode.name, mode.maxPlayers);
    this.addingMode.set(false);

    if (problem === null) {
      this.addModeForm()?.reset();
      return;
    }
    this.modeFieldError.set(fieldErrorFor(problem));
  }
}
