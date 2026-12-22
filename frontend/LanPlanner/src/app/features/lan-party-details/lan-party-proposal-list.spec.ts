import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RankingEntryDto } from '../../api/models';
import { LanPartyProposalList, UNAVAILABLE_TEXT } from './lan-party-proposal-list';

function entry(
  gameModeId: string,
  gameName: string | null,
  gameModeName: string | null,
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
