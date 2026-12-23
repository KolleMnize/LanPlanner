import { Component, computed, inject, signal } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { Api } from '../../api/api';
import { getGame, getGameCatalog } from '../../api/functions';
import { GameCatalogItemDto, GameModeDto } from '../../api/models';
import { ErrorService } from '../../core/errors/error.service';
import { readProblem } from '../../core/errors/problem-details';
import { KeepFocus } from '../../core/focus/keep-focus';
import { LanPartyDetailsStore } from './lan-party-details.store';
import { LanPartyProposalsStore } from './lan-party-proposals.store';

/** Laden einer Auswahlliste: läuft, fehlgeschlagen, oder die Einträge. */
type Options<T> = { kind: 'loading' } | { kind: 'failed' } | { kind: 'ready'; items: T[] };

function byName<T extends { name: string }>(items: readonly T[]): T[] {
  return [...items].sort((a, b) => a.name.localeCompare(b.name, 'de', { sensitivity: 'base' }));
}

/**
 * Inhalt des Dialogs „Spielmodus vorschlagen“ (S16, Entscheidung 2 in #160). Wird von der Detailseite als
 * `NgbModal` geöffnet, mit dem Injector der Seite, damit hier deren Stores ankommen.
 * Erst ein Spiel aus dem Katalog wählen, dann einen seiner Modi. Schon vorgeschlagene Modi sind ausgegraut.
 * Erfolg: `close()`. Fehler: `dismiss()`, der Toast kam schon vom Store.
 */
@Component({
  selector: 'app-propose-game-mode-dialog',
  hostDirectives: [KeepFocus],
  template: `
    <form (submit)="send($event)" novalidate>
      <div class="modal-header">
        <h2
          class="modal-title h5"
          id="propose-game-mode-dialog-title"
          tabindex="-1"
          data-focus-fallback
        >
          Spielmodus vorschlagen
        </h2>
        <button
          type="button"
          class="btn-close"
          aria-label="Schließen"
          [disabled]="sending()"
          (click)="cancel()"
        ></button>
      </div>
      <div class="modal-body">
        @switch (games().kind) {
          @case ('loading') {
            <div class="d-flex justify-content-center py-3">
              <div class="spinner-border" role="status">
                <span class="visually-hidden">Lädt …</span>
              </div>
            </div>
          }
          @case ('failed') {
            <div class="alert alert-danger mb-0" role="alert" data-testid="games-failed">
              <p>Der Katalog konnte nicht geladen werden.</p>
              <button
                type="button"
                class="btn btn-outline-light"
                data-focus-key="retry-games"
                (click)="loadGames()"
              >
                Erneut versuchen
              </button>
            </div>
          }
          @case ('ready') {
            @if (gameItems().length === 0) {
              <p class="mb-0" data-testid="games-empty">Noch keine Spiele.</p>
            } @else {
              <div class="mb-3">
                <label for="propose-game" class="form-label">Spiel</label>
                <select
                  #gameSelect
                  id="propose-game"
                  class="form-select"
                  [disabled]="sending()"
                  (change)="selectGame(gameSelect.value)"
                >
                  <option value="" [selected]="selectedGameId() === null">Spiel wählen …</option>
                  @for (game of gameItems(); track game.id) {
                    <option [value]="game.id" [selected]="game.id === selectedGameId()">
                      {{ game.name }}
                    </option>
                  }
                </select>
              </div>
              @if (selectedGameId() !== null) {
                @switch (modes().kind) {
                  @case ('loading') {
                    <div class="d-flex justify-content-center py-3">
                      <div class="spinner-border spinner-border-sm" role="status">
                        <span class="visually-hidden">Lädt …</span>
                      </div>
                    </div>
                  }
                  @case ('failed') {
                    <div class="alert alert-danger mb-0" role="alert" data-testid="modes-failed">
                      <p>Die Modi konnten nicht geladen werden.</p>
                      <button
                        type="button"
                        class="btn btn-outline-light"
                        data-focus-key="retry-modes"
                        (click)="retryModes()"
                      >
                        Erneut versuchen
                      </button>
                    </div>
                  }
                  @case ('ready') {
                    <div>
                      <label for="propose-mode" class="form-label">Modus</label>
                      <select
                        #modeSelect
                        id="propose-mode"
                        class="form-select"
                        [disabled]="sending()"
                        (change)="selectMode(modeSelect.value)"
                      >
                        <option value="" [selected]="selectedModeId() === null">
                          Modus wählen …
                        </option>
                        @for (mode of modeItems(); track mode.id) {
                          @let proposed = isProposed(mode.id);
                          <option
                            [value]="mode.id"
                            [disabled]="proposed"
                            [selected]="mode.id === selectedModeId()"
                          >
                            {{ mode.name }}{{ proposed ? ' (schon vorgeschlagen)' : '' }}
                          </option>
                        }
                      </select>
                    </div>
                  }
                }
              }
            }
          }
        }
      </div>
      <div class="modal-footer">
        <button
          type="button"
          class="btn btn-outline-light"
          [disabled]="sending()"
          (click)="cancel()"
        >
          Abbrechen
        </button>
        <button
          type="submit"
          data-focus-key="submit"
          class="btn btn-primary"
          [disabled]="!canSend()"
        >
          Vorschlagen
        </button>
      </div>
    </form>
  `,
})
export class ProposeGameModeDialog {
  private readonly api = inject(Api);
  private readonly errors = inject(ErrorService);
  private readonly proposals = inject(LanPartyProposalsStore);
  private readonly details = inject(LanPartyDetailsStore);
  private readonly activeModal = inject(NgbActiveModal);

