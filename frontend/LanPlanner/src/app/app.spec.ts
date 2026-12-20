import { computed, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { CurrentUserService, CurrentUserState } from './core/current-user/current-user.service';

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

describe('App', () => {
  let currentUser: FakeCurrentUserService;

  beforeEach(async () => {
    currentUser = new FakeCurrentUserService();
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter([]), { provide: CurrentUserService, useValue: currentUser }],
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

  it('render_Ready_ShowsNavbarWithLanPlanner', async () => {
    const compiled = await render(readyAlice);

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
});
