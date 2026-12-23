import { afterEveryRender, Directive, DOCUMENT, ElementRef, inject } from '@angular/core';

/**
 * Hält den Tastaturfokus in einem Abschnitt, wenn der geklickte Knopf gesperrt, ersetzt oder entfernt wird
 * (S20, #188). Der Browser setzt den Fokus dann auf `body`, und wer mit der Tastatur arbeitet, fängt oben
 * auf der Seite wieder an.
 *
 * - `data-focus-key` am Knopf: Der Fokus kehrt zu dem Knopf mit diesem Schlüssel zurück. Ersetzt ein Knopf
 *   den anderen („Ernennen“ → „Entlassen“), tragen beide denselben Schlüssel.
 * - `data-focus-fallback` an der Überschrift (mit `tabindex="-1"`): Ziel, wenn es den Knopf nicht mehr gibt.
 *
 * Seiten und Dialoge binden sie über `hostDirectives` ein, Abschnitte über `appKeepFocus`. Liegen Abschnitte
 * ineinander, ist nur der innerste um den Knopf zuständig.
 */
@Directive({
  selector: '[appKeepFocus]',
  host: {
    'data-keep-focus': '',
    '(click)': 'remember($event)',
    '(document:focusin)': 'forgetIfElsewhere($event)',
    '(document:pointerdown)': 'forgetIfElsewhere($event)',
  },
})
export class KeepFocus {
  private readonly document = inject(DOCUMENT);
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef).nativeElement;
  /** Schlüssel des zuletzt geklickten Knopfs, bis der Gamer selbst woanders hingeht. */
  private key: string | null = null;

  constructor() {
    afterEveryRender({ mixedReadWrite: () => this.restore() });
  }

  protected remember(event: Event): void {
    const button = keyedElementOf(event.target);
    if (
      button !== null &&
      button === this.document.activeElement &&
      button.closest('[data-keep-focus]') === this.host
    ) {
      this.key = button.dataset['focusKey'] ?? null;
    }
  }

  /** Ein Dialog über dem Abschnitt zählt nicht als „woanders“: Er gehört zur Aktion und schließt sich danach wieder. */
  protected forgetIfElsewhere(event: Event): void {
    const target = event.target;
    const dialog = target instanceof Element ? target.closest('ngb-modal-window') : null;
    if (dialog !== null && !dialog.contains(this.host)) {
      return;
    }
    if (keyedElementOf(target)?.dataset['focusKey'] !== this.key) {
      this.key = null;
    }
  }

  private restore(): void {
    if (this.key === null) {
      return;
    }
    const active = this.document.activeElement;
    if (active !== null && active !== this.document.body) {
      return;
    }
    const buttons = Array.from(this.host.querySelectorAll<HTMLElement>('[data-focus-key]'));
    const button = buttons.find((candidate) => candidate.dataset['focusKey'] === this.key);
    if (button === undefined) {
      this.host.querySelector<HTMLElement>('[data-focus-fallback]')?.focus();
    } else if (!button.matches(':disabled')) {
      button.focus();
    }
    // Nur gesperrt: warten, das nächste Rendern gibt den Knopf wieder frei.
  }
}

function keyedElementOf(target: EventTarget | null): HTMLElement | null {
  return target instanceof Element ? target.closest<HTMLElement>('[data-focus-key]') : null;
}
