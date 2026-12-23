import { Component, computed, effect, input, output, untracked, viewChild } from '@angular/core';
import { NgbRating } from '@ng-bootstrap/ng-bootstrap';
import { GameDto, GameModeDto } from '../../api/models';
import { KeepFocus } from '../../core/focus/keep-focus';
import { formatStars } from '../catalog/catalog-table';
import { StarDistribution } from './star-distribution';

/** Eigene Sterne in `game`, `null` ohne eigene Bewertung. */
export function myStarsOf(game: GameDto, myUserId: string): number | null {
  return game.ratings.find((rating) => rating.userId === myUserId)?.stars ?? null;
}

/** Vorlesetext der Sterne, z. B. „3 von 5 Sternen“ (statt „3 out of 5“ aus ng-bootstrap). */
export function starsValueText(current: number, max: number): string {
  return `${current} von ${max} Sternen`;
}

/**
 * Details eines Spiels: Modi, Bewertungen, Besitzer. Zeigt nur an und lädt nicht.
 * Zeigt keine Namen von Bewertern und Besitzern (#171). Eigene Einträge werden über `myUserId` erkannt.
 * Projizierter Inhalt erscheint direkt unter der Modus-Tabelle.
 */
@Component({
  selector: 'app-game-details-view',
  imports: [KeepFocus, NgbRating, StarDistribution],
  template: `
    <div class="d-flex flex-wrap align-items-center gap-2 mb-3">
      <h1 class="h3 mb-0 text-break" tabindex="-1" data-focus-fallback>
        {{ game().name }}
        @if (isOwnedByMe()) {
          <span class="badge text-bg-success ms-2 fs-6 align-middle" data-testid="owned-badge"
            >besitze ich</span
          >
        }
      </h1>
      <button
        type="button"
        class="btn btn-sm btn-outline-primary"
        data-testid="rename-game"
        (click)="renameGame.emit()"
      >
        Umbenennen<span class="visually-hidden">: Spiel {{ game().name }}</span>
      </button>
    </div>

    <section class="mb-4" appKeepFocus aria-labelledby="modes-heading">
      <h2 id="modes-heading" class="h5" tabindex="-1" data-focus-fallback>Modi</h2>
      <div class="table-responsive">
        <table class="table align-middle">
          <thead>
            <tr>
              <th scope="col">Name</th>
              <th scope="col" class="text-end">Spieleranzahl</th>
              <th scope="col"><span class="visually-hidden">Aktionen</span></th>
            </tr>
          </thead>
          <tbody>
            @for (mode of game().gameModes; track mode.id) {
              <tr data-testid="mode">
                <td>{{ mode.name }}</td>
                <td class="text-end">{{ mode.maxPlayers }}</td>
                <td>
                  <div class="d-flex flex-wrap justify-content-end gap-2">
                    <!-- Der Standardmodus lässt sich nicht umbenennen (Game.DefaultModeCannotBeRenamed). -->
                    @if (!mode.isDefault) {
                      <button
                        type="button"
                        class="btn btn-sm btn-outline-primary"
                        data-testid="rename-mode"
                        (click)="renameMode.emit(mode)"
                      >
                        Umbenennen<span class="visually-hidden">: Modus {{ mode.name }}</span>
                      </button>
                    }
                    <button
                      type="button"
                      class="btn btn-sm btn-outline-primary"
                      data-testid="change-max-players"
                      (click)="changeMaxPlayers.emit(mode)"
                    >
                      Spieleranzahl ändern<span class="visually-hidden"
                        >: Modus {{ mode.name }}</span
                      >
                    </button>
                    <!-- Der Standardmodus lässt sich nicht entfernen (Game.DefaultModeCannotBeRemoved). -->
                    @if (isAdmin() && !mode.isDefault) {
                      <button
                        type="button"
                        class="btn btn-sm btn-outline-danger"
                        data-testid="remove-mode"
                        [attr.data-focus-key]="'remove-' + mode.id"
                        (click)="removeMode.emit(mode)"
                      >
                        Entfernen<span class="visually-hidden">: Modus {{ mode.name }}</span>
                      </button>
                    }
                  </div>
                </td>
              </tr>
            }
          </tbody>
        </table>
      </div>
      <!-- Platz für Aktionen unter der Tabelle, z. B. „Modus hinzufügen“ der Seite. -->
      <ng-content />
    </section>

    <section class="mb-4" appKeepFocus aria-labelledby="ratings-heading">
      <h2 id="ratings-heading" class="h5" tabindex="-1" data-focus-fallback>Bewertungen</h2>
      <dl class="row mb-0">
        <dt class="col-sm-4">Sterne (Schnitt)</dt>
        <dd class="col-sm-8" data-testid="stars">{{ formatStars(averageStars()) }}</dd>
        <dt class="col-sm-4">Anzahl</dt>
        <dd class="col-sm-8" data-testid="rating-count">{{ game().ratings.length }}</dd>
        <dt class="col-sm-4">Verteilung</dt>
        <dd class="col-sm-8"><app-star-distribution [ratings]="game().ratings" /></dd>
        <dt class="col-sm-4">Deine Bewertung</dt>
        <dd class="col-sm-8 d-flex flex-wrap align-items-center gap-2">
          <ngb-rating
            class="fs-4 text-warning"
            data-testid="my-rating"
            aria-label="Deine Bewertung"
            [rate]="myStars() ?? 0"
            [max]="5"
            [disabled]="ratingBusy()"
            [ariaValueText]="starsValueText"
            (rateChange)="onRateChange($event)"
          />
          @if (myStars(); as stars) {
            <span class="text-body-secondary" data-testid="my-rating-text"
              >{{ stars }} {{ stars === 1 ? 'Stern' : 'Sterne' }}</span
            >
            <button
              type="button"
              class="btn btn-sm btn-outline-secondary"
              data-testid="remove-rating"
              data-focus-key="remove-rating"
              [disabled]="ratingBusy()"
              (click)="removeRating.emit()"
            >
              Bewertung entfernen
            </button>
          }
        </dd>
      </dl>
    </section>

    <section class="mb-4" appKeepFocus aria-labelledby="owners-heading">
      <h2 id="owners-heading" class="h5" tabindex="-1" data-focus-fallback>Besitzer</h2>
      <dl class="row mb-0">
        <dt class="col-sm-4">Anzahl</dt>
        <dd class="col-sm-8 d-flex flex-wrap align-items-center gap-2">
          <span data-testid="owner-count">{{ game().owners.length }}</span>
          @if (isOwnedByMe()) {
            <button
              type="button"
              class="btn btn-sm btn-outline-secondary"
              data-testid="withdraw-ownership"
              data-focus-key="ownership"
              [disabled]="ownershipBusy()"
              (click)="withdrawOwnership.emit()"
            >
              Besitze ich nicht mehr
            </button>
          } @else {
            <button
              type="button"
              class="btn btn-sm btn-outline-primary"
              data-testid="report-ownership"
              data-focus-key="ownership"
              [disabled]="ownershipBusy()"
              (click)="reportOwnership.emit()"
            >
              Besitze ich
            </button>
          }
        </dd>
      </dl>
    </section>

    @if (isAdmin()) {
      <section aria-labelledby="admin-heading">
        <h2 id="admin-heading" class="h5">Verwaltung</h2>
        <button
          type="button"
          class="btn btn-outline-danger"
          data-testid="delete-game"
          (click)="deleteGame.emit()"
        >
          Spiel löschen
        </button>
      </section>
    }
  `,
})
export class GameDetailsView {
  readonly game = input.required<GameDto>();
  readonly myUserId = input.required<string>();
  /** `true`, solange ein Aufruf zur eigenen Bewertung läuft: Sterne und „Bewertung entfernen“ sind gesperrt. */
  readonly ratingBusy = input(false);
  /** Gamer hat auf einen Stern geklickt (1–5), der von der eigenen Bewertung abweicht. */
  readonly rate = output<number>();
  /** Gamer will seine Bewertung entfernen. */
  readonly removeRating = output<void>();
  /** `true`, solange ein Aufruf zum eigenen Besitz läuft: Der Knopf bei „Besitzer“ ist gesperrt. */
  readonly ownershipBusy = input(false);
  /** Gamer gibt an, dass er das Spiel besitzt. */
  readonly reportOwnership = output<void>();
  /** Gamer gibt an, dass er das Spiel nicht mehr besitzt. */
  readonly withdrawOwnership = output<void>();

