import { TestBed } from '@angular/core/testing';
import { RatingDto } from '../../api/models';
import { countByStars, StarDistribution } from './star-distribution';

/** Eine Bewertung je Eintrag in `stars`. */
function ratings(...stars: number[]): RatingDto[] {
  return stars.map((value, index) => ({
    userId: `user-${index}`,
    userName: `Gamer ${index}`,
    stars: value,
  }));
}

describe('countByStars', () => {
  it('countByStars_MixedRatings_CountsPerStar', () => {
    expect(countByStars(ratings(5, 3, 5, 1, 5, 3))).toEqual([
      { stars: 1, count: 1 },
      { stars: 2, count: 0 },
      { stars: 3, count: 2 },
      { stars: 4, count: 0 },
      { stars: 5, count: 3 },
    ]);
  });

  it('countByStars_NoRatings_ReturnsFiveZeros', () => {
    expect(countByStars([])).toEqual([
      { stars: 1, count: 0 },
      { stars: 2, count: 0 },
      { stars: 3, count: 0 },
      { stars: 4, count: 0 },
      { stars: 5, count: 0 },
    ]);
  });
});

describe('StarDistribution', () => {
  async function render(value: RatingDto[]): Promise<HTMLElement> {
    const fixture = TestBed.createComponent(StarDistribution);
    fixture.componentRef.setInput('ratings', value);
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  function all(compiled: HTMLElement, testId: string): HTMLElement[] {
    return Array.from(compiled.querySelectorAll<HTMLElement>(`[data-testid="${testId}"]`));
  }

  it('render_Ratings_ShowsFiveBarsWithCounts', async () => {
    const compiled = await render(ratings(5, 3, 5, 1));

    expect(all(compiled, 'star-bar').length).toBe(5);
    expect(all(compiled, 'star-bar-count').map((count) => count.textContent?.trim())).toEqual([
      '1',
      '0',
      '1',
      '0',
      '2',
    ]);
    expect(
      all(compiled, 'star-bar-label').map((label) =>
        label.textContent?.replace(/\s+/g, ' ').trim(),
      ),
    ).toEqual([
      '1 Stern: 1 Bewertung',
      '2 Sterne: 0 Bewertungen',
      '3 Sterne: 1 Bewertung',
      '4 Sterne: 0 Bewertungen',
      '5 Sterne: 2 Bewertungen',
    ]);
  });

  it('render_Ratings_ScalesBarsToShareOfAllRatings', async () => {
    const compiled = await render(ratings(5, 5, 5, 5, 4, 4, 3, 1));

    expect(all(compiled, 'star-bar-fill').map((bar) => bar.style.height)).toEqual([
      '12.5%',
      '0%',
      '12.5%',
      '25%',
      '50%',
    ]);
  });

  it('render_NoRatings_ShowsEmptyText', async () => {
    const compiled = await render([]);

    expect(compiled.textContent?.trim()).toBe('Noch keine Bewertungen.');
    expect(all(compiled, 'star-bar')).toEqual([]);
  });
});