  protected readonly games = signal<Options<GameCatalogItemDto>>({ kind: 'loading' });
  protected readonly modes = signal<Options<GameModeDto>>({ kind: 'loading' });
  protected readonly selectedGameId = signal<string | null>(null);
  protected readonly selectedModeId = signal<string | null>(null);
  private readonly _sending = signal(false);
  /** Ob gerade gesendet wird. Öffentlich, damit die Seite Esc/Hintergrund dann sperren kann. */
  readonly sending = this._sending.asReadonly();
  /** Nummer der jüngsten Modus-Anfrage. Antworten zu einem früher gewählten Spiel werden verworfen. */
  private latestModesRequest = 0;

  protected readonly gameItems = computed(() => {
    const games = this.games();
    return games.kind === 'ready' ? games.items : [];
  });

  protected readonly modeItems = computed(() => {
    const modes = this.modes();
    return modes.kind === 'ready' ? modes.items : [];
  });

  /** Schon vorgeschlagene Modi aus den Details; aktualisiert sich mit `LanPartyChanged`. */
  private readonly proposedIds = computed(() => {
    const state = this.details.state();
    return new Set(state.kind === 'ready' ? state.lanParty.proposedGameModeIds : []);
  });

  protected readonly canSend = computed(() => {
    const modeId = this.selectedModeId();
    return modeId !== null && !this.proposedIds().has(modeId) && !this.sending();
  });

  constructor() {
    void this.loadGames();
  }

  protected isProposed(gameModeId: string): boolean {
    return this.proposedIds().has(gameModeId);
  }

  protected selectGame(gameId: string): void {
    this.selectedModeId.set(null);
    if (gameId === '') {
      this.selectedGameId.set(null);
      return;
    }
    this.selectedGameId.set(gameId);
    void this.loadModes(gameId);
  }

  protected selectMode(gameModeId: string): void {
    this.selectedModeId.set(gameModeId === '' ? null : gameModeId);
  }

  protected cancel(): void {
    this.activeModal.dismiss();
  }

  protected async send(event: Event): Promise<void> {
    event.preventDefault();
    const gameModeId = this.selectedModeId();
    if (!this.canSend() || gameModeId === null) {
      return;
    }
    this._sending.set(true);
    let proposed: boolean;
    try {
      proposed = await this.proposals.propose(gameModeId);
    } finally {
      // Auch bei einem unerwarteten Fehler wieder freigeben, sonst bleibt der Dialog gesperrt.
      this._sending.set(false);
    }

    if (proposed) {
      this.activeModal.close();
    } else {
      this.activeModal.dismiss();
    }
  }

  /** Lädt die Modi des gewählten Spiels nach einem Fehler noch einmal. */
  protected retryModes(): void {
    const gameId = this.selectedGameId();
    if (gameId !== null) {
      void this.loadModes(gameId);
    }
  }

  protected async loadGames(): Promise<void> {
    this.games.set({ kind: 'loading' });
    try {
      const result = await this.api.invoke(getGameCatalog);
      this.games.set({ kind: 'ready', items: byName(result.games) });
    } catch (error) {
      this.errors.show(readProblem(error));
      this.games.set({ kind: 'failed' });
    }
  }

  private async loadModes(gameId: string): Promise<void> {
    const request = ++this.latestModesRequest;
    this.modes.set({ kind: 'loading' });
    try {
      const result = await this.api.invoke(getGame, { id: gameId });
      if (request !== this.latestModesRequest) {
        return;
      }
      this.modes.set({ kind: 'ready', items: byName(result.game.gameModes) });
    } catch (error) {
      if (request !== this.latestModesRequest) {
        return;
      }
      this.errors.show(readProblem(error));
      this.modes.set({ kind: 'failed' });
    }
  }
}
