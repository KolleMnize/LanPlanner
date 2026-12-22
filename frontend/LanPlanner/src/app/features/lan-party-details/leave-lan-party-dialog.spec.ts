import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { LanPartyDetailsState, LanPartyDetailsStore } from './lan-party-details.store';
import { LeaveLanPartyDialog } from './leave-lan-party-dialog';

/** Fake für den Store: zählt `leave`-Aufrufe und liefert `result`. */
class FakeLanPartyDetailsStore {
  readonly state = signal<LanPartyDetailsState>({
    kind: 'ready',
    lanParty: {
      id: 'lp1',
      name: 'Winter-LAN',
      start: '2026-12-24',
      end: '2026-12-26',
      isEnded: false,
      votingIsOpen: true,
      participants: [],
      proposedGameModeIds: [],
    },
  });
  result = true;
  /** Gesetzt: `leave` scheitert mit diesem Fehler. */
  error: Error | null = null;
  /** `true`: die Antwort bleibt aus, bis `answer()` aufgerufen wird. */
  hold = false;
  leaveCalls = 0;
  private release: (() => void) | null = null;

  leave(): Promise<boolean> {
    this.leaveCalls++;
    if (this.error) {
      return Promise.reject(this.error);
    }
    if (!this.hold) {
      return Promise.resolve(this.result);
    }
    return new Promise((resolve) => (this.release = () => resolve(this.result)));
  }

  answer(): void {
    this.release?.();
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

describe('LeaveLanPartyDialog', () => {
  let fixture: ComponentFixture<LeaveLanPartyDialog>;
  let store: FakeLanPartyDetailsStore;
  let activeModal: FakeActiveModal;
  let element: HTMLElement;

  beforeEach(async () => {
    store = new FakeLanPartyDetailsStore();
    activeModal = new FakeActiveModal();
    await TestBed.configureTestingModule({
      imports: [LeaveLanPartyDialog],
      providers: [
        { provide: LanPartyDetailsStore, useValue: store },
        { provide: NgbActiveModal, useValue: activeModal },
      ],
    }).compileComponents();
    fixture = TestBed.createComponent(LeaveLanPartyDialog);
    element = fixture.nativeElement as HTMLElement;
    await fixture.whenStable();
  });

  function button(text: string): HTMLButtonElement {
    return Array.from(element.querySelectorAll('button')).find((b) =>
      b.textContent?.includes(text),
    )!;
  }

  it('render_Ready_AsksWithLanPartyName', () => {
    expect(element.querySelector('[data-testid="question"]')?.textContent).toContain(
      '„Winter-LAN“',
    );
  });

  it('cancel_Click_DismissesWithoutCall', () => {
    button('Abbrechen').click();

    expect(activeModal.dismissCalls).toBe(1);
    expect(store.leaveCalls).toBe(0);
  });

  it('leave_Success_CallsLeaveAndCloses', async () => {
    button('Verlassen').click();
    await fixture.whenStable();

    expect(store.leaveCalls).toBe(1);
    expect(activeModal.closeCalls).toBe(1);
    expect(activeModal.dismissCalls).toBe(0);
  });

  it('leave_Failed_Dismisses', async () => {
    store.result = false;

    button('Verlassen').click();
    await fixture.whenStable();

    expect(activeModal.closeCalls).toBe(0);
    expect(activeModal.dismissCalls).toBe(1);
  });

  it('leave_WhileSending_DisablesAllButtons', async () => {
    store.hold = true;

    button('Verlassen').click();
    await fixture.whenStable();

    expect(fixture.componentInstance.sending()).toBe(true);
    expect(button('Verlassen').disabled).toBe(true);
    expect(button('Abbrechen').disabled).toBe(true);
    expect(element.querySelector<HTMLButtonElement>('.btn-close')!.disabled).toBe(true);
    store.answer();
    await fixture.whenStable();
    expect(fixture.componentInstance.sending()).toBe(false);
  });

  it('render_NotReady_DisablesLeaveAndAsksWithoutName', async () => {
    store.state.set({ kind: 'loading' });
    await fixture.whenStable();

    expect(button('Verlassen').disabled).toBe(true);
    expect(element.querySelector('[data-testid="question"]')?.textContent?.trim()).toBe(
      'Willst du die Veranstaltung wirklich verlassen?',
    );
  });

  it('leave_StoreThrows_UnlocksButtons', async () => {
    store.error = new Error('leave vor load aufgerufen.');
    // Direkt aufrufen statt klicken, damit der Fehler hier ankommt und nicht als unbehandelt gilt.
    const dialog = fixture.componentInstance as unknown as { leave(): Promise<void> };

    await expect(dialog.leave()).rejects.toThrow('leave vor load aufgerufen.');
    await fixture.whenStable();

    expect(fixture.componentInstance.sending()).toBe(false);
    expect(button('Verlassen').disabled).toBe(false);
    expect(button('Abbrechen').disabled).toBe(false);
  });
});
