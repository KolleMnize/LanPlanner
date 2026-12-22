import { Component, computed, input } from '@angular/core';
import { GameDto } from '../../api/models';
import { formatStars } from '../catalog/catalog-table';

/**
 * Details eines Spiels: Modi, Bewertungen, Besitzer. Zeigt nur an und lädt nicht.
 * Ohne Namen (S6 kommt nach dem MVP): eigene Einträge werden über `myUserId` erkannt.
 * Projizierter Inhalt erscheint direkt unter der Modus-Tabelle.
 */
@Component({
  selector: 'app-game-details-view',
  template: `
    <h1 class="h3 mb-3">
      {{ game().name }}
      @if (isOwnedByMe()) {
        <span class="badge text-bg-success ms-2 fs-6 align-middle" data-testid="owned-badge"
          >besitze ich</span
        >
      }
    </h1>

    <section class="mb-4" aria-labelledby="modes-heading">
      <h2 id="modes-heading" class="h5">Modi</h2>
      <div class="table-responsive">
        <table class="table align-middle">
          <thead>
            <tr>
              <th scope="col">Name</th>
              <th scope="col" class="text-end">Spieleranzahl</th>
            </tr>
          </thead>
          <tbody>
            @for (mode of game().gameModes; track mode.id) {
              <tr data-testid="mode">
                <td>{{ mode.name }}</td>
                <td class="text-end">{{ mode.maxPlayers }}</td>
              </tr>
            }
          </tbody>
        </table>
      </div>
      <!-- Platz für Aktionen unter der Tabelle, z. B. „Modus hinzufügen“ der Seite. -->
      <ng-content />
    </section>

    <section class="mb-4" aria-labelledby="ratings-heading">
      <h2 id="ratings-heading" class="h5">Bewertungen</h2>
      <dl class="row mb-0">
        <dt class="col-sm-4">Sterne (Schnitt)</dt>
        <dd class="col-sm-8" data-testid="stars">{{ formatStars(averageStars()) }}</dd>
        <dt class="col-sm-4">Anzahl</dt>
        <dd class="col-sm-8" data-testid="rating-count">{{ game().ratings.length }}</dd>
        <dt class="col-sm-4">Deine Bewertung</dt>
        <dd class="col-sm-8" data-testid="my-rating">
          @if (myStars(); as stars) {
            {{ stars }} {{ stars === 1 ? 'Stern' : 'Sterne' }}
          } @else {
            Du hast noch nicht bewertet.
          }
        </dd>
      </dl>
    </section>

    <section aria-labelledby="owners-heading">
      <h2 id="owners-heading" class="h5">Besitzer</h2>
      <dl class="row mb-0">
        <dt class="col-sm-4">Anzahl</dt>
        <dd class="col-sm-8" data-testid="owner-count">{{ game().owners.length }}</dd>
      </dl>
    </section>
  `,
})
export class GameDetailsView {
  readonly game = input.required<GameDto>();
  readonly myUserId = input.required<string>();

  protected readonly formatStars = formatStars;

  protected readonly averageStars = computed(() => {
    const ratings = this.game().ratings;
    if (ratings.length === 0) {
      return null;
    }
    return ratings.reduce((sum, rating) => sum + rating.stars, 0) / ratings.length;
  });

  protected readonly myStars = computed(
    () => this.game().ratings.find((rating) => rating.userId === this.myUserId())?.stars ?? null,
  );

  protected readonly isOwnedByMe = computed(() =>
    this.game().owners.some((owner) => owner.userId === this.myUserId()),
  );
}
