import { TestBed } from '@angular/core/testing';
import { CHANGELOG, formatDate } from './changelog';
import { Home } from './home';

describe('Home', () => {
  async function render(): Promise<HTMLElement> {
    const fixture = TestBed.createComponent(Home);
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  it('render_Always_ShowsEarlyAccessBadgeAndNote', async () => {
    const compiled = await render();

    expect(
      compiled.querySelector('h1 [data-testid="early-access-badge"]')?.textContent?.trim(),
    ).toBe('Early Access');
    expect(compiled.querySelector('[data-testid="early-access-note"]')?.textContent?.trim()).toBe(
      'Der LanPlanner ist noch im Aufbau. Es fehlen noch Funktionen, und es kann Fehler geben.',
    );
  });

  it('render_Changelog_ShowsAllEntriesInOrderWithFormattedDate', async () => {
    const compiled = await render();

    const entries = Array.from(compiled.querySelectorAll('[data-testid="changelog-entry"]')).map(
      (section) => ({
        date: section.querySelector('[data-testid="changelog-date"]')?.textContent?.trim(),
        items: Array.from(section.querySelectorAll('li')).map((li) => li.textContent?.trim()),
      }),
    );
    expect(entries).toEqual(
      CHANGELOG.map((entry) => {
        const [year, month, day] = entry.date.split('-');
        return { date: `${day}.${month}.${year}`, items: [...entry.items] };
      }),
    );
  });

  it('changelog_Dates_AreSortedDescending', () => {
    const dates = CHANGELOG.map((entry) => entry.date);

    // `yyyy-MM-dd` lässt sich als Text sortieren. Strikt: ein Tag hat höchstens einen Eintrag.
    const sorted = [...new Set(dates)].sort().reverse();
    expect(dates).toEqual(sorted);
  });

  it('changelog_Dates_HaveIsoFormat', () => {
    for (const entry of CHANGELOG) {
      expect(entry.date).toMatch(/^\d{4}-\d{2}-\d{2}$/);
    }
  });

  it('formatDate_IsoDate_ReturnsGermanFormat', () => {
    expect(formatDate('2026-01-05')).toBe('05.01.2026');
  });
});
