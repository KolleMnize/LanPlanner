import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { NgbModal, NgbModalOptions } from '@ng-bootstrap/ng-bootstrap';
import { LanPartyListItemDto } from '../../api/models';
import { FakeLiveService } from '../../core/live/fake-live.service';
import { LiveService } from '../../core/live/live.service';
import { CreateLanPartyDialog } from './create-lan-party-dialog';
import { LanParties } from './lan-parties';
import { LanPartiesStore } from './lan-parties.store';

/** Fake für `NgbModal`: merkt sich die Aufrufe. */
class FakeModal {
  readonly calls: { content: unknown; options: NgbModalOptions | undefined }[] = [];

  /** Stellt den geöffneten Dialog dar; `sending` lässt sich setzen. */
  readonly componentInstance = { sending: signal(false) };

  open(content: unknown, options?: NgbModalOptions) {
    this.calls.push({ content, options });
    return {
      result: new Promise<void>(() => undefined),
      componentInstance: this.componentInstance,
    };
  }
}

const LIST_URL = '/api/lan-parties';
const sommer: LanPartyListItemDto = {
  id: 'id-sommer',
  name: 'Sommer-LAN',
  isParticipant: false,
  isEnded: false,
  start: null,
  end: null,
  votingIsOpen: null,
};

describe('LanParties', () => {
  let http: HttpTestingController;
  let fixture: ComponentFixture<LanParties>;
  let live: FakeLiveService;
  let modal: FakeModal;

  beforeEach(() => {
    live = new FakeLiveService();
    modal = new FakeModal();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: LiveService, useValue: live },
        { provide: NgbModal, useValue: modal },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(LanParties);
  });

  afterEach(() => http.verify());

  /** Beantwortet den offenen Listen-Aufruf und wartet, bis die Seite neu gezeichnet ist. */
  async function answer(
    body: object | null,
    status = 200,
    statusText = 'OK',
  ): Promise<HTMLElement> {
    http.expectOne({ method: 'GET', url: LIST_URL }).flush(body, { status, statusText });
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  /** Wartet, bis offene Promises im Store weitergelaufen sind. */
  async function settle(): Promise<void> {
    await new Promise((resolve) => setTimeout(resolve));
  }

  function button(compiled: HTMLElement, text: string): HTMLButtonElement | undefined {
    return Array.from(compiled.querySelectorAll('button')).find((b) =>
      b.textContent?.includes(text),
    );
  }

  it('create_WhileLoading_ShowsSpinner', async () => {
    await fixture.whenStable();

    expect((fixture.nativeElement as HTMLElement).querySelector('.spinner-border')).not.toBeNull();
    http.expectOne(LIST_URL).flush({ lanParties: [] });
  });

  it('load_NoLanParties_ShowsEmptyText', async () => {
    const compiled = await answer({ lanParties: [] });

    expect(compiled.querySelector('[data-testid="empty"]')?.textContent).toContain(
      'Noch keine Veranstaltungen.',
    );
    expect(compiled.querySelector('table')).toBeNull();
  });

  it('load_LanParties_ShowsTable', async () => {
    const compiled = await answer({ lanParties: [sommer] });

    expect(compiled.querySelector('tbody tr td')?.textContent).toContain('Sommer-LAN');
  });

  it('load_Failed_RetryButtonLoadsAgain', async () => {
    const compiled = await answer({ title: 'LanParty.Unexpected' }, 500, 'Error');
    expect(compiled.querySelector('[role="alert"]')?.textContent).toContain(
      'Die Veranstaltungen konnten nicht geladen werden.',
    );
    const retry = button(compiled, 'Erneut versuchen');
    expect(retry).toBeDefined();

    retry!.click();
    const reloaded = await answer({ lanParties: [sommer] });

    expect(reloaded.querySelector('tbody tr td')?.textContent).toContain('Sommer-LAN');
  });

  it('joinButton_Click_JoinsAndLoadsAgain', async () => {
    const compiled = await answer({ lanParties: [sommer] });

    compiled.querySelector<HTMLButtonElement>('[data-testid="join-button"]')!.click();
    http
      .expectOne({ method: 'PUT', url: `${LIST_URL}/id-sommer/my-participation` })
      .flush(null, { status: 204, statusText: 'No Content' });
    await settle();

    http
      .expectOne({ method: 'GET', url: LIST_URL })
      .flush({ lanParties: [{ ...sommer, isParticipant: true }] });
    await settle();
    await fixture.whenStable();

    const reloaded = fixture.nativeElement as HTMLElement;
    expect(reloaded.querySelector('[data-testid="participant-badge"]')).not.toBeNull();
  });

  it('retryAndJoin_ButtonGone_FocusesHeading', async () => {
    const compiled = await answer({ title: 'LanParty.Unexpected' }, 500, 'Error');
    document.body.appendChild(compiled);
    const heading = compiled.querySelector('h1');

    const retry = button(compiled, 'Erneut versuchen')!;
    retry.focus();
    retry.click();
    await answer({ lanParties: [sommer] });
    expect(document.activeElement).toBe(heading);

    const join = compiled.querySelector<HTMLButtonElement>('[data-testid="join-button"]')!;
    join.focus();
    join.click();
    http
      .expectOne({ method: 'PUT', url: `${LIST_URL}/id-sommer/my-participation` })
      .flush(null, { status: 204, statusText: 'No Content' });
    await settle();
    await answer({ lanParties: [{ ...sommer, isParticipant: true }] });
    await settle();
    await fixture.whenStable();
    expect(document.activeElement).toBe(heading);
    compiled.remove();
  });

  it('destroy_ThenReconnected_DoesNotLoadAgain', async () => {
    await answer({ lanParties: [sommer] });

    fixture.destroy();
    live.emitReconnected();

    http.expectNone(LIST_URL);
  });

  it('createLanPartyButton_Click_OpensDialogWithStoreOfPage', async () => {
    const compiled = await answer({ lanParties: [] });

    button(compiled, 'Veranstaltung anlegen')!.click();

    expect(modal.calls.length).toBe(1);
    expect(modal.calls[0].content).toBe(CreateLanPartyDialog);
    expect(modal.calls[0].options?.injector?.get(LanPartiesStore)).toBe(
      fixture.debugElement.injector.get(LanPartiesStore),
    );
  });

  it('createLanPartyDialog_DismissWhileSending_IsPrevented', async () => {
    const compiled = await answer({ lanParties: [] });
    button(compiled, 'Veranstaltung anlegen')!.click();
    const beforeDismiss = modal.calls[0].options!.beforeDismiss!;

    expect(beforeDismiss()).toBe(true);
    modal.componentInstance.sending.set(true);
    expect(beforeDismiss()).toBe(false);
  });
});
