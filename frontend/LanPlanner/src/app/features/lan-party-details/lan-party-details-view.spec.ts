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

  const bob = participant('u2', 'Bob');
  const carla = participant('u3', 'Carla', true);

  function byTestId(parent: HTMLElement, testId: string): HTMLButtonElement | null {
    return parent.querySelector<HTMLButtonElement>(`[data-testid="${testId}"]`);
  }

  /** Text des Hinweises, auf den `aria-describedby` des Knopfs zeigt, `null` ohne Hinweis. */
  function hintOf(button: HTMLButtonElement): string | null {
    const id = button.getAttribute('aria-describedby');
    return id === null ? null : (element.querySelector(`#${id}`)?.textContent?.trim() ?? '');
  }

  it('moderators_Moderator_ShowsAppointOrDismissPerRole', async () => {
    await render(lanParty({ participants: [moderator, bob, carla] }));

    expect(byTestId(rowOf('Bob'), 'appoint')?.textContent).toContain('Ernennen');
    expect(byTestId(rowOf('Bob'), 'dismiss')).toBeNull();
    expect(byTestId(rowOf('Carla'), 'dismiss')?.textContent).toContain('Entlassen');
    expect(byTestId(rowOf('Carla'), 'appoint')).toBeNull();
  });

  it('moderators_Click_EmitsUserId', async () => {
    const emitted: string[] = [];
    await render(lanParty({ participants: [moderator, bob, carla] }));
    fixture.componentInstance.appoint.subscribe((userId) => emitted.push(`appoint ${userId}`));
    fixture.componentInstance.dismiss.subscribe((userId) => emitted.push(`dismiss ${userId}`));

    byTestId(rowOf('Bob'), 'appoint')!.click();
    byTestId(rowOf('Carla'), 'dismiss')!.click();

    expect(emitted).toEqual(['appoint u2', 'dismiss u3']);
  });

  it.each([
    {
      situation: 'NotModerator',
      value: lanParty({
        votingIsOpen: false,
        participants: [participant('user-me', 'Alice'), bob, carla],
      }),
    },
    {
      situation: 'Ended',
      value: lanParty({
        isEnded: true,
        votingIsOpen: false,
        participants: [moderator, bob, carla],
      }),
    },
  ])('moderation_$situation_HidesButtonsAndColumn', async ({ value }) => {
    await render(value);

    expect(byTestId(element, 'appoint')).toBeNull();
    expect(byTestId(element, 'dismiss')).toBeNull();
    expect(byTestId(element, 'end')).toBeNull();
    expect(element.querySelectorAll('th')).toHaveLength(2);
  });

  it('dismiss_SingleModerator_IsDisabledWithHint', async () => {
    await render(lanParty({ participants: [moderator, bob] }));

    const button = byTestId(rowOf('Alice'), 'dismiss')!;
    expect(button.disabled).toBe(true);
    expect(hintOf(button)).toBe('Du bist der letzte Moderator.');
    expect(byTestId(rowOf('Bob'), 'appoint')!.disabled).toBe(false);
  });

  it('dismiss_TwoModerators_IsEnabledWithoutHint', async () => {
    await render(lanParty({ participants: [moderator, carla] }));

    const button = byTestId(rowOf('Alice'), 'dismiss')!;
    expect(button.disabled).toBe(false);
    expect(hintOf(button)).toBeNull();
    expect(element.textContent).not.toContain('Du bist der letzte Moderator.');
  });

  describe('focus', () => {
    // Nur Elemente im Dokument können den Fokus haben.
    afterEach(() => element.remove());

    /** Klickt den Knopf wie per Tastatur und liefert danach neue Teilnehmer, wie nach `LanPartyChanged`. */
    async function clickThenUpdate(
      name: string,
      testId: string,
      before: ParticipantDto[],
      after: ParticipantDto[],
    ): Promise<void> {
      await render(lanParty({ participants: before }));
      document.body.appendChild(element);
      const button = byTestId(rowOf(name), testId)!;
      button.focus();
      button.click();
      fixture.componentRef.setInput('lanParty', lanParty({ participants: after }));
      await fixture.whenStable();
    }

    it('appoint_Succeeds_KeepsFocusInParticipantRow', async () => {
      await clickThenUpdate(
        'Bob',
        'appoint',
        [moderator, bob],
        [moderator, { ...bob, isModerator: true }],
      );

      expect(document.activeElement).toBe(byTestId(rowOf('Bob'), 'dismiss'));
    });

    it('dismiss_Succeeds_KeepsFocusInParticipantRow', async () => {
      await clickThenUpdate(
        'Carla',
        'dismiss',
        [moderator, carla],
        [moderator, { ...carla, isModerator: false }],
      );

      expect(document.activeElement).toBe(byTestId(rowOf('Carla'), 'appoint'));
    });

    it('toggleVoting_Succeeds_KeepsFocusOnButton', async () => {
      await render(lanParty({ votingIsOpen: false, participants: [moderator] }));
      document.body.appendChild(element);
      toggleButton()!.focus();
      toggleButton()!.click();
      fixture.componentRef.setInput('votingSending', true);
      await fixture.whenStable();
      // Browser nehmen einem gesperrten Knopf den Fokus, jsdom nicht.
      toggleButton()!.blur();

      fixture.componentRef.setInput('votingSending', false);
      fixture.componentRef.setInput(
        'lanParty',
        lanParty({ votingIsOpen: true, participants: [moderator] }),
      );
      await fixture.whenStable();

      expect(document.activeElement).toBe(toggleButton());
    });

    it('dismiss_Self_FocusesParticipantsHeading', async () => {
      await clickThenUpdate(
        'Alice',
        'dismiss',
        [moderator, carla],
        [{ ...moderator, isModerator: false }, carla],
      );

      expect(document.activeElement?.id).toBe('participants-heading');
    });
  });

  it('moderatorBusyId_Set_DisablesAllModeratorButtons', async () => {
    await render(lanParty({ participants: [moderator, bob, carla] }));

    fixture.componentRef.setInput('moderatorBusyId', 'u2');
    await fixture.whenStable();

    const buttons = Array.from(
      element.querySelectorAll<HTMLButtonElement>(
        '[data-testid="appoint"], [data-testid="dismiss"]',
      ),
    );
    expect(buttons.map((b) => b.disabled)).toEqual([true, true, true]);
  });

  it('end_VotingOpen_IsDisabledWithHint', async () => {
    await render(lanParty({ votingIsOpen: true, participants: [moderator] }));

    const button = byTestId(element, 'end')!;
    expect(button.disabled).toBe(true);
    expect(hintOf(button)).toBe('Schließ zuerst die Abstimmung.');
  });

  it('end_VotingClosed_EmitsWithoutHint', async () => {
    let emitted = 0;
    await render(lanParty({ votingIsOpen: false, participants: [moderator] }));
    fixture.componentInstance.end.subscribe(() => emitted++);

    const button = byTestId(element, 'end')!;
    button.click();

    expect(emitted).toBe(1);
    expect(hintOf(button)).toBeNull();
    expect(element.textContent).not.toContain('Schließ zuerst die Abstimmung.');
  });
});
