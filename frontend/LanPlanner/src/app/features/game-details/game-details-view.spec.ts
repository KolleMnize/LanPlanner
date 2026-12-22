import { TestBed } from '@angular/core/testing';
import { GameDto } from '../../api/models';
import { GameDetailsView } from './game-details-view';

const ME = 'user-me';
const OTHER = 'user-other';

function game(overrides: Partial<GameDto> = {}): GameDto {
  return {
    id: 'id-catan',
    name: 'Catan',
    gameModes: [{ id: 'mode-standard', name: 'Standard', maxPlayers: 4 }],
    owners: [],
    ratings: [],
    ...overrides,
  };
}

describe('GameDetailsView', () => {
  async function render(value: GameDto): Promise<HTMLElement> {
    const fixture = TestBed.createComponent(GameDetailsView);
    fixture.componentRef.setInput('game', value);
    fixture.componentRef.setInput('myUserId', ME);
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  function text(compiled: HTMLElement, testId: string): string | undefined {
    return compiled.querySelector(`[data-testid="${testId}"]`)?.textContent?.trim();
  }

  it('render_Game_ShowsName', async () => {
    const compiled = await render(game());

    expect(compiled.querySelector('h1')?.textContent).toContain('Catan');
  });

  it('render_Modes_ShowsNameAndMaxPlayers', async () => {
    const compiled = await render(
      game({
        gameModes: [
          { id: 'm1', name: 'Standard', maxPlayers: 4 },
          { id: 'm2', name: 'Team', maxPlayers: 8 },
        ],
      }),
    );

    const rows = Array.from(compiled.querySelectorAll('[data-testid="mode"]')).map((row) =>
      Array.from(row.querySelectorAll('td')).map((td) => td.textContent?.trim()),
    );
    expect(rows).toEqual([
      ['Standard', '4'],
      ['Team', '8'],
    ]);
  });

  it('render_Ratings_ShowsAverageAndCount', async () => {
    const compiled = await render(
      game({
        ratings: [
          { userId: OTHER, userName: 'Ben', stars: 4 },
          { userId: 'user-third', userName: 'Cleo', stars: 5 },
          { userId: 'user-fourth', userName: 'Dan', stars: 4 },
        ],
      }),
    );

    expect(text(compiled, 'stars')).toBe('4,3');
    expect(text(compiled, 'rating-count')).toBe('3');
  });

  it('render_NoRatings_ShowsDash', async () => {
    const compiled = await render(game());

    expect(text(compiled, 'stars')).toBe('–');
    expect(text(compiled, 'rating-count')).toBe('0');
  });

  it('render_MyRating_ShowsMyStars', async () => {
    const compiled = await render(
      game({
        ratings: [
          { userId: OTHER, userName: 'Ben', stars: 2 },
          { userId: ME, userName: 'Anna', stars: 5 },
        ],
      }),
    );

    expect(text(compiled, 'my-rating')).toBe('5 Sterne');
  });

  it('render_MyRatingOneStar_ShowsSingular', async () => {
    const compiled = await render(game({ ratings: [{ userId: ME, userName: 'Anna', stars: 1 }] }));

    expect(text(compiled, 'my-rating')).toBe('1 Stern');
  });

  it('render_NoMyRating_ShowsHint', async () => {
    const compiled = await render(
      game({ ratings: [{ userId: OTHER, userName: 'Ben', stars: 3 }] }),
    );

    expect(text(compiled, 'my-rating')).toBe('Du hast noch nicht bewertet.');
  });

  it('render_OwnedByMe_ShowsBadge', async () => {
    const compiled = await render(
      game({
        owners: [
          { userId: OTHER, name: 'Ben' },
          { userId: ME, name: 'Anna' },
        ],
      }),
    );

    expect(compiled.querySelector('[data-testid="owned-badge"]')).not.toBeNull();
    expect(text(compiled, 'owner-count')).toBe('2');
  });

  it('render_OwnedOnlyByOthers_ShowsNoBadge', async () => {
    const compiled = await render(game({ owners: [{ userId: OTHER, name: 'Ben' }] }));

    expect(compiled.querySelector('[data-testid="owned-badge"]')).toBeNull();
    expect(text(compiled, 'owner-count')).toBe('1');
  });
});
