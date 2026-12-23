import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import {
  ConfirmModerationDialog,
  MODERATION_TARGET,
  ModerationTarget,
} from './confirm-moderation-dialog';
import { LanPartyDetailsStore } from './lan-party-details.store';

/** Fake für den Store: merkt sich die Aufrufe und liefert `result`. */
class FakeLanPartyDetailsStore {
  result = true;
  /** Gesetzt: Der Aufruf scheitert mit diesem Fehler. */
  error: Error | null = null;
  /** `true`: Die Antwort bleibt aus, bis `answer()` aufgerufen wird. */
  hold = false;
  readonly calls: string[] = [];
  private release: (() => void) | null = null;

  endLanParty(): Promise<boolean> {
    return this.run('endLanParty');
  }

  dismissModerator(userId: string): Promise<boolean> {
    return this.run(`dismissModerator ${userId}`);
  }

  answer(): void {
    this.release?.();
  }

  private run(call: string): Promise<boolean> {
    this.calls.push(call);
    if (this.error) {
      return Promise.reject(this.error);
    }
    if (!this.hold) {
      return Promise.resolve(this.result);
    }
    return new Promise((resolve) => (this.release = () => resolve(this.result)));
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

describe('ConfirmModerationDialog', () => {
  let fixture: ComponentFixture<ConfirmModerationDialog>;
  let store: FakeLanPartyDetailsStore;
  let activeModal: FakeActiveModal;
  let element: HTMLElement;

  async function create(target: ModerationTarget): Promise<void> {
    store = new FakeLanPartyDetailsStore();
    activeModal = new FakeActiveModal();
    TestBed.configureTestingModule({
      providers: [
        { provide: LanPartyDetailsStore, useValue: store },
        { provide: NgbActiveModal, useValue: activeModal },
        { provide: MODERATION_TARGET, useValue: target },
      ],
    });
    fixture = TestBed.createComponent(ConfirmModerationDialog);
    element = fixture.nativeElement as HTMLElement;
    await fixture.whenStable();
  }

  function button(text: string): HTMLButtonElement {
    return Array.from(element.querySelectorAll('button')).find((b) =>
      b.textContent?.includes(text),
    )!;
  }

  describe.each<{ target: ModerationTarget; question: string; confirm: string; call: string }>([
    {
      target: { kind: 'end', name: 'Winter-LAN' },
      question: 'Willst du „Winter-LAN“ wirklich beenden? Das lässt sich nicht rückgängig machen.',
      confirm: 'Beenden',
      call: 'endLanParty',
    },
    {
      target: { kind: 'dismissSelf', userId: 'user-me' },
      question:
        'Willst du dich wirklich als Moderator entlassen? Nur ein anderer Moderator kann dich wieder ernennen.',
      confirm: 'Entlassen',
      call: 'dismissModerator user-me',
    },
  ])('$target.kind', ({ target, question, confirm, call }) => {
    beforeEach(() => create(target));

    it('render_Target_AsksQuestion', () => {
      expect(
        element.querySelector('[data-testid="question"]')?.textContent?.replace(/\s+/g, ' ').trim(),
      ).toBe(question);
    });

    it('cancel_Click_DismissesWithoutCall', () => {
      button('Abbrechen').click();

      expect(activeModal.dismissCalls).toBe(1);
      expect(store.calls).toEqual([]);
    });

    it('confirm_Success_CallsStoreAndCloses', async () => {
      button(confirm).click();
      await fixture.whenStable();

      expect(store.calls).toEqual([call]);
      expect(activeModal.closeCalls).toBe(1);
      expect(activeModal.dismissCalls).toBe(0);
    });

    it('confirm_Failed_Dismisses', async () => {
      store.result = false;

      button(confirm).click();
      await fixture.whenStable();

      expect(activeModal.closeCalls).toBe(0);
      expect(activeModal.dismissCalls).toBe(1);
    });

    it('confirm_WhileSending_DisablesAllButtons', async () => {
      store.hold = true;

      button(confirm).click();
      await fixture.whenStable();

      const buttons = Array.from(element.querySelectorAll('button'));
      expect(buttons.map((b) => b.disabled)).toEqual([true, true, true]);
      store.answer();
      await fixture.whenStable();
      expect(fixture.componentInstance.sending()).toBe(false);
    });

    it('confirm_StoreThrows_UnlocksButtons', async () => {
      store.error = new Error('Kaputt.');
      // Direkt aufrufen statt klicken, damit der Fehler hier ankommt und nicht als unbehandelt gilt.
      const dialog = fixture.componentInstance as unknown as { confirm(): Promise<void> };

      await expect(dialog.confirm()).rejects.toThrow('Kaputt.');
      await fixture.whenStable();

      const buttons = Array.from(element.querySelectorAll('button'));
      expect(buttons.map((b) => b.disabled)).toEqual([false, false, false]);
    });
  });
});