  /** Gamer will das Spiel umbenennen. */
  readonly renameGame = output<void>();
  /** Gamer will diesen Modus umbenennen. Kommt nie für den Standardmodus. */
  readonly renameMode = output<GameModeDto>();
  /** Gamer will die Spieleranzahl dieses Modus ändern. */
  readonly changeMaxPlayers = output<GameModeDto>();

  /** Zeigt „Spiel löschen“ und „Entfernen“ bei den Modi (A20). Das Backend prüft weiter selbst. */
  readonly isAdmin = input(false);
  /** Admin will das Spiel löschen. */
  readonly deleteGame = output<void>();
  /** Admin will diesen Modus entfernen. Kommt nie für den Standardmodus. */
  readonly removeMode = output<GameModeDto>();

  protected readonly formatStars = formatStars;
  protected readonly starsValueText = starsValueText;

  private readonly rating = viewChild(NgbRating);

  constructor() {
    // `NgbRating` merkt sich den angeklickten Wert selbst. Scheitert der Aufruf, kommt dasselbe Spiel
    // neu geladen zurück und `[rate]` ändert sich nicht. Darum bei jedem neuen `game` die Anzeige
    // ausdrücklich auf die eigene Bewertung setzen.
    effect(() => {
      const stars = this.myStars() ?? 0;
      this.game();
      const rating = this.rating();
      untracked(() => rating?.writeValue(stars));
    });
  }

  protected readonly averageStars = computed(() => {
    const ratings = this.game().ratings;
    if (ratings.length === 0) {
      return null;
    }
    return ratings.reduce((sum, rating) => sum + rating.stars, 0) / ratings.length;
  });

  protected readonly myStars = computed(() => myStarsOf(this.game(), this.myUserId()));

  /**
   * `NgbRating` meldet per Tastatur (`Home`, `←` bei einem Stern) auch 0. 0 Sterne gibt es nicht:
   * Die Anzeige springt zurück, es geht nichts an die Seite. Derselbe Wert wie bisher geht ebenfalls nicht raus.
   */
  protected onRateChange(stars: number): void {
    const myStars = this.myStars();
    if (stars < 1) {
      this.rating()?.writeValue(myStars ?? 0);
      return;
    }
    if (stars !== myStars) {
      this.rate.emit(stars);
    }
  }

  protected readonly isOwnedByMe = computed(() =>
    this.game().owners.some((owner) => owner.userId === this.myUserId()),
  );
}
