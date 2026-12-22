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
});
