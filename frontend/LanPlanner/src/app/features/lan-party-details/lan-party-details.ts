import { Component, computed, effect, inject, Injector, untracked } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NgbModal, NgbModalRef } from '@ng-bootstrap/ng-bootstrap';
import { map } from 'rxjs';
import { LanPartyDto } from '../../api/models';
import { CurrentUserService } from '../../core/current-user/current-user.service';
import { KeepFocus } from '../../core/focus/keep-focus';
import { LiveService } from '../../core/live/live.service';
import {
  ConfirmModerationDialog,
  MODERATION_TARGET,
  MODERATION_TITLE_ID,
  ModerationTarget,
} from './confirm-moderation-dialog';
import {
  EDIT_LAN_PARTY_TARGET,
  EDIT_LAN_PARTY_TITLE_ID,
  EditLanPartyDialog,
  EditLanPartyTarget,
} from './edit-lan-party-dialog';
import { LanPartyDetailsView } from './lan-party-details-view';
import { isModerator, LanPartyDetailsStore, VotingDirection } from './lan-party-details.store';
import { LanPartyProposalList, VoteRequest } from './lan-party-proposal-list';
import { LanPartyProposalsStore } from './lan-party-proposals.store';
import { LeaveLanPartyDialog } from './leave-lan-party-dialog';
import { ProposeGameModeDialog } from './propose-game-mode-dialog';

/**
 * Seite „Veranstaltungsdetails“ (`veranstaltungen/:id`). Solange sie offen ist, ist der Client in der
 * Hub-Gruppe der Veranstaltung; beide Stores laden bei `LanPartyChanged` von selbst neu (A7, A21).
 * Unter den Details stehen die Vorschläge (S16): vorschlagen bei offener Abstimmung, entfernen nur für
 * Moderatoren (A20).
 */
@Component({
  selector: 'app-lan-party-details',
  imports: [KeepFocus, LanPartyDetailsView, LanPartyProposalList, RouterLink],
  providers: [LanPartyDetailsStore, LanPartyProposalsStore],
  hostDirectives: [KeepFocus],
  template: `
    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
      <a routerLink="/veranstaltungen">Zurück zu den Veranstaltungen</a>
      @if (state().kind !== 'notFound' && state().kind !== 'forbidden') {
        <button type="button" class="btn btn-outline-danger" (click)="openLeave()">
          Verlassen
        </button>
      }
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
          <button
            type="button"
            class="btn btn-outline-light"
            data-focus-key="retry"
            (click)="retry()"
          >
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
            [moderatorBusyId]="moderatorBusyId()"
            (toggleVoting)="toggleVoting($event)"
            (edit)="openEdit(lanParty)"
            (appoint)="appointModerator($event)"
            (dismiss)="dismissModerator($event)"
            (end)="openEnd(lanParty)"
          />
          <section class="mt-4" appKeepFocus aria-labelledby="proposals-heading">
            <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
              <h2 id="proposals-heading" class="h5 mb-0" tabindex="-1" data-focus-fallback>
                Vorschläge
              </h2>
              @if (canPropose()) {
                <button
                  type="button"
                  class="btn btn-primary"
                  data-testid="propose"
                  (click)="openPropose()"
                >
                  Vorschlagen
                </button>
              }
            </div>
            @switch (proposals().kind) {
              @case ('loading') {
                <div class="d-flex justify-content-center py-3">
                  <div class="spinner-border spinner-border-sm" role="status">
                    <span class="visually-hidden">Vorschläge laden …</span>
                  </div>
                </div>
              }
              @case ('failed') {
                <div class="alert alert-danger" role="alert" data-testid="proposals-failed">
                  <p>Die Vorschläge konnten nicht geladen werden.</p>
                  <button
                    type="button"
                    class="btn btn-outline-light"
                    data-focus-key="retry-proposals"
                    (click)="retryProposals()"
                  >
                    Vorschläge erneut laden
                  </button>
                </div>
              }
              @case ('ready') {
                <app-lan-party-proposal-list
                  [entries]="proposalEntries()"
                  [canRemove]="canRemoveProposals()"
                  [removingId]="removingId()"
                  [canVote]="canPropose()"
                  [busyId]="busyId()"
                  (remove)="removeProposal($event)"
                  (vote)="vote($event)"
                  (castVeto)="castVeto($event)"
                  (removeVeto)="removeVeto($event)"
                />
              }
            }
          </section>
        }
      }
    }
  `,
})
export class LanPartyDetails {
  private readonly store = inject(LanPartyDetailsStore);
  private readonly proposalsStore = inject(LanPartyProposalsStore);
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
  protected readonly moderatorBusyId = this.store.moderatorBusyId;
  protected readonly proposals = this.proposalsStore.state;
  protected readonly removingId = this.proposalsStore.removingId;
  protected readonly busyId = this.proposalsStore.busyId;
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

  protected readonly proposalEntries = computed(() => {
    const proposals = this.proposals();
    return proposals.kind === 'ready' ? proposals.entries : [];
  });

  /**
   * Vorschlagen geht nur bei offener Abstimmung einer laufenden Veranstaltung (Annahme 3 in #160).
   * Abstimmen und Veto hängen an derselben Bedingung (Annahme 1 in #164).
   */
  protected readonly canPropose = computed(() => {
    const lanParty = this.readyLanParty();
    return lanParty !== null && lanParty.votingIsOpen && !lanParty.isEnded;
  });

