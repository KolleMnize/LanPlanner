import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RankingEntryDto } from '../../api/models';
import {
  ALREADY_VETOED_HINT,
  LanPartyProposalList,
  myVoteLabel,
  myVoteText,
  ownerShareText,
  VOTE_DOWN,
  VOTE_UP,
  UNAVAILABLE_TEXT,
  voteAction,
  VoteRequest,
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
    ownerCount: 0,
    participantCount: 1,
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
    canVote = false,
    busyId: string | null = null,
  ): Promise<void> {
    fixture = TestBed.createComponent(LanPartyProposalList);
    fixture.componentRef.setInput('entries', entries);
    fixture.componentRef.setInput('canRemove', canRemove);
    fixture.componentRef.setInput('removingId', removingId);
    fixture.componentRef.setInput('canVote', canVote);
    fixture.componentRef.setInput('busyId', busyId);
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
    ).slice(0, 9);
    return cells.every((td) => td.classList.contains('text-body-secondary'));
  }

  function removeButtons(): HTMLButtonElement[] {
    return Array.from(
      element.querySelectorAll<HTMLButtonElement>('[data-testid="remove-proposal"]'),
    );
  }

  /** Rendert mit `canVote = true`. */
  async function renderVoting(
    entries: RankingEntryDto[],
    busyId: string | null = null,
  ): Promise<void> {
    await render(entries, false, null, true, busyId);
  }

  function button(testId: string, row = 0): HTMLButtonElement | null {
    return cell(testId, row) as HTMLButtonElement | null;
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

  it('ownerShareText_SomeOwners_ShowsRoundedPercentAndCounts', () => {
    const some = entry('m1', 'Catan', 'Standard', { ownerCount: 3, participantCount: 8 });

    expect(ownerShareText(some)).toBe('38 % (3 von 8)');
  });

  it('ownerShareText_NoOwners_ShowsZeroPercent', () => {
    const none = entry('m1', 'Catan', 'Standard', { ownerCount: 0, participantCount: 8 });

    expect(ownerShareText(none)).toBe('0 % (0 von 8)');
  });

  it('ownerShareText_AllOwners_ShowsHundredPercent', () => {
    const all = entry('m1', 'Catan', 'Standard', { ownerCount: 8, participantCount: 8 });

    expect(ownerShareText(all)).toBe('100 % (8 von 8)');
  });

  it('ownerShareText_Unavailable_ShowsDash', () => {
    const unavailable = entry('m1', null, null, { ownerCount: 0, participantCount: 8 });

    expect(ownerShareText(unavailable)).toBe('–');
  });

  it('render_Entry_ShowsOwnerShare', async () => {
    await render([entry('m1', 'Catan', 'Standard', { ownerCount: 1, participantCount: 2 })]);

    expect(cellText('owner-share')).toBe('50 % (1 von 2)');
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
    expect(cellText('owner-share')).toBe('–');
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

  it('voteAction_NoVote_ReturnsCast', () => {
    expect(voteAction(null, VOTE_UP)).toBe('cast');
    expect(voteAction(null, VOTE_DOWN)).toBe('cast');
  });

  it('voteAction_SameDirection_ReturnsRemove', () => {
    expect(voteAction(VOTE_UP, VOTE_UP)).toBe('remove');
    expect(voteAction(VOTE_DOWN, VOTE_DOWN)).toBe('remove');
  });

  it('voteAction_OtherDirection_ReturnsChange', () => {
    expect(voteAction(VOTE_UP, VOTE_DOWN)).toBe('change');
    expect(voteAction(VOTE_DOWN, VOTE_UP)).toBe('change');
  });

  it('render_CanVote_ShowsVoteButtons', async () => {
    await renderVoting([entry('m1', 'Catan', 'Standard')]);

    expect(button('vote-up')).not.toBeNull();
    expect(button('vote-down')).not.toBeNull();
    expect(button('cast-veto')).not.toBeNull();
    expect(cell('my-vote')).toBeNull();
    expect(button('vote-up')!.textContent).toContain('dafür: Catan (Standard)');
    expect(button('cast-veto')!.getAttribute('aria-label')).toBe('Veto gegen Catan (Standard)');
  });

  it('render_CannotVote_ShowsReadOnly', async () => {
    await render([entry('m1', 'Catan', 'Standard', { myVote: VOTE_UP, vetoedByMe: true })]);

    expect(button('vote-up')).toBeNull();
    expect(button('vote-down')).toBeNull();
    expect(button('cast-veto')).toBeNull();
    expect(button('remove-veto')).toBeNull();
    expect(cellText('my-vote')).toBe('👍');
    expect(cellText('my-veto')).toBe('Veto');
  });

  it('render_MyVoteUp_UpButtonPressed', async () => {
    await renderVoting([entry('m1', 'Catan', 'Standard', { myVote: VOTE_UP })]);

    expect(button('vote-up')!.getAttribute('aria-pressed')).toBe('true');
    expect(button('vote-up')!.classList).toContain('btn-success');
    expect(button('vote-down')!.getAttribute('aria-pressed')).toBe('false');
    expect(button('vote-down')!.classList).toContain('btn-outline-danger');
  });

  it('render_MyVoteDown_DownButtonPressed', async () => {
    await renderVoting([entry('m1', 'Catan', 'Standard', { myVote: VOTE_DOWN })]);

    expect(button('vote-down')!.getAttribute('aria-pressed')).toBe('true');
    expect(button('vote-down')!.classList).toContain('btn-danger');
    expect(button('vote-up')!.getAttribute('aria-pressed')).toBe('false');
  });

  it('clickVote_EmitsVoteRequest', async () => {
    await renderVoting([entry('m1', 'Catan', 'Standard'), entry('m2', 'Doom', 'Deathmatch')]);
    const emitted: VoteRequest[] = [];
    fixture.componentInstance.vote.subscribe((request) => emitted.push(request));

    button('vote-down', 1)!.click();
    button('vote-up', 0)!.click();

    expect(emitted).toEqual([
      { gameModeId: 'm2', direction: VOTE_DOWN },
      { gameModeId: 'm1', direction: VOTE_UP },
    ]);
  });

  it('render_Busy_DisablesButtonsOfRow', async () => {
    await renderVoting(
      [entry('m1', 'Catan', 'Standard'), entry('m2', 'Doom', 'Deathmatch', { vetoedByMe: true })],
      'm1',
    );

    expect([button('vote-up', 0)!, button('vote-down', 0)!].map((b) => b.disabled)).toEqual([
      true,
      true,
    ]);
    expect(
      [button('vote-up', 1)!, button('vote-down', 1)!, button('remove-veto', 1)!].map(
        (b) => b.disabled,
      ),
    ).toEqual([false, false, false]);
  });

  it('render_BusyWithVeto_DisablesRemoveVeto', async () => {
    await renderVoting([entry('m1', 'Catan', 'Standard', { vetoedByMe: true })], 'm1');

    expect(button('remove-veto')!.disabled).toBe(true);
  });

  it('render_BusyWithoutVeto_DisablesCastVeto', async () => {
    await renderVoting([entry('m1', 'Catan', 'Standard'), entry('m2', 'Doom', 'Deathmatch')], 'm1');

    expect(button('cast-veto', 0)!.disabled).toBe(true);
    expect(button('cast-veto', 1)!.disabled).toBe(false);
  });

  it('render_VetoedByMeElsewhere_DisablesVetoButtons', async () => {
    await renderVoting([
      entry('m1', 'Catan', 'Standard'),
      entry('m2', 'Doom', 'Deathmatch', { vetoCount: 1, vetoedByMe: true }),
    ]);

    expect(button('cast-veto', 0)!.disabled).toBe(true);
    expect(button('cast-veto', 0)!.title).toBe(ALREADY_VETOED_HINT);
    expect(button('cast-veto', 1)).toBeNull();
  });

  it('render_NoVetoByMe_EnablesVetoButtonsWithoutHint', async () => {
    await renderVoting([entry('m1', 'Catan', 'Standard', { vetoCount: 1 })]);

    expect(button('cast-veto')!.disabled).toBe(false);
    expect(button('cast-veto')!.hasAttribute('title')).toBe(false);
  });

  it('render_VetoedByMe_ShowsRemoveVeto', async () => {
    await renderVoting([entry('m1', 'Catan', 'Standard', { vetoCount: 1, vetoedByMe: true })]);

    expect(button('remove-veto')!.disabled).toBe(false);
    expect(button('remove-veto')!.getAttribute('aria-label')).toBe(
      'Veto gegen Catan (Standard) entfernen',
    );
    expect(button('cast-veto')).toBeNull();
    expect(cell('my-veto')).toBeNull();
  });

  it('clickVeto_EmitsCastVeto', async () => {
    await renderVoting([entry('m1', 'Catan', 'Standard'), entry('m2', 'Doom', 'Deathmatch')]);
    const emitted: string[] = [];
    fixture.componentInstance.castVeto.subscribe((id) => emitted.push(id));

    button('cast-veto', 1)!.click();

    expect(emitted).toEqual(['m2']);
  });

  it('clickRemoveVeto_EmitsRemoveVeto', async () => {
    await renderVoting([
      entry('m1', 'Catan', 'Standard'),
      entry('m2', 'Doom', 'Deathmatch', { vetoCount: 1, vetoedByMe: true }),
    ]);
    const emitted: string[] = [];
    fixture.componentInstance.removeVeto.subscribe((id) => emitted.push(id));

    button('remove-veto', 1)!.click();

    expect(emitted).toEqual(['m2']);
  });

  it('render_UnavailableWithoutVote_ShowsNoVoteButtons', async () => {
    await renderVoting([entry('m1', null, null)]);

    expect(button('vote-up')).toBeNull();
    expect(button('vote-down')).toBeNull();
    expect(cellText('my-vote')).toBe('–');
  });

  it('render_UnavailableWithVote_ShowsOnlyActiveButton', async () => {
    await renderVoting([entry('m1', null, null, { myVote: VOTE_DOWN })]);

    expect(button('vote-up')).toBeNull();
    expect(button('vote-down')!.getAttribute('aria-pressed')).toBe('true');
  });

  it('render_UnavailableWithVeto_ShowsRemoveVeto', async () => {
    await renderVoting([entry('m1', null, null, { vetoCount: 1, vetoedByMe: true })]);

    expect(button('remove-veto')).not.toBeNull();
  });

  it('render_UnavailableWithoutVeto_ShowsNoVetoButton', async () => {
    await renderVoting([entry('m1', null, null)]);

    expect(button('cast-veto')).toBeNull();
    expect(button('remove-veto')).toBeNull();
  });
});
