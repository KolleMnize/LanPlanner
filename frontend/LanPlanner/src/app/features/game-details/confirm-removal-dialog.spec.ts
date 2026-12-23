import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { ConfirmRemovalDialog, REMOVAL_TARGET, RemovalTarget } from './confirm-removal-dialog';
import { GameDetailsStore } from './game-details.store';

/** Fake für den Store: merkt sich die Aufrufe und liefert `result`. */
class FakeGameDetailsStore {
  result = true;
  /** Gesetzt: Der Aufruf scheitert mit diesem Fehler. */
  error: Error | null = null;
  /** `true`: Die Antwort bleibt aus, bis `answer()` aufgerufen wird. */
  hold = false;
  readonly calls: string[] = [];
  private release: (() => void) | null = null;

  deleteGame(): Promise<boolean> {
    return this.run('deleteGame');
  }

  removeMode(gameModeId: string): Promise<boolean> {
    return this.run(`removeMode ${gameModeId}`);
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

describe('ConfirmRemovalDialog', () => {
  let fixture: ComponentFixture<ConfirmRemovalDialog>;
  let store: FakeGameDetailsStore;
  let activeModal: FakeActiveModal;
  let element: HTMLElement;

  async function create(target: RemovalTarget): Promise<void> {
    store = new FakeGameDetailsStore();
    activeModal = new FakeActiveModal();
    TestBed.configureTestingModule({
      providers: [
        { provide: GameDetailsStore, useValue: store },
        { provide: NgbActiveModal, useValue: activeModal },
        { provide: REMOVAL_TARGET, useValue: target },
      ],
    });
    fixture = TestBed.createComponent(ConfirmRemovalDialog);
    element = fixture.nativeElement as HTMLElement;
    await fixture.whenStable();
  }

  function button(text: string): HTMLButtonElement {
    return Array.from(element.querySelectorAll('button')).find((b) =>
      b.textContent?.includes(text),
    )!;
  }

  describe.each<{ target: RemovalTarget; question: string; confirm: string; call: string }>([
    {
      target: { kind: 'game', name: 'Catan' },
      question: 'Willst du „Catan“ wirklich löschen?',
      confirm: 'Löschen',
      call: 'deleteGame',
    },
    {
      target: { kind: 'mode', gameModeId: 'm1', name: 'Team' },
      question: 'Willst du den Modus „Team“ wirklich entfernen?',
      confirm: 'Entfernen',
      call: 'removeMode m1',
    },
  ])('$target.kind', ({ target, question, confirm, call }) => {
    beforeEach(() => create(target));

    it('render_Target_AsksWithName', () => {
      expect(element.querySelector('[data-testid="question"]')?.textContent?.trim()).toBe(question);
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
