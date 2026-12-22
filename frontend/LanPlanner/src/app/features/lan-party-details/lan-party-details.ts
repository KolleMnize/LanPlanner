import { Component, computed, effect, inject, Injector, untracked } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NgbModal, NgbModalRef } from '@ng-bootstrap/ng-bootstrap';
import { map } from 'rxjs';
import { CurrentUserService } from '../../core/current-user/current-user.service';
import { LiveService } from '../../core/live/live.service';
import { LanPartyDetailsView } from './lan-party-details-view';
import { LanPartyDetailsStore, VotingDirection } from './lan-party-details.store';
import { LeaveLanPartyDialog } from './leave-lan-party-dialog';

/**
 * Seite „Veranstaltungsdetails“ (`veranstaltungen/:id`). Solange sie offen ist, ist der Client in der
 * Hub-Gruppe der Veranstaltung; der Store lädt bei `LanPartyChanged` von selbst neu (A7, A21).
 */
@Component({
  selector: 'app-lan-party-details',
  imports: [LanPartyDetailsView, RouterLink],
  providers: [LanPartyDetailsStore],
  template: `
    <div class="d-flex justify-content-between align-items-center mb-3">
      <a routerLink="/veranstaltungen">Zurück zu den Veranstaltungen</a>
      <button type="button" class="btn btn-outline-danger" (click)="openLeave()">Verlassen</button>
    </div>
    @switch (state().kind) {
      @case ('loading') {
        <div class="d-flex justify-content-center py-5">
          <div class="spinner-border" role="status">
            <span class="visually-hidden">Lädt …</span>
          </div>
        </div>
      }
      @case ('notFound') {
        <p data-testid="not-found">Veranstaltung nicht gefunden.</p>
      }
      @case ('forbidden') {
        <p data-testid="forbidden">Du nimmst an dieser Veranstaltung nicht teil.</p>
      }
      @case ('failed') {
        <div class="alert alert-danger" role="alert">
          <p>Die Veranstaltung konnte nicht geladen werden.</p>
          <button type="button" class="btn btn-outline-light" (click)="retry()">
            Erneut versuchen
          </button>
        </div>
      }
      @case ('ready') {
        @let lanParty = readyLanParty();
        @let me = myUserId();
        @if (lanParty && me) {
          <app-lan-party-details-view
            [lanParty]="lanParty"
            [currentUserId]="me"
            [votingSending]="votingSending()"
            (toggleVoting)="toggleVoting($event)"
          />
        }
      }
    }
  `,
})
export class LanPartyDetails {
  private readonly store = inject(LanPartyDetailsStore);
  private readonly live = inject(LiveService);
  private readonly currentUser = inject(CurrentUserService);
  private readonly router = inject(Router);
  private readonly modal = inject(NgbModal);
  private readonly injector = inject(Injector);
  private readonly lanPartyId = toSignal(
    inject(ActivatedRoute).paramMap.pipe(map((params) => params.get('id') ?? '')),
    { requireSync: true },
  );

  protected readonly state = this.store.state;
  protected readonly votingSending = this.store.votingSending;
  /** Eigene Id aus `/me`. Die Shell zeigt Features nur bei `ready`, `null` kommt hier nicht vor. */
  protected readonly myUserId = computed(() => this.currentUser.user()?.id ?? null);

  constructor() {
    // Beim Öffnen und bei jedem Wechsel der Id: erst der Gruppe beitreten, dann laden, damit kein Signal
    // dazwischen verloren geht (Annahme 1 in #155). Die Aufräumfunktion läuft beim nächsten Wechsel und
    // beim Zerstören der Seite und verlässt die Gruppe (A21).
    // `untracked`: `load` liest den Zustand, der Effekt soll nur auf die Id reagieren.
    effect((onCleanup) => {
      const lanPartyId = this.lanPartyId();
      untracked(() => void this.joinThenLoad(lanPartyId));
      onCleanup(() => void this.live.leaveLanParty(lanPartyId));
    });
  }

  protected readonly readyLanParty = computed(() => {
    const state = this.state();
    return state.kind === 'ready' ? state.lanParty : null;
  });

  protected retry(): void {
    void this.store.load(this.lanPartyId());
  }

  /**
   * Öffnet „Veranstaltung verlassen“. Der Injector der Seite reicht ihren Store an den Dialog weiter.
   * Während gesendet wird, lässt sich der Dialog nicht per Esc oder Hintergrund schließen.
   * Nach Erfolg: Hub-Gruppe verlassen und zur Liste springen (Entscheidung 1 in #155).
   */
  protected openLeave(): void {
    const lanPartyId = this.lanPartyId();
    const ref: NgbModalRef = this.modal.open(LeaveLanPartyDialog, {
      injector: this.injector,
      ariaLabelledBy: 'leave-lan-party-dialog-title',
      beforeDismiss: () => !(ref.componentInstance as LeaveLanPartyDialog).sending(),
    });
    ref.result.then(
      () => {
        void this.live.leaveLanParty(lanPartyId);
        void this.router.navigate(['/veranstaltungen']);
      },
      () => undefined,
    );
  }

  /** Öffnet oder schließt die Abstimmung. Den neuen Status bringt `LanPartyChanged` (A7). */
  protected toggleVoting(direction: VotingDirection): void {
    void (direction === 'open' ? this.store.openVoting() : this.store.closeVoting());
  }

  private async joinThenLoad(lanPartyId: string): Promise<void> {
    await this.live.joinLanParty(lanPartyId);
    await this.store.load(lanPartyId);
  }
}
