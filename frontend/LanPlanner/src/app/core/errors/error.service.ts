import { Service, signal } from '@angular/core';
import { Problem } from './problem-details';

/** Eine Meldung, die als Toast angezeigt wird. */
export interface ErrorMessage {
  id: number;
  text: string;
}

/** Text, wenn der Fehler keinen lesbaren Text mitbringt (z. B. API nicht erreichbar). */
export const FALLBACK_ERROR_TEXT = 'Unerwarteter Fehler. Bitte versuch es später noch einmal.';

/** Text für `…ConcurrentlyModified` (A22). */
export const CONCURRENTLY_MODIFIED_TEXT = 'Zwischenzeitlich geändert';

/**
 * Zentrale Fehleranzeige (A22). Stores und Services geben hier nur Fehler ab,
 * die sie nicht selbst behandeln. Der Toast-Container zeigt `messages` an.
 */
@Service()
export class ErrorService {
  private readonly _messages = signal<readonly ErrorMessage[]>([]);
  private nextId = 1;

  readonly messages = this._messages.asReadonly();

  show(problem: Problem): void {
    const message: ErrorMessage = { id: this.nextId++, text: textFor(problem) };
    this._messages.update((messages) => [...messages, message]);
  }

  dismiss(id: number): void {
    this._messages.update((messages) => messages.filter((m) => m.id !== id));
  }
}

function textFor(problem: Problem): string {
  if (problem.code?.endsWith('ConcurrentlyModified')) {
    return CONCURRENTLY_MODIFIED_TEXT;
  }
  return problem.message ?? FALLBACK_ERROR_TEXT;
}
