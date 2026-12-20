import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { GameCatalogItemDto } from '../../api/models';
import { CatalogTable, formatStars } from './catalog-table';

const catan: GameCatalogItemDto = {
  id: 'id-catan',
  name: 'Catan',
  averageStars: 4.25,
  ratingCount: 4,
  ownerCount: 3,
  gameModeCount: 2,
  isOwnedByMe: true,
};
const anno: GameCatalogItemDto = {
  id: 'id-anno',
  name: 'Anno',
  averageStars: null,
  ratingCount: 0,
  ownerCount: 1,
  gameModeCount: 1,
  isOwnedByMe: false,
};

describe('CatalogTable', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  async function render(games: GameCatalogItemDto[]): Promise<HTMLElement> {
    const fixture = TestBed.createComponent(CatalogTable);
    fixture.componentRef.setInput('games', games);
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  function cells(row: Element): string[] {
    return Array.from(row.querySelectorAll('td')).map((td) => td.textContent?.trim() ?? '');
  }

  it('render_Games_ShowsAllColumnsPerRow', async () => {
    const compiled = await render([catan]);

    const row = compiled.querySelector('tbody tr')!;
    expect(cells(row)).toEqual(['Catan besitze ich', '4,3', '4', '3', '2']);
  });

  it('render_Games_NameLinksToDetails', async () => {
    const compiled = await render([catan]);

    const link = compiled.querySelector('tbody tr td a');
    expect(link?.textContent?.trim()).toBe('Catan');
    expect(link?.getAttribute('href')).toBe('/katalog/id-catan');
  });

  it('render_AverageStarsNull_ShowsDash', async () => {
    const compiled = await render([anno]);

    expect(compiled.querySelector('[data-testid="stars"]')?.textContent?.trim()).toBe('–');
  });

  it('render_OwnedOnlyByOthers_ShowsNoBadge', async () => {
    const compiled = await render([anno, catan]);

    const rows = compiled.querySelectorAll('tbody tr');
    expect(rows[0].querySelector('[data-testid="owned-badge"]')).toBeNull();
    expect(rows[1].querySelector('[data-testid="owned-badge"]')).not.toBeNull();
  });

  it('formatStars_Value_RoundsToOneDecimalWithComma', () => {
    expect(formatStars(4.25)).toBe('4,3');
    expect(formatStars(3)).toBe('3,0');
  });
});
