import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { Problem } from '../../core/errors/problem-details';
import { CreateLanPartyDialog } from './create-lan-party-dialog';
import { LanPartiesStore } from './lan-parties.store';

/** Fake für den Store: merkt sich Aufrufe und liefert `result`. */
class FakeLanPartiesStore {
  result: { lanPartyId: string } | Problem = { lanPartyId: 'l1' };
  /** `true`: die Antwort bleibt aus, bis `answer()` aufgerufen wird. */
  hold = false;
  readonly calls: { name: string; start: string; end: string }[] = [];
  private release: (() => void) | null = null;

  createLanParty(
    name: string,
    start: string,
    end: string,
  ): Promise<{ lanPartyId: string } | Problem> {
    this.calls.push({ name, start, end });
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

describe('CreateLanPartyDialog', () => {
  let fixture: ComponentFixture<CreateLanPartyDialog>;
  let store: FakeLanPartiesStore;
  let activeModal: FakeActiveModal;
  let element: HTMLElement;

  beforeEach(async () => {
    store = new FakeLanPartiesStore();
    activeModal = new FakeActiveModal();
    await TestBed.configureTestingModule({
      imports: [CreateLanPartyDialog],
      providers: [
        { provide: LanPartiesStore, useValue: store },
        { provide: NgbActiveModal, useValue: activeModal },
      ],
    }).compileComponents();
    fixture = TestBed.createComponent(CreateLanPartyDialog);
    element = fixture.nativeElement as HTMLElement;
    await fixture.whenStable();
  });

  function input(id: 'name' | 'start' | 'end'): HTMLInputElement {
    return element.querySelector(`#create-lan-party-${id}`)!;
  }

  function sendButton(): HTMLButtonElement {
    return element.querySelector('button[type="submit"]')!;
  }

  function cancelButton(): HTMLButtonElement {
    return Array.from(element.querySelectorAll('button')).find((b) =>
      b.textContent?.includes('Abbrechen'),
    )!;
  }

  async function type(target: HTMLInputElement, value: string): Promise<void> {
    target.value = value;
    target.dispatchEvent(new Event('input'));
    await fixture.whenStable();
  }

  async function fillAll(name = 'Winter-LAN'): Promise<void> {
    await type(input('name'), name);
    await type(input('start'), '2026-12-24');
    await type(input('end'), '2026-12-26');
  }

  async function submit(): Promise<void> {
    element.querySelector('form')!.dispatchEvent(new Event('submit', { cancelable: true }));
    await fixture.whenStable();
  }

  it('render_Initially_AllFieldsEmptyAndSendDisabled', () => {
    expect(input('name').value).toBe('');
    expect(input('start').value).toBe('');
    expect(input('end').value).toBe('');
    expect(sendButton().disabled).toBe(true);
  });

  it('render_StartMissing_DisablesSend', async () => {
    await type(input('name'), 'Winter-LAN');
    await type(input('end'), '2026-12-26');

    expect(sendButton().disabled).toBe(true);
  });

  it('render_EndMissing_DisablesSend', async () => {
    await type(input('name'), 'Winter-LAN');
    await type(input('start'), '2026-12-24');

    expect(sendButton().disabled).toBe(true);
  });

  it('render_AllFilled_EnablesSend', async () => {
    await fillAll();

    expect(sendButton().disabled).toBe(false);
  });

  it('render_NameWith101Chars_DisablesSend', async () => {
    await fillAll('a'.repeat(101));

    expect(sendButton().disabled).toBe(true);
  });

  it('render_NameWith100Chars_EnablesSend', async () => {
    await fillAll('a'.repeat(100));

    expect(sendButton().disabled).toBe(false);
  });

  it('send_Success_CreatesAndCloses', async () => {
    await fillAll();

    await submit();

    expect(store.calls).toEqual([{ name: 'Winter-LAN', start: '2026-12-24', end: '2026-12-26' }]);
    expect(activeModal.closeCalls).toBe(1);
  });

  it('send_NameTooLong_ShowsMessageAtNameAndStaysOpen', async () => {
    store.result = { status: 400, code: 'LanParty.NameTooLong', message: 'Zu lang.' };
    await fillAll();

    await submit();

    expect(element.querySelector('#create-lan-party-name-error')?.textContent).toContain(
      'Zu lang.',
    );
    expect(input('name').classList).toContain('is-invalid');
    expect(element.querySelector('#create-lan-party-end-error')).toBeNull();
    expect(activeModal.closeCalls).toBe(0);
  });

  it('send_EndBeforeStart_ShowsMessageAtEnd', async () => {
    store.result = { status: 400, code: 'LanParty.EndBeforeStart', message: 'Ende vor Start.' };
    await fillAll();

    await submit();

    expect(element.querySelector('#create-lan-party-end-error')?.textContent).toContain(
      'Ende vor Start.',
    );
    expect(input('end').classList).toContain('is-invalid');
    expect(element.querySelector('#create-lan-party-name-error')).toBeNull();
    expect(activeModal.closeCalls).toBe(0);
  });

  it('send_ServerError_ShowsNothingAtFieldAndStaysOpen', async () => {
    store.result = { status: 500, code: null, message: 'Kaputt.' };
    await fillAll();

    await submit();

    expect(element.querySelector('.invalid-feedback')).toBeNull();
    expect(activeModal.closeCalls).toBe(0);
  });

  it('send_AfterEndError_ClearsOldErrorBeforeNextResult', async () => {
    store.result = { status: 400, code: 'LanParty.EndBeforeStart', message: 'Ende vor Start.' };
    await fillAll();
    await submit();

    store.result = { status: 400, code: 'LanParty.NameTooLong', message: 'Zu lang.' };
    await submit();

    expect(element.querySelector('#create-lan-party-end-error')).toBeNull();
    expect(element.querySelector('#create-lan-party-name-error')?.textContent).toContain(
      'Zu lang.',
    );
  });

  it('cancel_Click_DismissesWithoutCall', async () => {
    await fillAll();

    cancelButton().click();

    expect(activeModal.dismissCalls).toBe(1);
    expect(store.calls).toEqual([]);
  });

  it('send_WhileSending_DisablesSendCancelAndClose', async () => {
    store.hold = true;
    await fillAll();

    await submit();

    expect(fixture.componentInstance.sending()).toBe(true);
    expect(sendButton().disabled).toBe(true);
    expect(cancelButton().disabled).toBe(true);
    expect(element.querySelector<HTMLButtonElement>('.btn-close')!.disabled).toBe(true);
    store.answer();
    await fixture.whenStable();
    expect(fixture.componentInstance.sending()).toBe(false);
  });
});
