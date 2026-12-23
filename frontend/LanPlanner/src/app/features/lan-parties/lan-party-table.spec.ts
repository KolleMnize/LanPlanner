import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { LanPartyListItemDto } from '../../api/models';
import { LanPartyTable } from './lan-party-table';

const participating: LanPartyListItemDto = {
  id: 'id-winter',
  name: 'Winter-LAN',
  isParticipant: true,
  isEnded: false,
  start: '2026-12-24',
  end: '2026-12-26',
  votingIsOpen: true,
};
const foreign: LanPartyListItemDto = {
  id: 'id-sommer',
  name: 'Sommer-LAN',
  isParticipant: false,
  isEnded: false,
  start: null,
  end: null,
  votingIsOpen: null,
};

describe('LanPartyTable', () => {
  let fixture: ComponentFixture<LanPartyTable>;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    fixture = TestBed.createComponent(LanPartyTable);
  });

  async function render(lanParties: LanPartyListItemDto[]): Promise<HTMLElement> {
    fixture.componentRef.setInput('lanParties', lanParties);
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  function text(row: Element, testId: string): string | undefined {
    return row.querySelector(`[data-testid="${testId}"]`)?.textContent?.trim();
  }

  it('render_Participant_ShowsLinkPeriodStatusAndBadge', async () => {
    const compiled = await render([participating]);

    const row = compiled.querySelector('[data-testid="lan-party-row"]')!;
    const link = row.querySelector('a');
    expect(link?.textContent?.trim()).toBe('Winter-LAN');
    expect(link?.getAttribute('href')).toBe('/veranstaltungen/id-winter');
    expect(text(row, 'period')).toBe('24.12.2026 – 26.12.2026');
    expect(text(row, 'status')).toBe('Abstimmung offen');
    expect(row.querySelector('[data-testid="participant-badge"]')).not.toBeNull();
    expect(row.querySelector('[data-testid="join-button"]')).toBeNull();
  });

  it('render_ParticipantVotingClosed_ShowsVotingClosed', async () => {
    const compiled = await render([{ ...participating, votingIsOpen: false }]);

    expect(text(compiled, 'status')).toBe('Abstimmung geschlossen');
  });

  it('render_NotParticipant_ShowsNameDashAndJoinButton', async () => {
    const compiled = await render([foreign]);

    const row = compiled.querySelector('[data-testid="lan-party-row"]')!;
    expect(row.querySelector('a')).toBeNull();
    expect(row.querySelector('td')?.textContent?.trim()).toBe('Sommer-LAN');
    expect(text(row, 'period')).toBe('–');
    expect(text(row, 'status')).toBe('');
    expect(row.querySelector('[data-testid="participant-badge"]')).toBeNull();
    expect(row.querySelector('[data-testid="join-button"]')).not.toBeNull();
  });

  it('render_EndedNotParticipant_GreyedOutWithoutJoinButton', async () => {
    const compiled = await render([{ ...foreign, isEnded: true }]);

    const row = compiled.querySelector('[data-testid="lan-party-row"]')!;
    expect(row.getAttribute('data-ended')).toBe('true');
    expect(row.querySelector('td')?.classList).toContain('text-body-secondary');
    expect(text(row, 'status')).toBe('beendet');
    expect(row.querySelector('[data-testid="join-button"]')).toBeNull();
  });

  it('render_EndedParticipant_GreyedOutKeepsLink', async () => {
    const compiled = await render([{ ...participating, isEnded: true }]);

    const row = compiled.querySelector('[data-testid="lan-party-row"]')!;
    expect(row.getAttribute('data-ended')).toBe('true');
    expect(row.querySelector('a')?.getAttribute('href')).toBe('/veranstaltungen/id-winter');
    expect(text(row, 'status')).toBe('beendet');
  });

  it('render_NotEnded_NotGreyedOut', async () => {
    const compiled = await render([participating]);

    const row = compiled.querySelector('[data-testid="lan-party-row"]')!;
    expect(row.getAttribute('data-ended')).toBeNull();
    expect(row.querySelector('td')?.classList).not.toContain('text-body-secondary');
  });

  it('render_SeveralLanParties_KeepsGivenOrder', async () => {
    const compiled = await render([foreign, participating]);

    const names = Array.from(compiled.querySelectorAll('[data-testid="lan-party-row"]')).map(
      (row) => row.querySelector('td')?.textContent?.trim(),
    );
    expect(names).toEqual(['Sommer-LAN', 'Winter-LAN']);
  });

  it('render_Joining_DisablesJoinButtons', async () => {
    const compiled = await render([foreign, { ...foreign, id: 'id-herbst', name: 'Herbst-LAN' }]);
    const disabled = () =>
      Array.from(
        compiled.querySelectorAll<HTMLButtonElement>('[data-testid="join-button"]'),
        (button) => button.disabled,
      );
    expect(disabled()).toEqual([false, false]);

    fixture.componentRef.setInput('joiningId', 'id-sommer');
    await fixture.whenStable();

    expect(disabled()).toEqual([true, true]);
  });

  it('joinButton_Click_EmitsId', async () => {
    const compiled = await render([foreign]);
    const emitted: string[] = [];
    fixture.componentInstance.join.subscribe((id) => emitted.push(id));

    compiled.querySelector<HTMLButtonElement>('[data-testid="join-button"]')!.click();

    expect(emitted).toEqual(['id-sommer']);
  });
});
