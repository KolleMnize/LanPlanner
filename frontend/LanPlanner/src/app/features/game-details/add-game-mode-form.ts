import {
  Component,
  computed,
  DOCUMENT,
  ElementRef,
  inject,
  input,
  linkedSignal,
  output,
  signal,
} from '@angular/core';
import { form, FormField, maxLength, min, required, validate } from '@angular/forms/signals';
import { FieldError } from '../catalog/catalog.store';

/** Höchstlänge des Modusnamens, wie `GameModeName.MaxLength` im Backend. */
export const MAX_GAME_MODE_NAME_LENGTH = 50;

/** Eingaben für einen neuen Modus. */
export interface NewGameMode {
  name: string;
  maxPlayers: number;
}

function emptyModel(): { name: string; maxPlayers: number | null } {
  return { name: '', maxPlayers: 1 };
}

/**
 * Formular „Modus hinzufügen“ unter der Modus-Tabelle (S10). Sendet nicht selbst, sondern gibt `add` aus.
 * Ein Fehler vom Backend kommt über `fieldError`, erscheint am passenden Feld und verschwindet bei der nächsten Eingabe.
 * Die Seite ruft nach Erfolg `reset()`.
 */
@Component({
  selector: 'app-add-game-mode-form',
  imports: [FormField],
  template: `
    <form (submit)="send($event)" novalidate aria-labelledby="add-mode-heading">
      <h3 id="add-mode-heading" class="h6">Modus hinzufügen</h3>
      <div class="row g-2 align-items-start">
        <div class="col-sm-6">
          <label for="add-mode-name" class="form-label">Name</label>
          <input
            id="add-mode-name"
            type="text"
            class="form-control"
            autocomplete="off"
            [formField]="modeForm.name"
            [class.is-invalid]="shownNameError()"
            [attr.aria-invalid]="shownNameError() ? 'true' : null"
            [attr.aria-describedby]="
              shownNameError() ? 'add-mode-name-error' : 'add-mode-name-hint'
            "
            (input)="shownNameError.set(null)"
          />
          @if (shownNameError(); as error) {
            <div id="add-mode-name-error" class="invalid-feedback">{{ error }}</div>
          } @else {
            <div id="add-mode-name-hint" class="form-text">Höchstens {{ maxLength }} Zeichen.</div>
          }
        </div>
        <div class="col-sm-3">
          <label for="add-mode-max-players" class="form-label">Spieleranzahl</label>
          <input
            id="add-mode-max-players"
            type="number"
            class="form-control"
            step="1"
            [formField]="modeForm.maxPlayers"
            [class.is-invalid]="shownMaxPlayersError()"
            [attr.aria-invalid]="shownMaxPlayersError() ? 'true' : null"
            [attr.aria-describedby]="
              shownMaxPlayersError() ? 'add-mode-max-players-error' : 'add-mode-max-players-hint'
            "
            (input)="shownMaxPlayersError.set(null)"
          />
          @if (shownMaxPlayersError(); as error) {
            <div id="add-mode-max-players-error" class="invalid-feedback">{{ error }}</div>
          } @else {
            <div id="add-mode-max-players-hint" class="form-text">Mindestens 1.</div>
          }
        </div>
        <div class="col-sm-3 align-self-sm-center">
          <button
            type="submit"
            data-focus-key="submit"
            class="btn btn-primary w-100"
            [disabled]="!canSend()"
          >
            Hinzufügen
          </button>
        </div>
      </div>
    </form>
  `,
})
export class AddGameModeForm {
  private readonly document = inject(DOCUMENT);
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef).nativeElement;

  /** Jedes Mal ein neues Objekt, damit derselbe Fehler nach einer Eingabe wieder erscheint. */
  readonly fieldError = input<FieldError | null>(null);
  readonly sending = input(false);
  readonly add = output<NewGameMode>();

  protected readonly maxLength = MAX_GAME_MODE_NAME_LENGTH;
  protected readonly model = signal(emptyModel());
  protected readonly modeForm = form(this.model, (path) => {
    required(path.name);
    maxLength(path.name, MAX_GAME_MODE_NAME_LENGTH);
    required(path.maxPlayers);
    min(path.maxPlayers, 1);
    validate(path.maxPlayers, ({ value }) => {
      const maxPlayers = value();
      return maxPlayers === null || Number.isInteger(maxPlayers) ? null : { kind: 'integer' };
    });
  });
  /** Angezeigte Fehler: folgen `fieldError`, verschwinden aber schon bei der nächsten Eingabe. */
  protected readonly shownNameError = linkedSignal(() => this.textFor('name'));
  protected readonly shownMaxPlayersError = linkedSignal(() => this.textFor('maxPlayers'));
  protected readonly canSend = computed(() => this.modeForm().valid() && !this.sending());

  /**
   * Leert das Formular: Name leer, Spieleranzahl 1. Der Fokus geht auf den Namen, außer der Gamer ist
   * während des Aufrufs schon woanders hingegangen.
   */
  reset(): void {
    this.modeForm().reset(emptyModel());
    // „Hinzufügen“ ist jetzt gesperrt und kann den Fokus nicht halten.
    const active = this.document.activeElement;
    if (active === null || active === this.document.body || this.host.contains(active)) {
      this.modeForm.name().focusBoundControl();
    }
  }

  private textFor(field: FieldError['field']): string | null {
    const error = this.fieldError();
    return error?.field === field ? error.text : null;
  }

  protected send(event: Event): void {
    event.preventDefault();
    const { name, maxPlayers } = this.model();
    if (!this.canSend() || maxPlayers === null) {
      return;
    }
    this.add.emit({ name, maxPlayers });
  }
}