  /** Entfernen wie {@link canPropose}, dazu nur für Moderatoren (A20). */
  protected readonly canRemoveProposals = computed(() => {
    const lanParty = this.readyLanParty();
    const me = this.myUserId();
    return this.canPropose() && lanParty !== null && me !== null && isModerator(lanParty, me);
  });

  protected retry(): void {
    const lanPartyId = this.lanPartyId();
    void this.store.load(lanPartyId);
    void this.proposalsStore.load(lanPartyId);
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

  /**
   * Öffnet „Veranstaltung bearbeiten“. Der eigene Injector gibt dem Dialog die Werte beim Öffnen mit,
   * sein Eltern-Injector den Store der Seite. Während gesendet wird, lässt sich der Dialog nicht per Esc
   * oder Hintergrund schließen. Die neuen Werte bringt `LanPartyChanged` (A7).
   */
  protected openEdit(lanParty: LanPartyDto): void {
    const target: EditLanPartyTarget = {
      name: lanParty.name,
      start: lanParty.start,
      end: lanParty.end,
    };
    const ref: NgbModalRef = this.modal.open(EditLanPartyDialog, {
      injector: Injector.create({
        parent: this.injector,
        providers: [{ provide: EDIT_LAN_PARTY_TARGET, useValue: target }],
      }),
      ariaLabelledBy: EDIT_LAN_PARTY_TITLE_ID,
      beforeDismiss: () => !(ref.componentInstance as EditLanPartyDialog).sending(),
    });
  }

  protected retryProposals(): void {
    void this.proposalsStore.load(this.lanPartyId());
  }

  /**
   * Öffnet „Spielmodus vorschlagen“ mit dem Injector der Seite, damit der Dialog ihre Stores bekommt.
   * Während gesendet wird, lässt er sich nicht per Esc oder Hintergrund schließen. Den neuen Vorschlag
   * bringt `LanPartyChanged` (A7), deshalb ist das Ergebnis egal.
   */
  protected openPropose(): void {
    const ref: NgbModalRef = this.modal.open(ProposeGameModeDialog, {
      injector: this.injector,
      ariaLabelledBy: 'propose-game-mode-dialog-title',
      beforeDismiss: () => !(ref.componentInstance as ProposeGameModeDialog).sending(),
    });
    ref.result.then(
      () => undefined,
      () => undefined,
    );
  }

  /** Entfernt einen Vorschlag ohne Bestätigung (Entscheidung 3 in #160). Neu lädt `LanPartyChanged` (A7). */
  protected removeProposal(gameModeId: string): void {
    void this.proposalsStore.remove(gameModeId);
  }

  /** Stimme abgeben, umdrehen oder entfernen (Entscheidung 1 in #164). Neu lädt `LanPartyChanged` (A7). */
  protected vote(request: VoteRequest): void {
    void this.proposalsStore.vote(request.gameModeId, request.direction);
  }

  /** Veto setzen, ohne Bestätigung (Entscheidung 2 in #164). Neu lädt `LanPartyChanged` (A7). */
  protected castVeto(gameModeId: string): void {
    void this.proposalsStore.castVeto(gameModeId);
  }

  /** Eigenes Veto entfernen. Neu lädt `LanPartyChanged` (A7). */
  protected removeVeto(gameModeId: string): void {
    void this.proposalsStore.removeVeto(gameModeId);
  }

  /** Öffnet oder schließt die Abstimmung. Den neuen Status bringt `LanPartyChanged` (A7). */
  protected toggleVoting(direction: VotingDirection): void {
    void (direction === 'open' ? this.store.openVoting() : this.store.closeVoting());
  }

  /** Ernennt einen Teilnehmer, ohne Bestätigung (Annahme 1 in #183). Neu lädt `LanPartyChanged` (A7). */
  protected appointModerator(userId: string): void {
    void this.store.appointModerator(userId);
  }

  /**
   * Entlässt einen Moderator. Nur bei sich selbst fragt ein Dialog nach, weil man das nicht selbst
   * rückgängig machen kann (Entscheidung 3 in #183). Neu lädt `LanPartyChanged` (A7).
   */
  protected dismissModerator(userId: string): void {
    if (userId === this.myUserId()) {
      this.openModeration({ kind: 'dismissSelf', userId });
    } else {
      void this.store.dismissModerator(userId);
    }
  }

  /** Öffnet „Veranstaltung beenden“ (Entscheidung 2 in #183). Den neuen Status bringt `LanPartyChanged` (A7). */
  protected openEnd(lanParty: LanPartyDto): void {
    this.openModeration({ kind: 'end', name: lanParty.name });
  }

  /** Öffnet die Bestätigung. Injector und Sperre beim Senden wie bei {@link openEdit}. */
  private openModeration(target: ModerationTarget): void {
    const ref: NgbModalRef = this.modal.open(ConfirmModerationDialog, {
      injector: Injector.create({
        parent: this.injector,
        providers: [{ provide: MODERATION_TARGET, useValue: target }],
      }),
      ariaLabelledBy: MODERATION_TITLE_ID,
      beforeDismiss: () => !(ref.componentInstance as ConfirmModerationDialog).sending(),
    });
  }

  private async joinThenLoad(lanPartyId: string): Promise<void> {
    await this.live.joinLanParty(lanPartyId);
    // Beide Anfragen gleichzeitig; jeder Store behandelt seine Fehler selbst.
    await Promise.all([this.store.load(lanPartyId), this.proposalsStore.load(lanPartyId)]);
  }
}
