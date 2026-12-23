import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { LanPartyDto } from '../../api/models';
import { Problem } from '../../core/errors/problem-details';
import { EDIT_LAN_PARTY_TARGET, EditLanPartyDialog } from './edit-lan-party-dialog';
import { LanPartyDetailsState, LanPartyDetailsStore } from './lan-party-details.store';

const LAN_PARTY: LanPartyDto = {
  id: 'lp1',
  name: 'Winter-LAN',
  start: '2026-12-24',
  end: '2026-12-26',
  isEnded: false,
  votingIsOpen: true,
  participants: [{ userId: 'user-me', name: 'Alice', isModerator: true }],
  proposedGameModeIds: [],
};

/** Fake für den Store: merkt sich Aufrufe und liefert `result`. */
class FakeLanPartyDetailsStore {
  readonly state = signal<LanPartyDetailsState>({ kind: 'ready', lanParty: LAN_PARTY });
  result: Problem | null = null;
  /** `true`: die Antwort bleibt aus, bis `answer()` aufgerufen wird. */
  hold = false;
  readonly calls: { name: string; start: string; end: string }[] = [];
  private release: (() => void) | null = null;

  changeDetails(name: string, start: string, end: string): Promise<Problem | null> {
    this.calls.push({ name, start, end });
    if (!this.hold) {
      return Promise.resolve(this.result);
    }
    return new Promise((resolve) => (this.release = () => resolve(this.result)));
  }

  answer(): void {
    this.release?.();
  }

  /** Spielt ein Neuladen mit geänderten Daten. */
  reload(overrides: Partial<LanPartyDto>): void {
    this.state.set({ kind: 'ready', lanParty: { ...LAN_PARTY, ...overrides } });
  }
}

class FakeActiveModal {
  closeCalls = 0;
  dismissCalls = 0;
  close(): void {
    this.closeCalls++;
  }
  dismiss(): void {
    this.dismissCalls++;
  }
}

