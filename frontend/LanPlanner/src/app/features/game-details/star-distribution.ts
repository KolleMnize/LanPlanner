import { Component, computed, input } from '@angular/core';
import { RatingDto } from '../../api/models';

/** Anzahl der Bewertungen mit genau `stars` Sternen. */
export interface StarCount {
  stars: number;
  count: number;
}

/** Immer fünf Einträge, 1 bis 5 Sterne aufsteigend, auch mit Anzahl 0. */
export function countByStars(ratings: readonly RatingDto[]): StarCount[] {
  return [1, 2, 3, 4, 5].map((stars) => ({
    stars,
    count: ratings.filter((rating) => rating.stars === stars).length,
  }));
}

/**
 * Säulendiagramm: wie viele Bewertungen es je Stern gibt. Die höchste Säule füllt die ganze Höhe,
 * die anderen richten sich danach. Screenreader lesen je Säule nur Sterne und Anzahl vor.
 */
@Component({
  selector: 'app-star-distribution',
  template: `
    @if (ratings().length === 0) {
      <p class="mb-0 text-body-secondary" data-testid="no-ratings">Noch keine Bewertungen.</p>
    } @else {
      <ul class="chart list-unstyled d-flex mb-0">
        @for (bar of bars(); track bar.stars) {
          <li class="flex-fill text-center" data-testid="star-bar">
            <span class="visually-hidden" data-testid="star-bar-label"
              >{{ bar.stars }} {{ bar.stars === 1 ? 'Stern' : 'Sterne' }}: {{ bar.count }}
              {{ bar.count === 1 ? 'Bewertung' : 'Bewertungen' }}</span
            >
            <div aria-hidden="true">
              <div class="plot d-flex align-items-end border-bottom px-1">
                <div
                  class="position-relative w-100 bg-warning"
                  data-testid="star-bar-fill"
                  [style.height.%]="bar.heightPercent"
                >
                  <span
                    class="position-absolute bottom-100 start-0 w-100 small"
                    data-testid="star-bar-count"
                    >{{ bar.count }}</span
                  >
                </div>
              </div>
              <span class="small text-nowrap">{{ bar.stars }} ★</span>
            </div>
          </li>
        }
      </ul>
    }
  `,
  styles: `
    .chart {
      max-width: 20rem;
    }

    /* Gleiche Breite für alle Säulen, unabhängig vom Inhalt. */
    .chart > li {
      flex-basis: 0;
    }

    /* Der Innenabstand oben hält Platz für die Zahl über der höchsten Säule frei. */
    .plot {
      height: 8rem;
      padding-top: 1.5rem;
    }
  `,
})
export class StarDistribution {
  readonly ratings = input.required<readonly RatingDto[]>();

  protected readonly bars = computed(() => {
    const counts = countByStars(this.ratings());
    // Mindestens 1, damit ohne gezählte Bewertung nicht durch 0 geteilt wird.
    const highest = Math.max(1, ...counts.map(({ count }) => count));
    return counts.map((entry) => ({ ...entry, heightPercent: (entry.count / highest) * 100 }));
  });
}
