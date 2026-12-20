import { computed, inject, Service, signal } from '@angular/core';
import { Api } from '../../api/api';
import { getCurrentUser, registerUser } from '../../api/functions';
import { UserDto } from '../../api/models';
import { ErrorService } from '../errors/error.service';
import { Problem, readProblem } from '../errors/problem-details';

/** Zustand des angemeldeten Gamers, aus `GET api/users/me`. */
export type CurrentUserState =
  | { kind: 'loading' }
  | { kind: 'unauthenticated' }
  | { kind: 'unregistered' }
  | { kind: 'ready'; user: UserDto }
  | { kind: 'failed' };

/**
 * Lädt den angemeldeten Gamer und registriert ihn beim ersten Login (A18).
 * Das Token setzt Cloudflare bzw. lokal der Proxy (A17), das Frontend kennt es nicht.
 */
@Service()
export class CurrentUserService {
  private readonly api = inject(Api);
  private readonly errors = inject(ErrorService);
  private readonly _state = signal<CurrentUserState>({ kind: 'loading' });

  readonly state = this._state.asReadonly();
  readonly user = computed(() => {
    const state = this._state();
    return state.kind === 'ready' ? state.user : null;
  });

  async load(): Promise<void> {
    this._state.set({ kind: 'loading' });
    try {
      const result = await this.api.invoke(getCurrentUser);
      this._state.set({ kind: 'ready', user: result.user });
    } catch (error) {
      const problem = readProblem(error);
      if (problem.status === 401) {
        this._state.set({ kind: 'unauthenticated' });
      } else if (problem.status === 403 && problem.code === 'User.ActorNotRegistered') {
        this._state.set({ kind: 'unregistered' });
      } else {
        this._state.set({ kind: 'failed' });
        this.errors.show(problem);
      }
    }
  }

  /**
   * Registriert den Gamer mit `name`.
   * @returns `null` bei Erfolg, sonst das Problem. Fachliche Fehler (400, 409) gehören ans Feld
   *   und erzeugen keinen Toast; alle anderen erscheinen zusätzlich als Toast.
   */
  async register(name: string): Promise<Problem | null> {
    try {
      const result = await this.api.invoke(registerUser, { body: { name } });
      this._state.set({ kind: 'ready', user: result.user });
      return null;
    } catch (error) {
      const problem = readProblem(error);
      if (problem.status !== 400 && problem.status !== 409) {
        this.errors.show(problem);
      }
      return problem;
    }
  }
}