describe('EditLanPartyDialog', () => {
  let fixture: ComponentFixture<EditLanPartyDialog>;
  let store: FakeLanPartyDetailsStore;
  let activeModal: FakeActiveModal;
  let element: HTMLElement;

  beforeEach(async () => {
    store = new FakeLanPartyDetailsStore();
    activeModal = new FakeActiveModal();
    TestBed.configureTestingModule({
      providers: [
        { provide: LanPartyDetailsStore, useValue: store },
        { provide: NgbActiveModal, useValue: activeModal },
        {
          provide: EDIT_LAN_PARTY_TARGET,
          useValue: { name: 'Winter-LAN', start: '2026-12-24', end: '2026-12-26' },
        },
      ],
    });
    fixture = TestBed.createComponent(EditLanPartyDialog);
    element = fixture.nativeElement as HTMLElement;
    await fixture.whenStable();
  });

  function input(id: 'name' | 'start' | 'end'): HTMLInputElement {
    return element.querySelector(`#edit-lan-party-${id}`)!;
  }

  function errorText(id: 'name' | 'end'): string | undefined {
    return element.querySelector(`#edit-lan-party-${id}-error`)?.textContent?.trim();
  }

  function hint(): string | undefined {
    return element
      .querySelector('[role="status"] [data-testid="changed-hint"]')
      ?.textContent?.replace(/\s+/g, ' ')
      .trim();
  }

  function sendButton(): HTMLButtonElement {
    return element.querySelector('button[type="submit"]')!;
  }

  function cancelButton(): HTMLButtonElement {
    return Array.from(element.querySelectorAll('button')).find((b) =>
      b.textContent?.includes('Abbrechen'),
    )!;
  }

  async function type(id: 'name' | 'start' | 'end', value: string): Promise<void> {
    input(id).value = value;
    input(id).dispatchEvent(new Event('input'));
    await fixture.whenStable();
  }

  async function submit(): Promise<void> {
    element.querySelector('form')!.dispatchEvent(new Event('submit', { cancelable: true }));
    await fixture.whenStable();
  }

  it('render_Initially_ShowsCurrentValuesWithoutHint', () => {
    expect(input('name').value).toBe('Winter-LAN');
    expect(input('start').value).toBe('2026-12-24');
    expect(input('end').value).toBe('2026-12-26');
    expect(hint()).toBeUndefined();
  });

  it.each([
    { id: 'name', value: '' },
    { id: 'name', value: '   ' },
    { id: 'name', value: 'a'.repeat(101) },
    { id: 'start', value: '' },
    { id: 'end', value: '' },
  ] as const)('render_InvalidInput_DisablesSend ($id "$value")', async ({ id, value }) => {
    await type(id, value);

    expect(sendButton().disabled).toBe(true);
  });

  it('render_NameWith100CharsAndSpaces_EnablesSend', async () => {
    await type('name', ` ${'a'.repeat(100)} `);

    expect(sendButton().disabled).toBe(false);
  });

  it.each(['Winter-LAN', '  Winter-LAN '])(
    'send_Unchanged_ClosesWithoutCall ("%s")',
    async (name) => {
      await type('name', name);
      await submit();

      expect(store.calls).toEqual([]);
      expect(activeModal.closeCalls).toBe(1);
    },
  );

  it.each([
    { id: 'name', value: ' Neu ', expected: { name: 'Neu' } },
    { id: 'start', value: '2026-12-23', expected: { start: '2026-12-23' } },
    { id: 'end', value: '2026-12-27', expected: { end: '2026-12-27' } },
  ] as const)(
    'send_OneFieldChanged_SendsAllValuesAndCloses ($id)',
    async ({ id, value, expected }) => {
      await type(id, value);
      await submit();

      expect(store.calls).toEqual([
        { name: 'Winter-LAN', start: '2026-12-24', end: '2026-12-26', ...expected },
      ]);
      expect(activeModal.closeCalls).toBe(1);
    },
  );

  it('send_EndBeforeStart_ShowsMessageAtEndUntilNextInput', async () => {
    store.result = { status: 400, code: 'LanParty.EndBeforeStart', message: 'Ende vor Start.' };
    await type('end', '2026-12-20');
    await submit();

    expect(errorText('end')).toBe('Ende vor Start.');
    expect(input('end').classList).toContain('is-invalid');
    expect(errorText('name')).toBeUndefined();
    expect(activeModal.closeCalls + activeModal.dismissCalls).toBe(0);

    await type('start', '2026-12-19');
    expect(errorText('end')).toBeUndefined();
  });

  it('send_NameTooLong_ShowsMessageAtNameUntilNextInput', async () => {
    store.result = { status: 400, code: 'LanParty.NameTooLong', message: 'Zu lang.' };
    await type('name', 'Neu');
    await submit();

    expect(errorText('name')).toBe('Zu lang.');
    expect(input('name').classList).toContain('is-invalid');
    expect(errorText('end')).toBeUndefined();
    expect(activeModal.closeCalls + activeModal.dismissCalls).toBe(0);

    await type('name', 'Neuer');
    expect(errorText('name')).toBeUndefined();
  });

  it.each([
    { status: 409, code: 'LanParty.Ended', message: 'Beendet.' },
    { status: 403, code: 'LanParty.NotAModerator', message: 'Kein Moderator.' },
    { status: 404, code: 'LanParty.NotFound', message: 'Weg.' },
  ])('send_EditingOver_Dismisses ($code)', async (problem) => {
    store.result = problem;
    await type('name', 'Neu');
    await submit();

    expect(activeModal.dismissCalls).toBe(1);
  });

  it.each([
    { status: 500, code: 'LanParty.Unexpected', message: 'Kaputt.' },
    { status: 409, code: 'LanParty.ConcurrentlyModified', message: 'Geändert.' },
  ])('send_OtherError_StaysOpenWithInputAndWithoutFieldError ($code)', async (problem) => {
    store.result = problem;
    await type('name', 'Neu');
    await submit();

    expect(element.querySelector('.invalid-feedback')).toBeNull();
    expect(input('name').value).toBe('Neu');
    expect(sendButton().disabled).toBe(false);
    expect(activeModal.closeCalls + activeModal.dismissCalls).toBe(0);
  });

  it.each([
    { change: { name: 'Neujahrs-LAN' }, text: 'Neujahrs-LAN, 24.12.2026 – 26.12.2026.' },
    { change: { start: '2026-12-23' }, text: 'Winter-LAN, 23.12.2026 – 26.12.2026.' },
    { change: { end: '2026-12-27' }, text: 'Winter-LAN, 24.12.2026 – 27.12.2026.' },
  ])('reload_DetailsChanged_ShowsHintAndKeepsInput ($text)', async ({ change, text }) => {
    await type('name', 'Meine Eingabe');
    store.reload(change);
    await fixture.whenStable();

    expect(hint()).toContain(`Zwischenzeitlich geändert. Gespeichert ist jetzt: ${text}`);
    expect(input('name').value).toBe('Meine Eingabe');
    expect(input('start').value).toBe('2026-12-24');
    expect(input('end').value).toBe('2026-12-26');
    expect(sendButton().disabled).toBe(false);
  });

  it('reload_InputUnchanged_ShowsOverwriteWarningOnlyAfterInputChanges', async () => {
    const warning = 'Mit „Speichern“ überschreibst du das.';
    store.reload({ end: '2026-12-27' });
    await fixture.whenStable();
    expect(hint()).toBe(
      'Zwischenzeitlich geändert. Gespeichert ist jetzt: Winter-LAN, 24.12.2026 – 27.12.2026.',
    );

    await type('name', 'Neu');
    expect(hint()).toContain(warning);

    // Leerzeichen am Rand zählen nicht als Änderung.
    await type('name', ' Winter-LAN ');
    expect(hint()).not.toContain(warning);
  });

  it('reload_BackToInitialValues_HidesHint', async () => {
    store.reload({ name: 'Neujahrs-LAN' });
    await fixture.whenStable();
    expect(hint()).toBeDefined();

    store.reload({});
    await fixture.whenStable();
    expect(hint()).toBeUndefined();
  });

  it('reload_OnlyParticipantsAndVotingChanged_ShowsNoHint', async () => {
    store.reload({ participants: [], votingIsOpen: false });
    await fixture.whenStable();

    expect(hint()).toBeUndefined();
  });

  it('send_OwnChangeArrivesBeforeResponse_NeverShowsHint', async () => {
    store.hold = true;
    await type('name', 'Neu');
    await submit();

    store.reload({ name: 'Neu' });
    await fixture.whenStable();
    expect(hint()).toBeUndefined();

    // Auch während der Dialog nach Erfolg ausblendet, darf der Hinweis nicht aufblitzen.
    store.answer();
    // `whenStable()` allein kehrt zurück, bevor die Antwort verarbeitet und neu gezeichnet ist.
    await new Promise((resolve) => setTimeout(resolve));
    await fixture.whenStable();
    expect(activeModal.closeCalls).toBe(1);
    expect(hint()).toBeUndefined();
  });

  it('send_WhileSending_LocksButtonsAndSecondSend', async () => {
    store.hold = true;
    store.result = { status: 500, code: null, message: 'Kaputt.' };
    await type('name', 'Neu');
    await submit();
    await submit();

    expect(store.calls).toHaveLength(1);
    expect(fixture.componentInstance.sending()).toBe(true);
    expect(sendButton().disabled).toBe(true);
    expect(cancelButton().disabled).toBe(true);
    expect(element.querySelector<HTMLButtonElement>('.btn-close')!.disabled).toBe(true);

    store.answer();
    await fixture.whenStable();
    expect(fixture.componentInstance.sending()).toBe(false);
  });

  it('cancel_Click_DismissesWithoutCall', async () => {
    await type('name', 'Neu');
    cancelButton().click();

    expect(activeModal.dismissCalls).toBe(1);
    expect(store.calls).toEqual([]);
  });
});
