import { ComponentFixture, TestBed } from '@angular/core/testing';
import { LanPartyDto, ParticipantDto } from '../../api/models';
import { LanPartyDetailsView } from './lan-party-details-view';

function lanParty(overrides: Partial<LanPartyDto> = {}): LanPartyDto {
  return {
    id: 'lp1',
    name: 'Winter-LAN',
    start: '2026-12-24',
    end: '2026-12-26',
    isEnded: false,
    votingIsOpen: true,
    participants: [],
    proposedGameModeIds: [],
    ...overrides,
  };
}

function participant(userId: string, name: string, isModerator = false): ParticipantDto {
  return { userId, name, isModerator };
}

describe('LanPartyDetailsView', () => {
  let fixture: ComponentFixture<LanPartyDetailsView>;
  let element: HTMLElement;

  async function render(value: LanPartyDto, currentUserId = 'user-me'): Promise<void> {
    fixture = TestBed.createComponent(LanPartyDetailsView);
    fixture.componentRef.setInput('lanParty', value);
    fixture.componentRef.setInput('currentUserId', currentUserId);
    element = fixture.nativeElement as HTMLElement;
    await fixture.whenStable();
  }

  function rows(): HTMLElement[] {
    return Array.from(element.querySelectorAll<HTMLElement>('[data-testid="participant"]'));
  }

  function rowOf(name: string): HTMLElement {
    return rows().find(
      (row) => row.querySelector('[data-testid="participant-name"]')?.textContent?.trim() === name,
    )!;
  }

  it('render_LanParty_ShowsNameAndPeriod', async () => {
    await render(lanParty());

    expect(element.querySelector('h1')?.textContent).toContain('Winter-LAN');
    expect(element.querySelector('[data-testid="period"]')?.textContent?.trim()).toBe(
      '24.12.2026 – 26.12.2026',
    );
  });

  it('render_VotingOpen_ShowsVotingOpen', async () => {
    await render(lanParty({ votingIsOpen: true }));

    expect(element.querySelector('[data-testid="status"]')?.textContent?.trim()).toBe(
      'Abstimmung offen',
    );
  });

  it('render_VotingClosed_ShowsVotingClosed', async () => {
    await render(lanParty({ votingIsOpen: false }));

    expect(element.querySelector('[data-testid="status"]')?.textContent?.trim()).toBe(
      'Abstimmung geschlossen',
    );
  });

  it('render_Ended_ShowsEndedBadge', async () => {
    await render(lanParty({ isEnded: true, votingIsOpen: false }));

    expect(element.querySelector('[data-testid="status"] .badge')?.textContent?.trim()).toBe(
      'beendet',
    );
  });

  it('render_Participants_SortedByName', async () => {
    await render(
      lanParty({
        participants: [
          participant('u1', 'Zoe'),
          participant('u2', 'bob'),
          participant('u3', 'Änne'),
          participant('u4', 'Alice'),
        ],
      }),
    );

    expect(
      rows().map((row) =>
        row.querySelector('[data-testid="participant-name"]')?.textContent?.trim(),
      ),
    ).toEqual(['Alice', 'Änne', 'bob', 'Zoe']);
  });

  it('render_OwnRow_MarkedAsMe', async () => {
    await render(
      lanParty({ participants: [participant('user-me', 'Alice'), participant('u2', 'Bob')] }),
    );

    expect(rowOf('Alice').querySelector('[data-testid="me-badge"]')?.textContent).toContain('du');
    expect(rowOf('Bob').querySelector('[data-testid="me-badge"]')).toBeNull();
  });

  it('render_Moderator_ShowsBadgeOnlyForModerators', async () => {
    await render(
      lanParty({ participants: [participant('u1', 'Alice', true), participant('u2', 'Bob')] }),
    );

    expect(rowOf('Alice').querySelector('[data-testid="moderator-badge"]')).not.toBeNull();
    expect(rowOf('Bob').querySelector('[data-testid="moderator-badge"]')).toBeNull();
  });

  it('render_Table_WrappedInTableResponsive', async () => {
    await render(lanParty({ participants: [participant('u1', 'Alice')] }));

    expect(element.querySelector('.table-responsive table')).not.toBeNull();
  });
  function toggleButton(): HTMLButtonElement | null {
    return element.querySelector<HTMLButtonElement>('[data-testid="toggle-voting"]');
  }

  const moderator = participant('user-me', 'Alice', true);

  it('toggleVoting_ModeratorVotingClosed_ShowsOpenButton', async () => {
    await render(lanParty({ votingIsOpen: false, participants: [moderator] }));

    expect(toggleButton()?.textContent?.trim()).toBe('Abstimmung öffnen');
  });

  it('toggleVoting_ModeratorVotingOpen_ShowsCloseButton', async () => {
    await render(lanParty({ votingIsOpen: true, participants: [moderator] }));

    expect(toggleButton()?.textContent?.trim()).toBe('Abstimmung schließen');
  });

  it('toggleVoting_NotModerator_HidesButton', async () => {
    await render(
      lanParty({
        participants: [participant('user-me', 'Alice'), participant('u2', 'Bob', true)],
      }),
    );

    expect(toggleButton()).toBeNull();
  });

  it('toggleVoting_Ended_HidesButton', async () => {
    await render(lanParty({ isEnded: true, votingIsOpen: false, participants: [moderator] }));

    expect(toggleButton()).toBeNull();
  });

  it('toggleVoting_Sending_DisablesButton', async () => {
    await render(lanParty({ participants: [moderator] }));
    expect(toggleButton()?.disabled).toBe(false);

    fixture.componentRef.setInput('votingSending', true);
    await fixture.whenStable();

    expect(toggleButton()?.disabled).toBe(true);
  });

  it('toggleVoting_Click_EmitsDirection', async () => {
    const emitted: string[] = [];
    await render(lanParty({ votingIsOpen: false, participants: [moderator] }));
    fixture.componentInstance.toggleVoting.subscribe((direction) => emitted.push(direction));

    toggleButton()?.click();
    fixture.componentRef.setInput(
      'lanParty',
      lanParty({ votingIsOpen: true, participants: [moderator] }),
    );
    await fixture.whenStable();
    toggleButton()?.click();

    expect(emitted).toEqual(['open', 'close']);
  });

  function editButton(): HTMLButtonElement | null {
    return element.querySelector<HTMLButtonElement>('[data-testid="edit"]');
  }

  it.each([true, false])('edit_Moderator_ShowsButton (votingIsOpen: %s)', async (votingIsOpen) => {
    await render(lanParty({ votingIsOpen, participants: [moderator] }));

    expect(editButton()?.textContent).toContain('Bearbeiten');
  });

  it('edit_NotModerator_HidesButton', async () => {
    await render(
      lanParty({
        participants: [participant('user-me', 'Alice'), participant('u2', 'Bob', true)],
      }),
    );

    expect(editButton()).toBeNull();
  });

  it('edit_Ended_HidesButton', async () => {
    await render(lanParty({ isEnded: true, votingIsOpen: false, participants: [moderator] }));

    expect(editButton()).toBeNull();
  });

  it('edit_Click_Emits', async () => {
    let emitted = 0;
    await render(lanParty({ participants: [moderator] }));
    fixture.componentInstance.edit.subscribe(() => emitted++);

    editButton()!.click();

    expect(emitted).toBe(1);
  });
});
