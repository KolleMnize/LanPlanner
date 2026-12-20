import { TestBed } from '@angular/core/testing';
import { NgbConfig } from '@ng-bootstrap/ng-bootstrap';
import { ErrorService } from './error.service';
import { ToastContainer } from './toast-container';

describe('ToastContainer', () => {
  let errors: ErrorService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({ imports: [ToastContainer] }).compileComponents();
    errors = TestBed.inject(ErrorService);
  });

  async function render(): Promise<HTMLElement> {
    const fixture = TestBed.createComponent(ToastContainer);
    errors.show({ status: 500, code: 'User.Unexpected', message: 'Datenbank weg.' });
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  it('render_Message_ShowsText', async () => {
    const compiled = await render();

    expect(compiled.querySelector('ngb-toast')?.textContent).toContain('Datenbank weg.');
  });

  it('close_Click_DismissesMessage', async () => {
    const compiled = await render();

    compiled.querySelector<HTMLButtonElement>('button[aria-label="Meldung schließen"]')!.click();

    expect(errors.messages()).toEqual([]);
  });

  it('autohide_After8Seconds_DismissesMessage', async () => {
    vi.useFakeTimers();
    // Ohne Animation meldet `NgbToast` `hidden` direkt nach Ablauf von `delay`.
    TestBed.inject(NgbConfig).animation = false;
    try {
      // Kein `whenStable`: Es wartet auf den laufenden 8-s-Timer und hängt mit Fake-Timern.
      const fixture = TestBed.createComponent(ToastContainer);
      errors.show({ status: 500, code: 'User.Unexpected', message: 'Datenbank weg.' });
      fixture.detectChanges();

      await vi.advanceTimersByTimeAsync(7999);
      expect(errors.messages().length).toBe(1);

      await vi.advanceTimersByTimeAsync(1);
      expect(errors.messages()).toEqual([]);
    } finally {
      vi.useRealTimers();
    }
  });
});
