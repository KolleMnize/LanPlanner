import { ApplicationRef, Component, computed, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { NgbModal, NgbModalOptions } from '@ng-bootstrap/ng-bootstrap';
import { App } from './app';
import { CurrentUserService, CurrentUserState } from './core/current-user/current-user.service';
import { NameDialog } from './core/current-user/name-dialog';
import { FakeLiveService } from './core/live/fake-live.service';
import { LiveService } from './core/live/live.service';

/** Fake für `NgbModal`: merkt sich die Aufrufe; `closeLast()` schließt den zuletzt geöffneten Dialog. */
class FakeModal {
  readonly calls: { content: unknown; options: NgbModalOptions | undefined }[] = [];
  private closeCurrent: (() => void) | null = null;

  open(content: unknown, options?: NgbModalOptions) {
    this.calls.push({ content, options });
    const result = new Promise<void>((resolve) => (this.closeCurrent = resolve));
    return { result };
  }

  closeLast(): Promise<void> {
    this.closeCurrent?.();
    return Promise.resolve();
  }
}

/** Fake für den Service: Zustand von außen setzbar, `load()` tut nichts. */
class FakeCurrentUserService {
  readonly state = signal<CurrentUserState>({ kind: 'loading' });
  readonly user = computed(() => {
    const state = this.state();
    return state.kind === 'ready' ? state.user : null;
  });
  loadCalls = 0;

  load(): Promise<void> {
    this.loadCalls++;
    return Promise.resolve();
  }
}

@Component({ template: '<h1 tabindex="-1" data-focus-fallback>Seite</h1>' })
class PageStub {}

describe('App', () => {
  let currentUser: FakeCurrentUserService;
  let modal: FakeModal;
  let live: FakeLiveService;

  beforeEach(async () => {
    currentUser = new FakeCurrentUserService();
    modal = new FakeModal();
    live = new FakeLiveService();
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [
        provideRouter([]),
        { provide: CurrentUserService, useValue: currentUser },
        { provide: NgbModal, useValue: modal },
        { provide: LiveService, useValue: live },
      ],
    }).compileComponents();
  });

  async function render(state: CurrentUserState): Promise<HTMLElement> {
    currentUser.state.set(state);
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  const readyAlice: CurrentUserState = {
    kind: 'ready',
    user: { id: '7d1f6b1e-0000-4000-8000-000000000001', name: 'Alice', isAdmin: false },
  };

  it('create_Always_LoadsCurrentUser', async () => {
    await render({ kind: 'loading' });

    expect(currentUser.loadCalls).toBe(1);
  });

  it('render_AnyState_ShowsNavbarWithLanPlanner', async () => {
    const compiled = await render({ kind: 'loading' });

    expect(compiled.querySelector('nav .navbar-brand')?.textContent).toContain('LanPlanner');
  });

  it('render_Ready_ContainsRouterOutlet', async () => {
    const compiled = await render(readyAlice);

    expect(compiled.querySelector('router-outlet')).not.toBeNull();
  });

  it('render_Ready_ShowsNavLinksAndOwnName', async () => {
    const compiled = await render(readyAlice);

    const links = Array.from(compiled.querySelectorAll('.nav-link')).map((a) =>
      a.textContent?.trim(),
    );
    expect(links).toEqual(['Start', 'Katalog', 'Veranstaltungen']);
    expect(compiled.querySelector('[data-testid="user-name"]')?.textContent).toContain('Alice');
  });

  it('navLink_Click_ClosesMenu', async () => {
    const compiled = await render(readyAlice);
    const toggler = compiled.querySelector<HTMLButtonElement>('.navbar-toggler')!;
    toggler.click();
    await TestBed.inject(ApplicationRef).whenStable();
    expect(toggler.getAttribute('aria-expanded')).toBe('true');

    compiled.querySelector<HTMLAnchorElement>('a.nav-link')!.click();
    await TestBed.inject(ApplicationRef).whenStable();

    expect(toggler.getAttribute('aria-expanded')).toBe('false');
  });

  it('navLink_ClickInOpenMenu_FocusesToggler', async () => {
    const compiled = await render(readyAlice);
    document.body.appendChild(compiled);
    const toggler = compiled.querySelector<HTMLButtonElement>('.navbar-toggler')!;
    toggler.click();
    await TestBed.inject(ApplicationRef).whenStable();

    const links = Array.from(compiled.querySelectorAll<HTMLAnchorElement>('a.nav-link'));
    links[0].focus();
    links[0].click();

    expect(document.activeElement).toBe(toggler);
    compiled.remove();
  });

  it('navLink_ClickWithClosedMenu_KeepsFocusOnLink', async () => {
    const compiled = await render(readyAlice);
    document.body.appendChild(compiled);

    const link = compiled.querySelector<HTMLAnchorElement>('a.nav-link')!;
    link.focus();
    link.click();

    expect(document.activeElement).toBe(link);
    compiled.remove();
  });

  it('render_Unauthenticated_ShowsNoAccessWithoutNavLinks', async () => {
    const compiled = await render({ kind: 'unauthenticated' });

    expect(compiled.querySelector('app-no-access')?.textContent).toContain('Kein Zugang');
    expect(compiled.querySelectorAll('.nav-link').length).toBe(0);
    expect(compiled.querySelector('router-outlet')).toBeNull();
  });

  it('render_Failed_RetryButtonLoadsAgain', async () => {
    const compiled = await render({ kind: 'failed' });
    const retry = Array.from(compiled.querySelectorAll('button')).find((b) =>
      b.textContent?.includes('Erneut versuchen'),
    );

    retry!.click();

    expect(currentUser.loadCalls).toBe(2);
  });

  it('retry_Succeeds_FocusesHeadingOfPage', async () => {
    const router = TestBed.inject(Router);
    router.resetConfig([{ path: '', component: PageStub }]);
    await router.navigateByUrl('/');
    const compiled = await render({ kind: 'failed' });
    document.body.appendChild(compiled);

    const retry = compiled.querySelector<HTMLButtonElement>('[role="alert"] button')!;
    retry.focus();
    retry.click();
    currentUser.state.set({ kind: 'loading' });
    await TestBed.inject(ApplicationRef).whenStable();
    currentUser.state.set(readyAlice);
    await TestBed.inject(ApplicationRef).whenStable();

    expect(document.activeElement?.textContent).toBe('Seite');
    compiled.remove();
  });

  it('render_Unregistered_OpensNameDialogNotClosable', async () => {
    await render({ kind: 'unregistered' });

    expect(modal.calls.length).toBe(1);
    expect(modal.calls[0].content).toBe(NameDialog);
    expect(modal.calls[0].options).toMatchObject({ backdrop: 'static', keyboard: false });
  });

  it('render_UnregisteredAgainAfterDialogClosed_OpensDialogAgain', async () => {
    const fixture = TestBed.createComponent(App);
    currentUser.state.set({ kind: 'unregistered' });
    await fixture.whenStable();

    await modal.closeLast();
    currentUser.state.set(readyAlice);
    await fixture.whenStable();
    currentUser.state.set({ kind: 'unregistered' });
    await fixture.whenStable();

    expect(modal.calls.length).toBe(2);
  });

  it('render_Ready_StartsLiveConnection', async () => {
    await render(readyAlice);

    expect(live.startCalls).toBe(1);
  });

  it('render_Unregistered_DoesNotStartLiveConnection', async () => {
    await render({ kind: 'unregistered' });

    expect(live.startCalls).toBe(0);
  });

  it('render_Unauthenticated_DoesNotStartLiveConnection', async () => {
    await render({ kind: 'unauthenticated' });

    expect(live.startCalls).toBe(0);
  });
});
