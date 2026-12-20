import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { GameCatalogItemDto } from '../../api/models';

const STARS_FORMAT = new Intl.NumberFormat('de-DE', {
  minimumFractionDigits: 1,
  maximumFractionDigits: 1,
});

/** Sterne-Schnitt mit einer Nachkommastelle („4,3“), „–“ ohne Bewertung. */
export function formatStars(averageStars: number | null): string {
  return averageStars === null ? '–' : STARS_FORMAT.format(averageStars);
}

/** Tabelle der Spiele im Katalog. Zeigt nur an, sortiert und lädt nicht. */
@Component({
  selector: 'app-catalog-table',
  imports: [RouterLink],
  template: `
    <div class="table-responsive">
      <table class="table table-hover align-middle">
        <caption class="visually-hidden">
          Alle Spiele im Katalog
        </caption>
        <thead>
          <tr>
            <th scope="col">Name</th>
            <th scope="col" class="text-end">Sterne (Schnitt)</th>
            <th scope="col" class="text-end">Bewertungen</th>
            <th scope="col" class="text-end">Besitzer</th>
            <th scope="col" class="text-end">Modi</th>
          </tr>
        </thead>
        <tbody>
          @for (game of games(); track game.id) {
            <tr>
              <td>
                <a [routerLink]="['/katalog', game.id]">{{ game.name }}</a>&ngsp;
                @if (game.isOwnedByMe) {
                  <span class="badge text-bg-success ms-2" data-testid="owned-badge"
                    >besitze ich</span
                  >
                }
              </td>
              <td class="text-end" data-testid="stars">{{ formatStars(game.averageStars) }}</td>
              <td class="text-end">{{ game.ratingCount }}</td>
              <td class="text-end">{{ game.ownerCount }}</td>
              <td class="text-end">{{ game.gameModeCount }}</td>
            </tr>
          }
        </tbody>
      </table>
    </div>
  `,
})
export class CatalogTable {
  readonly games = input.required<readonly GameCatalogItemDto[]>();

  protected readonly formatStars = formatStars;
}
