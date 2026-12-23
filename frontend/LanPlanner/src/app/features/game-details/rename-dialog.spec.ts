import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { Problem } from '../../core/errors/problem-details';
import { GameDetailsStore } from './game-details.store';
import { RENAME_TARGET, RenameDialog, RenameTarget } from './rename-dialog';

/** Fake für den Store: merkt sich Aufrufe und liefert `result`. */
class FakeGameDetailsStore {
  result: Problem | null = null;
  /** `true`: die Antwort bleibt aus, bis `answer()` aufgerufen wird. */
  hold = false;
  readonly calls: unknown[][] = [];
  private release: (() => void) | null = null;

  renameGame(name: string): Promise<Problem | null> {
    return this.record('renameGame', name);
  }

  renameMode(gameModeId: string, name: string): Promise<Problem | null> {
    return this.record('renameMode', gameModeId, name);
  }

  answer(): void {
    this.release?.();
  }

  private record(...call: unknown[]): Promise<Problem | null> {
    this.calls.push(call);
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

const GAME: RenameTarget = { kind: 'game', name: 'Catan' };
const MODE: RenameTarget = { kind: 'mode', gameModeId: 'm1', name: 'Team' };

describe('RenameDialog', () => {
  let fixture: ComponentFixture<RenameDialog>;
  let store: FakeGameDetailsStore;
  let activeModal: FakeActiveModal;
  let element: HTMLElement;

  async function open(target: RenameTarget): Promise<void> {
    store = new FakeGameDetailsStore();
    activeModal = new FakeActiveModal();
    TestBed.configureTestingModule({
      providers: [
        { provide: GameDetailsStore, useValue: store },
        { provide: NgbActiveModal, useValue: activeModal },
        { provide: RENAME_TARGET, useValue: target },
      ],
    });
    fixture = TestBed.createComponent(RenameDialog);
    element = fixture.nativeElement as HTMLElement;
    await fixture.whenStable();
  }

  function nameInput(): HTMLInputElement {
    return element.querySelector('#rename-name')!;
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
    return element.querySelector('#rename-name-error')?.textContent?.trim();
  }

  async function type(value: string): Promise<void> {
    nameInput().value = value;
    nameInput().dispatchEvent(new Event('input'));
    await fixture.whenStable();
  }

  async function submit(): Promise<void> {
    element.querySelector('form')!.dispatchEvent(new Event('submit', { cancelable: true }));
    await fixture.whenStable();
  }

  it.each([
    { target: GAME, title: 'Spiel umbenennen', name: 'Catan' },
    { target: MODE, title: 'Modus umbenennen', name: 'Team' },
  ])('render_Initially_ShowsTitleAndName ($title)', async ({ target, title, name }) => {
    await open(target);

    expect(element.querySelector('h2')?.textContent).toBe(title);
    expect(nameInput().value).toBe(name);
  });

  it.each(['', '   '])('render_EmptyName_DisablesSend ("%s")', async (name) => {
    await open(GAME);
    await type(name);

    expect(sendButton().disabled).toBe(true);
  });

  it.each([
    { target: GAME, max: 100 },
    { target: MODE, max: 50 },
  ])('render_NameLength_LimitsToMax ($target.kind)', async ({ target, max }) => {
    await open(target);

    await type('a'.repeat(max));
    expect(sendButton().disabled).toBe(false);

    // Leerzeichen am Rand zählen nicht mit.
    await type(` ${'a'.repeat(max)} `);
    expect(sendButton().disabled).toBe(false);

    await type('a'.repeat(max + 1));
    expect(sendButton().disabled).toBe(true);
  });

  it.each(['Catan', '  Catan '])('send_Unchanged_ClosesWithoutCall ("%s")', async (name) => {
    await open(GAME);
    await type(name);
    await submit();

    expect(store.calls).toEqual([]);
    expect(activeModal.closeCalls).toBe(1);
  });

  it('send_OnlyCaseChanged_CallsStore', async () => {
    await open(GAME);
    await type('CATAN');
    await submit();

    expect(store.calls).toEqual([['renameGame', 'CATAN']]);
  });

  it('send_Game_RenamesGameTrimmedAndCloses', async () => {
    await open(GAME);
    await type(' Catan 2 ');
    await submit();

    expect(store.calls).toEqual([['renameGame', 'Catan 2']]);
    expect(activeModal.closeCalls).toBe(1);
  });

  it('send_Mode_RenamesModeAndCloses', async () => {
    await open(MODE);
    await type('Duell');
    await submit();

    expect(store.calls).toEqual([['renameMode', 'm1', 'Duell']]);
    expect(activeModal.closeCalls).toBe(1);
  });

  it('send_NameAlreadyTaken_ShowsMessageUntilNextInputAndStaysOpen', async () => {
    await open(GAME);
    store.result = { status: 409, code: 'Game.NameAlreadyTaken', message: 'Name vergeben.' };
    await type('Anno');
    await submit();

    expect(errorText()).toBe('Name vergeben.');
    expect(nameInput().classList).toContain('is-invalid');
    expect(activeModal.closeCalls + activeModal.dismissCalls).toBe(0);

    await type('Anno 2');
    expect(errorText()).toBeUndefined();
  });

  it('send_NotFound_Dismisses', async () => {
    await open(MODE);
    store.result = { status: 404, code: 'Game.ModeNotFound', message: 'Weg.' };
    await type('Duell');
    await submit();

    expect(activeModal.dismissCalls).toBe(1);
  });

  it.each([
    { status: 500, code: 'Game.Unexpected', message: 'Kaputt.' },
    { status: 409, code: 'Game.ConcurrentlyModified', message: 'Geändert.' },
  ])('send_OtherError_StaysOpenWithInputAndWithoutFieldError ($code)', async (problem) => {
    await open(GAME);
    store.result = problem;
    await type('Anno');
    await submit();

    expect(errorText()).toBeUndefined();
    expect(nameInput().value).toBe('Anno');
    expect(sendButton().disabled).toBe(false);
    expect(activeModal.closeCalls + activeModal.dismissCalls).toBe(0);
  });

  it('send_WhileSending_LocksButtonsAndSecondSend', async () => {
    await open(GAME);
    store.hold = true;
    await type('Anno');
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

  it('send_Fails_KeepsFocusOnSend', async () => {
    await open(GAME);
    document.body.appendChild(element);
    store.hold = true;
    store.result = { status: 409, code: 'Game.NameAlreadyTaken', message: 'Name vergeben.' };
    await type('Anno');

    sendButton().focus();
    sendButton().click();
    await fixture.whenStable();
    // Browser nehmen einem gesperrten Knopf den Fokus, jsdom nicht.
    sendButton().blur();
    store.answer();
    await new Promise((resolve) => setTimeout(resolve));
    await fixture.whenStable();

    expect(document.activeElement).toBe(sendButton());
    element.remove();
  });

  it('cancel_Click_DismissesWithoutCall', async () => {
    await open(GAME);
    await type('Anno');
    cancelButton().click();

    expect(activeModal.dismissCalls).toBe(1);
    expect(store.calls).toEqual([]);
  });
});
