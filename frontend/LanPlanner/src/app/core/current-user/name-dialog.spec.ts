import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { Problem } from '../errors/problem-details';
import { CurrentUserService } from './current-user.service';
import { NameDialog } from './name-dialog';

/** Fake für den Service: merkt sich Aufrufe und liefert `result`. */
class FakeCurrentUserService {
  result: Problem | null = null;
  readonly calls: string[] = [];

  register(name: string): Promise<Problem | null> {
    this.calls.push(name);
    return Promise.resolve(this.result);
  }
}

class FakeActiveModal {
  closeCalls = 0;
  close(): void {
    this.closeCalls++;
  }
}

describe('NameDialog', () => {
  let fixture: ComponentFixture<NameDialog>;
  let currentUser: FakeCurrentUserService;
  let activeModal: FakeActiveModal;
  let element: HTMLElement;

  beforeEach(async () => {
    currentUser = new FakeCurrentUserService();
    activeModal = new FakeActiveModal();
    await TestBed.configureTestingModule({
      imports: [NameDialog],
      providers: [
        { provide: CurrentUserService, useValue: currentUser },
        { provide: NgbActiveModal, useValue: activeModal },
      ],
    }).compileComponents();
    fixture = TestBed.createComponent(NameDialog);
    element = fixture.nativeElement as HTMLElement;
    await fixture.whenStable();
  });

  function input(): HTMLInputElement {
    return element.querySelector('input')!;
  }

  function sendButton(): HTMLButtonElement {
    return element.querySelector('button[type="submit"]')!;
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

  it('render_EmptyName_DisablesSend', () => {
    expect(sendButton().disabled).toBe(true);
  });

  it('render_NameWith31Chars_DisablesSend', async () => {
    await type('a'.repeat(31));

    expect(sendButton().disabled).toBe(true);
  });

  it('render_NameWith30Chars_EnablesSend', async () => {
    await type('a'.repeat(30));

    expect(sendButton().disabled).toBe(false);
  });

  it('send_Success_RegistersAndClosesModal', async () => {
    await type('Alice');

    await submit();

    expect(currentUser.calls).toEqual(['Alice']);
    expect(activeModal.closeCalls).toBe(1);
  });

  it('send_NameAlreadyTaken_ShowsMessageAtFieldAndStaysOpen', async () => {
    currentUser.result = {
      status: 409,
      code: 'User.NameAlreadyTaken',
      message: 'Name ist vergeben.',
    };
    await type('Alice');

    await submit();

    expect(element.querySelector('.invalid-feedback')?.textContent).toContain('Name ist vergeben.');
    expect(input().classList).toContain('is-invalid');
    expect(activeModal.closeCalls).toBe(0);
  });

  it('send_ServerError_ShowsNothingAtField', async () => {
    currentUser.result = { status: 500, code: null, message: 'Kaputt.' };
    await type('Alice');

    await submit();

    expect(element.querySelector('.invalid-feedback')).toBeNull();
    expect(activeModal.closeCalls).toBe(0);
  });
});
