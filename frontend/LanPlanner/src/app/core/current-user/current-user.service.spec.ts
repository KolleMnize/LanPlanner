import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { UserDto } from '../../api/models';
import { ErrorService } from '../errors/error.service';
import { CurrentUserService } from './current-user.service';

const ME_URL = '/api/users/me';
const alice: UserDto = {
  id: '7d1f6b1e-0000-4000-8000-000000000001',
  name: 'Alice',
  isAdmin: false,
};

describe('CurrentUserService', () => {
  let service: CurrentUserService;
  let http: HttpTestingController;
  let errors: ErrorService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(CurrentUserService);
    http = TestBed.inject(HttpTestingController);
    errors = TestBed.inject(ErrorService);
  });

  afterEach(() => http.verify());

  /** Startet `load()`, beantwortet den Aufruf und wartet auf das Ende. */
  async function loadWith(
    body: object | null,
    status: number,
    statusText = 'Error',
  ): Promise<void> {
    const done = service.load();
    http.expectOne({ method: 'GET', url: ME_URL }).flush(body, { status, statusText });
    await done;
  }

  async function registerWith(
    name: string,
    body: object | null,
    status: number,
    statusText = 'Error',
  ) {
    const done = service.register(name);
    const request = http.expectOne({ method: 'POST', url: ME_URL });
    expect(request.request.body).toEqual({ name });
    request.flush(body, { status, statusText });
    return done;
  }

  it('load_Ok_SetsReadyWithUser', async () => {
    await loadWith({ user: alice }, 200, 'OK');

    expect(service.state()).toEqual({ kind: 'ready', user: alice });
    expect(service.user()).toEqual(alice);
  });

  it('load_Unauthorized_SetsUnauthenticated', async () => {
    await loadWith(null, 401);

    expect(service.state()).toEqual({ kind: 'unauthenticated' });
    expect(errors.messages()).toEqual([]);
  });

  it('load_ActorNotRegistered_SetsUnregistered', async () => {
    await loadWith({ title: 'User.ActorNotRegistered', detail: 'Nicht registriert.' }, 403);

    expect(service.state()).toEqual({ kind: 'unregistered' });
    expect(service.user()).toBeNull();
    expect(errors.messages()).toEqual([]);
  });

  it('load_ServerError_SetsFailedAndShowsToast', async () => {
    await loadWith({ title: 'User.Unexpected', detail: 'Datenbank weg.' }, 500);

    expect(service.state()).toEqual({ kind: 'failed' });
    expect(errors.messages().map((m) => m.text)).toEqual(['Datenbank weg.']);
  });

  it('load_ForbiddenOtherCode_SetsFailedAndShowsToast', async () => {
    await loadWith({ title: 'User.ActorNotAuthenticated', detail: 'Kein Recht.' }, 403);

    expect(service.state()).toEqual({ kind: 'failed' });
    expect(errors.messages().map((m) => m.text)).toEqual(['Kein Recht.']);
  });

  it('register_ValidationError_ReturnsProblemWithoutToast', async () => {
    await loadWith({ title: 'User.ActorNotRegistered' }, 403);

    const problem = await registerWith(
      'Alice',
      { title: 'User.NameInvalid', detail: 'Name ist ungültig.' },
      400,
    );

    expect(problem).toEqual({
      status: 400,
      code: 'User.NameInvalid',
      message: 'Name ist ungültig.',
    });
    expect(service.state()).toEqual({ kind: 'unregistered' });
    expect(errors.messages()).toEqual([]);
  });

  it('register_Ok_SetsReadyAndReturnsNull', async () => {
    await loadWith({ title: 'User.ActorNotRegistered' }, 403);

    const problem = await registerWith('Alice', { user: alice }, 200, 'OK');

    expect(problem).toBeNull();
    expect(service.state()).toEqual({ kind: 'ready', user: alice });
  });

  it('register_NameAlreadyTaken_ReturnsProblemKeepsUnregisteredWithoutToast', async () => {
    await loadWith({ title: 'User.ActorNotRegistered' }, 403);

    const problem = await registerWith(
      'Alice',
      { title: 'User.NameAlreadyTaken', detail: 'Name ist vergeben.' },
      409,
    );

    expect(problem).toEqual({
      status: 409,
      code: 'User.NameAlreadyTaken',
      message: 'Name ist vergeben.',
    });
    expect(service.state()).toEqual({ kind: 'unregistered' });
    expect(errors.messages()).toEqual([]);
  });

  it('register_ServerError_ReturnsProblemAndShowsToast', async () => {
    await loadWith({ title: 'User.ActorNotRegistered' }, 403);

    const problem = await registerWith(
      'Alice',
      { title: 'User.Unexpected', detail: 'Kaputt.' },
      500,
    );

    expect(problem?.status).toBe(500);
    expect(service.state()).toEqual({ kind: 'unregistered' });
    expect(errors.messages().map((m) => m.text)).toEqual(['Kaputt.']);
  });
});
