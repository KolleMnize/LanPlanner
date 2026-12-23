import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { Problem } from '../../core/errors/problem-details';
import {
  ChangeMaxPlayersDialog,
  FALLBACK_MAX_PLAYERS_ERROR_TEXT,
  MAX_PLAYERS_TARGET,
} from './change-max-players-dialog';
import { GameDetailsStore } from './game-details.store';

/** Fake für den Store: merkt sich Aufrufe und liefert `result`. */
class FakeGameDetailsStore {
  result: Problem | null = null;
  /** `true`: die Antwort bleibt aus, bis `answer()` aufgerufen wird. */
  hold = false;
  readonly calls: { gameModeId: string; maxPlayers: number }[] = [];
  private release: (() => void) | null = null;

  changeMaxPlayers(gameModeId: string, maxPlayers: number): Promise<Problem | null> {
    this.calls.push({ gameModeId, maxPlayers });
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

describe('ChangeMaxPlayersDialog', () => {
  let fixture: ComponentFixture<ChangeMaxPlayersDialog>;
  let store: FakeGameDetailsStore;
  let activeModal: FakeActiveModal;
  let element: HTMLElement;

  beforeEach(async () => {
    store = new FakeGameDetailsStore();
    activeModal = new FakeActiveModal();
    TestBed.configureTestingModule({
      providers: [
        { provide: GameDetailsStore, useValue: store },
        { provide: NgbActiveModal, useValue: activeModal },
        {
          provide: MAX_PLAYERS_TARGET,
          useValue: { gameModeId: 'm1', modeName: 'Team', maxPlayers: 4 },
        },
      ],
    });
    fixture = TestBed.createComponent(ChangeMaxPlayersDialog);
    element = fixture.nativeElement as HTMLElement;
    await fixture.whenStable();
  });

  function input(): HTMLInputElement {
    return element.querySelector('#change-max-players')!;
  }

  function sendButton(): HTMLButtonElement {
    return element.querySelector('button[type="submit"]')!;
  }

  function cancelButton(): HTMLButtonElement {
    return Array.from(element.querySelectorAll('button')).find((b) =>
      b.textContent?.includes('Abbrechen'),
    )!;
  }

  function errorText(): string | undefined {
    return element.querySelector('#change-max-players-error')?.textContent?.trim();
  }

  async function type(value: string): Promise<void> {
    input().value = value;
    input().dispatchEvent(new Event('input'));
    await fixture.whenStable();
  }

  async function submit(): Promise<void> {
    element.querySelector('form')!.dispatchEvent(new Event('submit', { cancelable: true }));
    await fixture.whenStable();
  }

  it('render_Initially_ShowsCurrentValueAndMode', () => {
    expect(input().value).toBe('4');
    expect(element.querySelector('#change-max-players-hint')?.textContent).toContain('„Team“');
  });

  it.each(['', '1.5', '0'])('render_InvalidValue_DisablesSend ("%s")', async (value) => {
    await type(value);

    expect(sendButton().disabled).toBe(true);
  });

  it('send_Unchanged_ClosesWithoutCall', async () => {
    await submit();

    expect(store.calls).toEqual([]);
    expect(activeModal.closeCalls).toBe(1);
  });

  it('send_Success_ChangesModeAndCloses', async () => {
    await type('8');
    await submit();

    expect(store.calls).toEqual([{ gameModeId: 'm1', maxPlayers: 8 }]);
    expect(activeModal.closeCalls).toBe(1);
  });

  it('send_ModeMaxPlayersUnchanged_ShowsMessageUntilNextInputAndStaysOpen', async () => {
    store.result = { status: 409, code: 'Game.ModeMaxPlayersUnchanged', message: 'Gleich.' };
    await type('8');
    await submit();

    expect(errorText()).toBe('Gleich.');
    expect(input().classList).toContain('is-invalid');
    expect(activeModal.closeCalls + activeModal.dismissCalls).toBe(0);

    await type('9');
    expect(errorText()).toBeUndefined();
  });

  it('send_DomainErrorWithoutText_ShowsFallbackText', async () => {
    store.result = { status: 400, code: null, message: null };
    await type('99999999999');
    await submit();

    expect(errorText()).toBe(FALLBACK_MAX_PLAYERS_ERROR_TEXT);
  });

  it('send_NotFound_Dismisses', async () => {
    store.result = { status: 404, code: 'Game.ModeNotFound', message: 'Weg.' };
    await type('8');
    await submit();

    expect(activeModal.dismissCalls).toBe(1);
  });

  it.each([
    { status: 500, code: 'Game.Unexpected', message: 'Kaputt.' },
    { status: 409, code: 'Game.ConcurrentlyModified', message: 'Geändert.' },
  ])('send_OtherError_StaysOpenWithInputAndWithoutFieldError ($code)', async (problem) => {
    store.result = problem;
    await type('8');
    await submit();

    expect(errorText()).toBeUndefined();
    expect(input().value).toBe('8');
    expect(sendButton().disabled).toBe(false);
    expect(activeModal.closeCalls + activeModal.dismissCalls).toBe(0);
  });

  it('send_WhileSending_LocksButtonsAndSecondSend', async () => {
    store.hold = true;
    await type('8');
    await submit();
    await submit();

    expect(store.calls).toHaveLength(1);
    expect(fixture.componentInstance.sending()).toBe(true);
    expect(sendButton().disabled).toBe(true);
    expect(cancelButton().disabled).toBe(true);
    expect(element.querySelector<HTMLButtonElement>('.btn-close')!.disabled).toBe(true);
    store.answer();
    await fixture.whenStable();
  });

  it('cancel_Click_DismissesWithoutCall', async () => {
    await type('8');
    cancelButton().click();

    expect(activeModal.dismissCalls).toBe(1);
    expect(store.calls).toEqual([]);
  });
});
