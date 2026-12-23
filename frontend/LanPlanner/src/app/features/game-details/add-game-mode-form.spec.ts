import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AddGameModeForm, NewGameMode } from './add-game-mode-form';

describe('AddGameModeForm', () => {
  let fixture: ComponentFixture<AddGameModeForm>;
  let element: HTMLElement;
  let added: NewGameMode[];

  beforeEach(async () => {
    fixture = TestBed.createComponent(AddGameModeForm);
    element = fixture.nativeElement as HTMLElement;
    added = [];
    fixture.componentInstance.add.subscribe((mode) => added.push(mode));
    await fixture.whenStable();
  });

  function nameInput(): HTMLInputElement {
    return element.querySelector('#add-mode-name')!;
  }

  function maxPlayersInput(): HTMLInputElement {
    return element.querySelector('#add-mode-max-players')!;
  }

  function sendButton(): HTMLButtonElement {
    return element.querySelector('button[type="submit"]')!;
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

  it('render_Initially_MaxPlayersIsOneAndSendDisabled', () => {
    expect(maxPlayersInput().value).toBe('1');
    expect(sendButton().disabled).toBe(true);
  });

  it('render_NameWith51Chars_DisablesSend', async () => {
    await type(nameInput(), 'a'.repeat(51));

    expect(sendButton().disabled).toBe(true);
  });

  it('render_NameWith50Chars_EnablesSend', async () => {
    await type(nameInput(), 'a'.repeat(50));

    expect(sendButton().disabled).toBe(false);
  });

  it('render_MaxPlayersEmpty_DisablesSend', async () => {
    await type(nameInput(), 'Team');
    await type(maxPlayersInput(), '');

    expect(sendButton().disabled).toBe(true);
  });

  it('render_MaxPlayersZero_DisablesSend', async () => {
    await type(nameInput(), 'Team');
    await type(maxPlayersInput(), '0');

    expect(sendButton().disabled).toBe(true);
  });

  it('render_MaxPlayersNotWhole_DisablesSend', async () => {
    await type(nameInput(), 'Team');
    await type(maxPlayersInput(), '2.5');

    expect(sendButton().disabled).toBe(true);
  });

  it('render_Sending_DisablesSend', async () => {
    await type(nameInput(), 'Team');

    fixture.componentRef.setInput('sending', true);
    await fixture.whenStable();

    expect(sendButton().disabled).toBe(true);
  });

  it('send_ValidInput_EmitsAdd', async () => {
    await type(nameInput(), 'Team');
    await type(maxPlayersInput(), '8');

    await submit();

    expect(added).toEqual([{ name: 'Team', maxPlayers: 8 }]);
  });

  it('send_InvalidInput_EmitsNothing', async () => {
    await submit();

    expect(added).toEqual([]);
  });

  it('render_NameFieldError_ShowsTextAtName', async () => {
    fixture.componentRef.setInput('fieldError', { field: 'name', text: 'Modus vergeben.' });
    await fixture.whenStable();

    expect(element.querySelector('#add-mode-name-error')?.textContent).toContain('Modus vergeben.');
    expect(nameInput().classList).toContain('is-invalid');
    expect(element.querySelector('#add-mode-max-players-error')).toBeNull();
  });

  it('render_MaxPlayersFieldError_ShowsTextAtMaxPlayers', async () => {
    fixture.componentRef.setInput('fieldError', { field: 'maxPlayers', text: 'Zu klein.' });
    await fixture.whenStable();

    expect(element.querySelector('#add-mode-max-players-error')?.textContent).toContain(
      'Zu klein.',
    );
    expect(element.querySelector('#add-mode-name-error')).toBeNull();
  });

  it('input_AfterFieldError_HidesError', async () => {
    fixture.componentRef.setInput('fieldError', { field: 'name', text: 'Modus vergeben.' });
    await fixture.whenStable();

    await type(nameInput(), 'Duell');

    expect(element.querySelector('#add-mode-name-error')).toBeNull();
  });

  it('reset_AfterInput_ClearsNameAndSetsMaxPlayersToOne', async () => {
    await type(nameInput(), 'Team');
    await type(maxPlayersInput(), '8');

    fixture.componentInstance.reset();
    await fixture.whenStable();

    expect(nameInput().value).toBe('');
    expect(maxPlayersInput().value).toBe('1');
  });

  it('reset_FocusLost_FocusesName', async () => {
    const element = fixture.nativeElement as HTMLElement;
    document.body.appendChild(element);

    fixture.componentInstance.reset();
    await fixture.whenStable();

    expect(document.activeElement).toBe(nameInput());
    element.remove();
  });

  it('reset_FocusInForm_FocusesName', async () => {
    document.body.appendChild(element);
    maxPlayersInput().focus();

    fixture.componentInstance.reset();
    await fixture.whenStable();

    expect(document.activeElement).toBe(nameInput());
    element.remove();
  });

  it('reset_FocusElsewhere_KeepsFocus', async () => {
    const other = document.createElement('button');
    document.body.append(element, other);
    other.focus();

    fixture.componentInstance.reset();
    await fixture.whenStable();

    expect(document.activeElement).toBe(other);
    element.remove();
    other.remove();
  });
});
