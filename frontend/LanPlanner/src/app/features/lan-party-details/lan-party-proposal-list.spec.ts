import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RankingEntryDto } from '../../api/models';
import {
  LanPartyProposalList,
  myVoteLabel,
  myVoteText,
  VOTE_DOWN,
  VOTE_UP,
  UNAVAILABLE_TEXT,
} from './lan-party-proposal-list';

function entry(
  gameModeId: string,
  gameName: string | null,
  gameModeName: string | null,
  overrides: Partial<RankingEntryDto> = {},
): RankingEntryDto {
  return {
    gameModeId,
    gameName,
    gameModeName,
    averageStars: null,
    ratingCount: 0,
    isInLibrary: gameName !== null,
    score: 0,
    upVotes: 0,
    downVotes: 0,
    vetoCount: 0,
    myVote: null,
    vetoedByMe: false,
    ...overrides,
  };
}

describe('LanPartyProposalList', () => {
  let fixture: ComponentFixture<LanPartyProposalList>;
  let element: HTMLElement;

  async function render(
    entries: RankingEntryDto[],
    canRemove = false,
    removingId: string | null = null,
  ): Promise<void> {
    fixture = TestBed.createComponent(LanPartyProposalList);
    fixture.componentRef.setInput('entries', entries);
    fixture.componentRef.setInput('canRemove', canRemove);
    fixture.componentRef.setInput('removingId', removingId);
    element = fixture.nativeElement as HTMLElement;
    await fixture.whenStable();
  }

  function labels(): string[] {
    return Array.from(element.querySelectorAll('[data-testid="proposal-label"]')).map(
      (label) => label.textContent?.trim() ?? '',
    );
  }

  function cell(testId: string, row = 0): HTMLElement | null {
    const rows = element.querySelectorAll('[data-testid="proposal"]');
    return rows[row].querySelector<HTMLElement>(`[data-testid="${testId}"]`);
  }

  function cellText(testId: string, row = 0): string {
    return cell(testId, row)!.textContent?.trim() ?? '';
  }

  function isGrayedOut(row = 0): boolean {
    const cells = Array.from(
      element.querySelectorAll('[data-testid="proposal"]')[row].querySelectorAll('td'),
    ).slice(0, 8);
    return cells.every((td) => td.classList.contains('text-body-secondary'));
  }

  function removeButtons(): HTMLButtonElement[] {
    return Array.from(
      element.querySelectorAll<HTMLButtonElement>('[data-testid="remove-proposal"]'),
    );
  }

  it('entries_Empty_ShowsEmptyText', async () => {
    await render([]);

    expect(element.querySelector('[data-testid="no-proposals"]')?.textContent?.trim()).toBe(
      'Noch keine Vorschläge.',
    );
    expect(labels()).toEqual([]);
  });

  it('entries_WithNames_ShowsGameAndModeInGivenOrder', async () => {
    await render([entry('m2', 'Doom', 'Deathmatch'), entry('m1', 'Catan', 'Standard')]);

    expect(labels()).toEqual(['Doom (Deathmatch)', 'Catan (Standard)']);
  });

  it('entries_NamesNull_ShowsUnavailable', async () => {
    await render([entry('m1', null, null), entry('m2', 'Doom', null)]);

    expect(labels()).toEqual([UNAVAILABLE_TEXT, UNAVAILABLE_TEXT]);
  });

  it('render_Entry_ShowsScoreVotesAndVetos', async () => {
    await render([
      entry('m1', 'Catan', 'Standard', { score: -1, upVotes: 2, downVotes: 3, vetoCount: 1 }),
    ]);

    expect(cellText('score')).toBe('-1');
    expect(cellText('votes')).toBe('2 / 3');
    expect(cellText('vetos')).toBe('1');
  });

  it('render_AverageStars_ShowsOneDecimal', async () => {
    await render([entry('m1', 'Catan', 'Standard', { averageStars: 4.25, ratingCount: 4 })]);

    expect(cellText('stars')).toBe('4,3');
    expect(cellText('ratings')).toBe('4');
  });

  it('render_AverageStarsNull_ShowsDash', async () => {
    await render([entry('m1', 'Catan', 'Standard', { averageStars: null })]);

    expect(cellText('stars')).toBe('–');
  });

  it('render_Vetoed_IsGrayedOut', async () => {
    await render([entry('m1', 'Catan', 'Standard', { vetoCount: 1 })]);

    expect(isGrayedOut()).toBe(true);
  });

  it('render_NotVetoed_IsNotGrayedOut', async () => {
    await render([entry('m1', 'Catan', 'Standard')]);

    expect(isGrayedOut()).toBe(false);
  });

  it('render_Unavailable_ShowsUnavailableAndDashes', async () => {
    await render([
      entry('m1', null, null, { averageStars: 4, ratingCount: 2, score: 3, upVotes: 3 }),
    ]);

    expect(cellText('proposal-label')).toBe(UNAVAILABLE_TEXT);
    expect(cellText('stars')).toBe('–');
    expect(cellText('ratings')).toBe('–');
    expect(cellText('score')).toBe('3');
    expect(cellText('votes')).toBe('3 / 0');
  });

  it('render_UnavailableWithVeto_ShowsVeto', async () => {
    await render([entry('m1', null, null, { vetoCount: 1, vetoedByMe: true })]);

    expect(cellText('vetos')).toBe('1');
    expect(cell('my-veto')).not.toBeNull();
    expect(isGrayedOut()).toBe(true);
  });

  it('render_MyVoteUp_ShowsUp', async () => {
    await render([entry('m1', 'Catan', 'Standard', { myVote: VOTE_UP })]);

    expect(cellText('my-vote')).toBe('👍');
    expect(cellText('my-vote-label')).toBe('Deine Stimme: dafür');
  });

  it('render_MyVoteDown_ShowsDown', async () => {
    await render([entry('m1', 'Catan', 'Standard', { myVote: VOTE_DOWN })]);

    expect(cellText('my-vote')).toBe('👎');
    expect(cellText('my-vote-label')).toBe('Deine Stimme: dagegen');
  });

  it('render_MyVoteNull_ShowsDash', async () => {
    await render([entry('m1', 'Catan', 'Standard', { myVote: null })]);

    expect(cellText('my-vote')).toBe('–');
    expect(cellText('my-vote-label')).toBe('Deine Stimme: keine');
  });

  it('render_VetoedByMe_ShowsBadge', async () => {
    await render([entry('m1', 'Catan', 'Standard', { vetoCount: 1, vetoedByMe: true })]);

    expect(cellText('my-veto')).toBe('Veto');
  });

  it('render_NotVetoedByMe_HidesBadge', async () => {
    await render([entry('m1', 'Catan', 'Standard', { vetoCount: 1 })]);

    expect(cell('my-veto')).toBeNull();
  });

  it('myVoteText_Values_MatchLabels', () => {
    expect([0, 1, null].map(myVoteText)).toEqual(['👍', '👎', '–']);
    expect([0, 1, null].map(myVoteLabel)).toEqual([
      'Deine Stimme: dafür',
      'Deine Stimme: dagegen',
      'Deine Stimme: keine',
    ]);
  });

  it('remove_CanRemove_ShowsButton', async () => {
    await render([entry('m1', 'Catan', 'Standard')], true);

    expect(removeButtons()).toHaveLength(1);
    expect(removeButtons()[0].getAttribute('aria-label')).toBe(
      'Vorschlag Catan (Standard) entfernen',
    );
  });

  it('remove_CannotRemove_HidesButton', async () => {
    await render([entry('m1', 'Catan', 'Standard')], false);

    expect(removeButtons()).toEqual([]);
  });

  it('remove_Removing_DisablesButton', async () => {
    await render([entry('m1', 'Catan', 'Standard'), entry('m2', 'Doom', 'Deathmatch')], true, 'm1');

    expect(removeButtons().map((button) => button.disabled)).toEqual([true, true]);
  });

  it('remove_Click_EmitsGameModeId', async () => {
    await render([entry('m1', 'Catan', 'Standard'), entry('m2', 'Doom', 'Deathmatch')], true);
    const emitted: string[] = [];
    fixture.componentInstance.remove.subscribe((id) => emitted.push(id));

    removeButtons()[1].click();

    expect(emitted).toEqual(['m2']);
  });
});
