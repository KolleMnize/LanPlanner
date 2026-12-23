import { TestBed } from '@angular/core/testing';
import { GameDto } from '../../api/models';
import { GameDetailsView } from './game-details-view';

const ME = 'user-me';
const OTHER = 'user-other';

function game(overrides: Partial<GameDto> = {}): GameDto {
  return {
    id: 'id-catan',
    name: 'Catan',
    gameModes: [{ id: 'mode-standard', name: 'Standard', maxPlayers: 4, isDefault: true }],
    owners: [],
    ratings: [],
    ...overrides,
  };
}

describe('GameDetailsView', () => {
  async function create(value: GameDto) {
    const fixture = TestBed.createComponent(GameDetailsView);
    fixture.componentRef.setInput('game', value);
    fixture.componentRef.setInput('myUserId', ME);
    await fixture.whenStable();
    return { fixture, compiled: fixture.nativeElement as HTMLElement };
  }

  async function render(value: GameDto): Promise<HTMLElement> {
    return (await create(value)).compiled;
  }

  /** Klickbares `span` des `n`-ten Sterns (1–5) in `NgbRating`. */
  function star(compiled: HTMLElement, n: number): HTMLElement {
    const stars = compiled.querySelectorAll<HTMLElement>(
      '[data-testid="my-rating"] > span:not(.visually-hidden)',
    );
    return stars[n - 1];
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
          { id: 'm1', name: 'Standard', maxPlayers: 4, isDefault: true },
          { id: 'm2', name: 'Team', maxPlayers: 8, isDefault: false },
        ],
      }),
    );

    const rows = Array.from(compiled.querySelectorAll('[data-testid="mode"]')).map((row) =>
      Array.from(row.querySelectorAll('td'))
        .slice(0, 2)
        .map((td) => td.textContent?.trim()),
    );
    expect(rows).toEqual([
      ['Standard', '4'],
      ['Team', '8'],
    ]);
  });

  describe('edit', () => {
    const standard = { id: 'm1', name: 'Standard', maxPlayers: 4, isDefault: true };
    const team = { id: 'm2', name: 'Team', maxPlayers: 8, isDefault: false };

    async function createWithModes() {
      const { fixture, compiled } = await create(game({ gameModes: [standard, team] }));
      const [standardRow, teamRow] = Array.from(
        compiled.querySelectorAll<HTMLElement>('[data-testid="mode"]'),
      );
      return { view: fixture.componentInstance, compiled, standardRow, teamRow };
    }

    function button(parent: HTMLElement, testId: string): HTMLButtonElement | null {
      return parent.querySelector(`[data-testid="${testId}"]`);
    }

    it('render_DefaultMode_ShowsOnlyChangeMaxPlayers', async () => {
      const { standardRow } = await createWithModes();

      expect(button(standardRow, 'rename-mode')).toBeNull();
      expect(button(standardRow, 'change-max-players')).not.toBeNull();
    });

    it('render_OtherMode_ShowsBothButtonsNamingTheMode', async () => {
      const { teamRow } = await createWithModes();

      expect(button(teamRow, 'rename-mode')?.textContent?.trim()).toBe('Umbenennen: Modus Team');
      expect(button(teamRow, 'change-max-players')?.textContent?.trim()).toBe(
        'Spieleranzahl ändern: Modus Team',
      );
    });

    it('renameGame_Click_Emits', async () => {
      const { view, compiled } = await createWithModes();
      let emits = 0;
      view.renameGame.subscribe(() => emits++);

      button(compiled, 'rename-game')!.click();

      expect(emits).toBe(1);
    });

    it('renameMode_Click_EmitsMode', async () => {
      const { view, teamRow } = await createWithModes();
      const emitted: unknown[] = [];
      view.renameMode.subscribe((mode) => emitted.push(mode));

      button(teamRow, 'rename-mode')!.click();

      expect(emitted).toEqual([team]);
    });

    it('changeMaxPlayers_Click_EmitsModeOfRow', async () => {
      const { view, standardRow, teamRow } = await createWithModes();
      const emitted: unknown[] = [];
      view.changeMaxPlayers.subscribe((mode) => emitted.push(mode));

      button(standardRow, 'change-max-players')!.click();
      button(teamRow, 'change-max-players')!.click();

      expect(emitted).toEqual([standard, team]);
    });
  });

  describe('admin', () => {
    const standard = { id: 'm1', name: 'Standard', maxPlayers: 4, isDefault: true };
    const team = { id: 'm2', name: 'Team', maxPlayers: 8, isDefault: false };
    const duel = { id: 'm3', name: 'Duell', maxPlayers: 2, isDefault: false };

    async function createAs(isAdmin: boolean) {
      const { fixture, compiled } = await create(game({ gameModes: [standard, team, duel] }));
      fixture.componentRef.setInput('isAdmin', isAdmin);
      await fixture.whenStable();
      const removeButtons = Array.from(
        compiled.querySelectorAll<HTMLButtonElement>('[data-testid="remove-mode"]'),
      );
      return { view: fixture.componentInstance, compiled, removeButtons };
    }

    it('render_NotAdmin_HidesDeleteGameAndRemoveMode', async () => {
      const { compiled, removeButtons } = await createAs(false);

      expect(button(compiled, 'delete-game')).toBeNull();
      expect(removeButtons).toEqual([]);
    });

    it('render_Admin_ShowsDeleteGameAndRemoveModeExceptForDefaultMode', async () => {
      const { compiled, removeButtons } = await createAs(true);

      expect(text(compiled, 'delete-game')).toBe('Spiel löschen');
      expect(removeButtons.map((b) => b.textContent?.trim())).toEqual([
        'Entfernen: Modus Team',
        'Entfernen: Modus Duell',
      ]);
    });

    it('deleteGame_Click_Emits', async () => {
      const { view, compiled } = await createAs(true);
      let emits = 0;
      view.deleteGame.subscribe(() => emits++);

      button(compiled, 'delete-game')!.click();

      expect(emits).toBe(1);
    });

    it('removeMode_Click_EmitsModeOfRow', async () => {
      const { view, removeButtons } = await createAs(true);
      const emitted: unknown[] = [];
      view.removeMode.subscribe((mode) => emitted.push(mode));

      removeButtons[1].click();

      expect(emitted).toEqual([duel]);
    });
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

  it('render_MyRating_RatingShowsMyStars', async () => {
    const compiled = await render(
      game({
        ratings: [
          { userId: OTHER, userName: 'Ben', stars: 2 },
          { userId: ME, userName: 'Anna', stars: 5 },
        ],
      }),
    );

    const rating = compiled.querySelector('[data-testid="my-rating"]');
    expect(rating?.getAttribute('aria-valuenow')).toBe('5');
    expect(rating?.getAttribute('aria-valuetext')).toBe('5 von 5 Sternen');
    expect(text(compiled, 'my-rating-text')).toBe('5 Sterne');
  });

  it('render_MyRatingOneStar_ShowsSingular', async () => {
    const compiled = await render(game({ ratings: [{ userId: ME, userName: 'Anna', stars: 1 }] }));

    expect(text(compiled, 'my-rating-text')).toBe('1 Stern');
  });

  it('render_NoMyRating_ShowsEmptyStars', async () => {
    const compiled = await render(
      game({ ratings: [{ userId: OTHER, userName: 'Ben', stars: 3 }] }),
    );

    const rating = compiled.querySelector('[data-testid="my-rating"]');
    expect(rating?.getAttribute('aria-valuenow')).toBe('0');
    expect(compiled.querySelector('[data-testid="my-rating-text"]')).toBeNull();
  });

  it('render_NoMyRating_HidesRemoveButton', async () => {
    const compiled = await render(game());

    expect(compiled.querySelector('[data-testid="remove-rating"]')).toBeNull();
  });

  it('render_MyRating_ShowsRemoveButton', async () => {
    const compiled = await render(game({ ratings: [{ userId: ME, userName: 'Anna', stars: 3 }] }));

    expect(text(compiled, 'remove-rating')).toBe('Bewertung entfernen');
  });

  it('clickStar_EmitsRate', async () => {
    const { fixture, compiled } = await create(game());
    const emitted: number[] = [];
    fixture.componentInstance.rate.subscribe((stars) => emitted.push(stars));

    star(compiled, 4).click();
    await fixture.whenStable();

    expect(emitted).toEqual([4]);
  });

  it('clickStar_SameAsMyRating_EmitsNothing', async () => {
    const { fixture, compiled } = await create(
      game({ ratings: [{ userId: ME, userName: 'Anna', stars: 4 }] }),
    );
    const emitted: number[] = [];
    fixture.componentInstance.rate.subscribe((stars) => emitted.push(stars));

    star(compiled, 4).click();
    await fixture.whenStable();

    expect(emitted).toEqual([]);
  });

  it('keyHome_WithMyRating_EmitsNothingAndKeepsMyStars', async () => {
    const { fixture, compiled } = await create(
      game({ ratings: [{ userId: ME, userName: 'Anna', stars: 3 }] }),
    );
    const emitted: number[] = [];
    fixture.componentInstance.rate.subscribe((stars) => emitted.push(stars));
    const rating = compiled.querySelector('[data-testid="my-rating"]') as HTMLElement;

    rating.dispatchEvent(new KeyboardEvent('keydown', { key: 'Home' }));
    await fixture.whenStable();

    expect(emitted).toEqual([]);
    expect(rating.getAttribute('aria-valuenow')).toBe('3');
  });

  it('newGameAfterFailedClick_SameRating_ResetsStars', async () => {
    const value = game({ ratings: [{ userId: ME, userName: 'Anna', stars: 2 }] });
    const { fixture, compiled } = await create(value);
    star(compiled, 5).click();
    await fixture.whenStable();
    const rating = compiled.querySelector('[data-testid="my-rating"]') as HTMLElement;
    expect(rating.getAttribute('aria-valuenow')).toBe('5');

    fixture.componentRef.setInput('game', { ...value });
    await fixture.whenStable();

    expect(rating.getAttribute('aria-valuenow')).toBe('2');
  });

  it('clickRemove_EmitsRemoveRating', async () => {
    const { fixture, compiled } = await create(
      game({ ratings: [{ userId: ME, userName: 'Anna', stars: 3 }] }),
    );
    let removed = 0;
    fixture.componentInstance.removeRating.subscribe(() => removed++);

    (compiled.querySelector('[data-testid="remove-rating"]') as HTMLButtonElement).click();

    expect(removed).toBe(1);
  });

  it('removeRating_Succeeds_FocusesRatingsHeading', async () => {
    const { fixture, compiled } = await create(
      game({ ratings: [{ userId: ME, userName: 'Anna', stars: 3 }] }),
    );
    document.body.appendChild(compiled);

    const remove = compiled.querySelector<HTMLButtonElement>('[data-testid="remove-rating"]')!;
    remove.focus();
    remove.click();
    fixture.componentRef.setInput('game', game());
    await fixture.whenStable();

    expect(document.activeElement?.id).toBe('ratings-heading');
    compiled.remove();
  });

  it('render_RatingBusy_DisablesRatingAndRemoveButton', async () => {
    const { fixture, compiled } = await create(
      game({ ratings: [{ userId: ME, userName: 'Anna', stars: 3 }] }),
    );
    const emitted: number[] = [];
    fixture.componentInstance.rate.subscribe((stars) => emitted.push(stars));

    fixture.componentRef.setInput('ratingBusy', true);
    await fixture.whenStable();
    star(compiled, 5).click();
    await fixture.whenStable();

    const rating = compiled.querySelector('[data-testid="my-rating"]');
    expect(rating?.getAttribute('aria-disabled')).toBe('true');
    expect(
      (compiled.querySelector('[data-testid="remove-rating"]') as HTMLButtonElement).disabled,
    ).toBe(true);
    expect(emitted).toEqual([]);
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

  const OWNED_BY_ME = { owners: [{ userId: ME, name: 'Anna' }] };

  function button(compiled: HTMLElement, testId: string): HTMLButtonElement | null {
    return compiled.querySelector<HTMLButtonElement>(`[data-testid="${testId}"]`);
  }

  it('render_NotOwned_ShowsReportButton', async () => {
    const compiled = await render(game({ owners: [{ userId: OTHER, name: 'Ben' }] }));

    expect(text(compiled, 'report-ownership')).toBe('Besitze ich');
    expect(button(compiled, 'withdraw-ownership')).toBeNull();
  });

  it('render_Owned_ShowsWithdrawButton', async () => {
    const compiled = await render(game(OWNED_BY_ME));

    expect(text(compiled, 'withdraw-ownership')).toBe('Besitze ich nicht mehr');
    expect(button(compiled, 'report-ownership')).toBeNull();
  });

  it('clickReport_EmitsReportOwnership', async () => {
    const { fixture, compiled } = await create(game());
    let reported = 0;
    fixture.componentInstance.reportOwnership.subscribe(() => reported++);

    button(compiled, 'report-ownership')!.click();

    expect(reported).toBe(1);
  });

  it('clickWithdraw_EmitsWithdrawOwnership', async () => {
    const { fixture, compiled } = await create(game(OWNED_BY_ME));
    let withdrawn = 0;
    fixture.componentInstance.withdrawOwnership.subscribe(() => withdrawn++);

    button(compiled, 'withdraw-ownership')!.click();

    expect(withdrawn).toBe(1);
  });

  it('render_OwnershipBusy_DisablesButton', async () => {
    const { fixture, compiled } = await create(game());
    fixture.componentRef.setInput('ownershipBusy', true);
    await fixture.whenStable();
    expect(button(compiled, 'report-ownership')!.disabled).toBe(true);

    fixture.componentRef.setInput('game', game(OWNED_BY_ME));
    await fixture.whenStable();
    expect(button(compiled, 'withdraw-ownership')!.disabled).toBe(true);
  });
});
