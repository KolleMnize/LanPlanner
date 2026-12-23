import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { GameDto } from '../../api/models';
import { LanPartyDetailsState, LanPartyDetailsStore } from './lan-party-details.store';
import { LanPartyProposalsStore } from './lan-party-proposals.store';
import { ProposeGameModeDialog } from './propose-game-mode-dialog';

/** Fake für den Details-Store: nur der Zustand mit `proposedGameModeIds`. */
class FakeLanPartyDetailsStore {
  readonly state = signal<LanPartyDetailsState>({
    kind: 'ready',
    lanParty: {
      id: 'lp1',
      name: 'Winter-LAN',
      start: '2026-12-24',
      end: '2026-12-26',
      isEnded: false,
      votingIsOpen: true,
      participants: [],
      proposedGameModeIds: ['m-dm'],
    },
  });
}

/** Fake für den Proposals-Store: merkt sich `propose`-Aufrufe und liefert `result`. */
class FakeLanPartyProposalsStore {
  result = true;
  /** `true`: die Antwort bleibt aus, bis `answer()` aufgerufen wird. */
  hold = false;
  readonly proposeCalls: string[] = [];
  private release: (() => void) | null = null;

  propose(gameModeId: string): Promise<boolean> {
    this.proposeCalls.push(gameModeId);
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

function game(id: string, name: string, modes: [string, string][]): GameDto {
  return {
    id,
    name,
    owners: [],
    ratings: [],
    gameModes: modes.map(([modeId, modeName]) => ({
      id: modeId,
      name: modeName,
      maxPlayers: 4,
      isDefault: modeName === 'Standard',
    })),
  };
}

describe('ProposeGameModeDialog', () => {
  let fixture: ComponentFixture<ProposeGameModeDialog>;
  let element: HTMLElement;
  let http: HttpTestingController;
  let proposals: FakeLanPartyProposalsStore;
  let activeModal: FakeActiveModal;

  beforeEach(async () => {
    proposals = new FakeLanPartyProposalsStore();
    activeModal = new FakeActiveModal();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: LanPartyDetailsStore, useValue: new FakeLanPartyDetailsStore() },
        { provide: LanPartyProposalsStore, useValue: proposals },
        { provide: NgbActiveModal, useValue: activeModal },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ProposeGameModeDialog);
    element = fixture.nativeElement as HTMLElement;
    http.expectOne({ method: 'GET', url: '/api/games' }).flush({
      games: [
        {
          id: 'g-doom',
          name: 'Doom',
          averageStars: null,
          gameModeCount: 2,
          isOwnedByMe: false,
          ownerCount: 0,
          ratingCount: 0,
        },
        {
          id: 'g-catan',
          name: 'Catan',
          averageStars: null,
          gameModeCount: 1,
          isOwnedByMe: false,
          ownerCount: 0,
          ratingCount: 0,
        },
      ],
    });
    await fixture.whenStable();
  });

  afterEach(() => http.verify());

  function gameSelect(): HTMLSelectElement {
    return element.querySelector<HTMLSelectElement>('#propose-game')!;
  }

  function modeSelect(): HTMLSelectElement | null {
    return element.querySelector<HTMLSelectElement>('#propose-mode');
  }

  function submitButton(): HTMLButtonElement {
    return element.querySelector<HTMLButtonElement>('button[type="submit"]')!;
  }

  function choose(select: HTMLSelectElement, value: string): void {
    select.value = value;
    select.dispatchEvent(new Event('change'));
  }

  /** Wählt Doom und beantwortet das Laden seiner Modi. */
  async function chooseDoom(): Promise<void> {
    choose(gameSelect(), 'g-doom');
    http.expectOne({ method: 'GET', url: '/api/games/g-doom' }).flush({
      game: game('g-doom', 'Doom', [
        ['m-dm', 'Deathmatch'],
        ['m-coop', 'Coop'],
      ]),
    });
    await fixture.whenStable();
  }

  it('games_Loaded_AreSortedByName', () => {
    const names = Array.from(gameSelect().options)
      .slice(1)
      .map((option) => option.textContent?.trim());

    expect(names).toEqual(['Catan', 'Doom']);
  });

  it('game_Selected_LoadsModes', async () => {
    expect(modeSelect()).toBeNull();

    await chooseDoom();

    const names = Array.from(modeSelect()!.options)
      .slice(1)
      .map((option) => option.textContent?.trim());
    expect(names).toEqual(['Coop', 'Deathmatch (schon vorgeschlagen)']);
  });

  it('game_ChangedBeforeModesArrive_KeepsModesOfLatestGame', async () => {
    choose(gameSelect(), 'g-doom');
    choose(gameSelect(), 'g-catan');
    http
      .expectOne('/api/games/g-catan')
      .flush({ game: game('g-catan', 'Catan', [['m-std', 'Standard']]) });
    await fixture.whenStable();
    http
      .expectOne('/api/games/g-doom')
      .flush({ game: game('g-doom', 'Doom', [['m-coop', 'Coop']]) });
    await fixture.whenStable();

    const names = Array.from(modeSelect()!.options)
      .slice(1)
      .map((option) => option.textContent?.trim());
    expect(names).toEqual(['Standard']);
  });

  it('mode_AlreadyProposed_IsDisabled', async () => {
    await chooseDoom();

    const options = Array.from(modeSelect()!.options);
    expect(options.find((option) => option.value === 'm-dm')?.disabled).toBe(true);
    expect(options.find((option) => option.value === 'm-coop')?.disabled).toBe(false);
  });

  it('submit_NoModeSelected_IsDisabled', async () => {
    expect(submitButton().disabled).toBe(true);

    await chooseDoom();

    expect(submitButton().disabled).toBe(true);
  });

  it('submit_ModeSelected_IsEnabled', async () => {
    await chooseDoom();
    choose(modeSelect()!, 'm-coop');
    await fixture.whenStable();

    expect(submitButton().disabled).toBe(false);
  });

  it('submit_Ok_ClosesDialog', async () => {
    await chooseDoom();
    choose(modeSelect()!, 'm-coop');
    await fixture.whenStable();

    submitButton().click();
    await fixture.whenStable();

    expect(proposals.proposeCalls).toEqual(['m-coop']);
    expect(activeModal.closeCalls).toBe(1);
    expect(activeModal.dismissCalls).toBe(0);
  });

  it('submit_Fails_Dismisses', async () => {
    proposals.result = false;
    await chooseDoom();
    choose(modeSelect()!, 'm-coop');
    await fixture.whenStable();

    submitButton().click();
    await fixture.whenStable();

    expect(activeModal.closeCalls).toBe(0);
    expect(activeModal.dismissCalls).toBe(1);
  });

  it('submit_Sending_CannotDismiss', async () => {
    proposals.hold = true;
    await chooseDoom();
    choose(modeSelect()!, 'm-coop');
    await fixture.whenStable();

    submitButton().click();
    await fixture.whenStable();

    expect(fixture.componentInstance.sending()).toBe(true);
    expect(submitButton().disabled).toBe(true);
    expect(element.querySelector<HTMLButtonElement>('.btn-close')!.disabled).toBe(true);

    proposals.answer();
    await fixture.whenStable();
    expect(fixture.componentInstance.sending()).toBe(false);
  });

  it('games_LoadFails_RetryButtonLoadsAgain', async () => {
    fixture = TestBed.createComponent(ProposeGameModeDialog);
    element = fixture.nativeElement as HTMLElement;
    http
      .expectOne({ method: 'GET', url: '/api/games' })
      .flush({ title: 'Game.Unexpected' }, { status: 500, statusText: 'Error' });
    await fixture.whenStable();

    element.querySelector<HTMLButtonElement>('[data-testid="games-failed"] button')!.click();
    http.expectOne({ method: 'GET', url: '/api/games' }).flush({ games: [] });
    await fixture.whenStable();

    expect(element.querySelector('[data-testid="games-failed"]')).toBeNull();
  });

  it('games_Empty_ShowsEmptyText', async () => {
    fixture = TestBed.createComponent(ProposeGameModeDialog);
    element = fixture.nativeElement as HTMLElement;
    http.expectOne({ method: 'GET', url: '/api/games' }).flush({ games: [] });
    await fixture.whenStable();

    expect(element.querySelector('[data-testid="games-empty"]')?.textContent?.trim()).toBe(
      'Noch keine Spiele.',
    );
    expect(element.querySelector('#propose-game')).toBeNull();
  });

  it('modes_LoadFails_RetryButtonLoadsAgain', async () => {
    choose(gameSelect(), 'g-catan');
    http
      .expectOne({ method: 'GET', url: '/api/games/g-catan' })
      .flush({ title: 'Game.Unexpected' }, { status: 500, statusText: 'Error' });
    await fixture.whenStable();

    element.querySelector<HTMLButtonElement>('[data-testid="modes-failed"] button')!.click();
    http
      .expectOne({ method: 'GET', url: '/api/games/g-catan' })
      .flush({ game: game('g-catan', 'Catan', [['m-std', 'Standard']]) });
    await fixture.whenStable();

    expect(element.querySelector('[data-testid="modes-failed"]')).toBeNull();
    expect(modeSelect()).not.toBeNull();
  });
});

describe('ProposeGameModeDialog without catalog', () => {
  it('games_LoadFails_ShowsFailed', async () => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: LanPartyDetailsStore, useValue: new FakeLanPartyDetailsStore() },
        { provide: LanPartyProposalsStore, useValue: new FakeLanPartyProposalsStore() },
        { provide: NgbActiveModal, useValue: new FakeActiveModal() },
      ],
    });
    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(ProposeGameModeDialog);

    http.expectOne('/api/games').flush(null, { status: 500, statusText: 'Error' });
    await fixture.whenStable();

    const element = fixture.nativeElement as HTMLElement;
    expect(element.querySelector('[data-testid="games-failed"]')).not.toBeNull();
    http.verify();
  });
});
