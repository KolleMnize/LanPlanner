import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { Problem } from '../../core/errors/problem-details';
import { CatalogStore } from './catalog.store';
import { CreateGameDialog } from './create-game-dialog';

/** Fake für den Store: merkt sich Aufrufe und liefert `result`. */
class FakeCatalogStore {
  result: { gameId: string } | Problem = { gameId: 'g1' };
  readonly calls: { name: string; maxPlayers: number }[] = [];

  createGame(name: string, maxPlayers: number): Promise<{ gameId: string } | Problem> {
    this.calls.push({ name, maxPlayers });
    return Promise.resolve(this.result);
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

class FakeRouter {
  readonly navigations: unknown[][] = [];
  navigate(commands: unknown[]): Promise<boolean> {
    this.navigations.push(commands);
    return Promise.resolve(true);
  }
}

describe('CreateGameDialog', () => {
  let fixture: ComponentFixture<CreateGameDialog>;
  let store: FakeCatalogStore;
  let activeModal: FakeActiveModal;
  let router: FakeRouter;
  let element: HTMLElement;

  beforeEach(async () => {
    store = new FakeCatalogStore();
    activeModal = new FakeActiveModal();
    router = new FakeRouter();
    await TestBed.configureTestingModule({
      imports: [CreateGameDialog],
      providers: [
        { provide: CatalogStore, useValue: store },
        { provide: NgbActiveModal, useValue: activeModal },
        { provide: Router, useValue: router },
      ],
    }).compileComponents();
    fixture = TestBed.createComponent(CreateGameDialog);
    element = fixture.nativeElement as HTMLElement;
    await fixture.whenStable();
  });

  function nameInput(): HTMLInputElement {
    return element.querySelector('#create-game-name')!;
  }

  function maxPlayersInput(): HTMLInputElement {
    return element.querySelector('#create-game-max-players')!;
  }

  function sendButton(): HTMLButtonElement {
    return element.querySelector('button[type="submit"]')!;
  }

  function cancelButton(): HTMLButtonElement {
    return Array.from(element.querySelectorAll('button')).find((b) =>
      b.textContent?.includes('Abbrechen'),
    )!;
  }

  async function type(input: HTMLInputElement, value: string): Promise<void> {
    input.value = value;
    input.dispatchEvent(new Event('input'));
    await fixture.whenStable();
  }

  async function submit(): Promise<void> {
    element.querySelector('form')!.dispatchEvent(new Event('submit', { cancelable: true }));
    await fixture.whenStable();
  }

  it('render_Initially_MaxPlayersIsOne', () => {
    expect(maxPlayersInput().value).toBe('1');
  });

  it('render_EmptyName_DisablesSend', () => {
    expect(sendButton().disabled).toBe(true);
  });

  it('render_NameWith101Chars_DisablesSend', async () => {
    await type(nameInput(), 'a'.repeat(101));

    expect(sendButton().disabled).toBe(true);
  });

  it('render_NameWith100Chars_EnablesSend', async () => {
    await type(nameInput(), 'a'.repeat(100));

    expect(sendButton().disabled).toBe(false);
  });

  it('render_MaxPlayersEmpty_DisablesSend', async () => {
    await type(nameInput(), 'Catan');
    await type(maxPlayersInput(), '');

    expect(sendButton().disabled).toBe(true);
  });

  it('render_MaxPlayersZero_DisablesSend', async () => {
    await type(nameInput(), 'Catan');
    await type(maxPlayersInput(), '0');

    expect(sendButton().disabled).toBe(true);
  });

  it('render_MaxPlayersNotWhole_DisablesSend', async () => {
    await type(nameInput(), 'Catan');
    await type(maxPlayersInput(), '1.5');

    expect(sendButton().disabled).toBe(true);
  });

  it('send_Success_CreatesClosesAndNavigatesToDetails', async () => {
    await type(nameInput(), 'Catan');
    await type(maxPlayersInput(), '4');

    await submit();

    expect(store.calls).toEqual([{ name: 'Catan', maxPlayers: 4 }]);
    expect(activeModal.closeCalls).toBe(1);
    expect(router.navigations).toEqual([['/katalog', 'g1']]);
  });

  it('send_NameAlreadyTaken_ShowsMessageAtNameAndStaysOpen', async () => {
    store.result = { status: 409, code: 'Game.NameAlreadyTaken', message: 'Name vergeben.' };
    await type(nameInput(), 'Catan');

    await submit();

    expect(element.querySelector('#create-game-name-error')?.textContent).toContain(
      'Name vergeben.',
    );
    expect(nameInput().classList).toContain('is-invalid');
    expect(activeModal.closeCalls).toBe(0);
    expect(router.navigations).toEqual([]);
  });

  it('send_MaxPlayersInvalid_ShowsMessageAtMaxPlayers', async () => {
    store.result = { status: 400, code: 'Game.MaxPlayersInvalid', message: 'Zu klein.' };
    await type(nameInput(), 'Catan');

    await submit();

    expect(element.querySelector('#create-game-max-players-error')?.textContent).toContain(
      'Zu klein.',
    );
    expect(element.querySelector('#create-game-name-error')).toBeNull();
  });

  it('send_ServerError_ShowsNothingAtFieldAndStaysOpen', async () => {
    store.result = { status: 500, code: null, message: 'Kaputt.' };
    await type(nameInput(), 'Catan');

    await submit();

    expect(element.querySelector('.invalid-feedback')).toBeNull();
    expect(activeModal.closeCalls).toBe(0);
    expect(router.navigations).toEqual([]);
  });

  it('cancel_Click_DismissesWithoutCall', async () => {
    await type(nameInput(), 'Catan');

    cancelButton().click();

    expect(activeModal.dismissCalls).toBe(1);
    expect(store.calls).toEqual([]);
  });
});
