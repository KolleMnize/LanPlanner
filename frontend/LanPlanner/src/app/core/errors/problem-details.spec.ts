import { HttpErrorResponse } from '@angular/common/http';
import { readProblem } from './problem-details';

describe('readProblem', () => {
  it('readProblem_SingleError_ReadsCodeFromTitleAndTextFromDetail', () => {
    const error = new HttpErrorResponse({
      status: 409,
      error: { title: 'User.NameAlreadyTaken', detail: 'Name ist vergeben.', status: 409 },
    });

    expect(readProblem(error)).toEqual({
      status: 409,
      code: 'User.NameAlreadyTaken',
      message: 'Name ist vergeben.',
    });
  });

  it('readProblem_SeveralErrors_ReadsFirstOfErrorsArray', () => {
    const error = new HttpErrorResponse({
      status: 400,
      error: {
        title: 'Es sind mehrere Fehler aufgetreten',
        errors: [
          { code: 'User.NameEmpty', message: 'Name fehlt.' },
          { code: 'User.NameTooLong', message: 'Name zu lang.' },
        ],
      },
    });

    expect(readProblem(error)).toEqual({
      status: 400,
      code: 'User.NameEmpty',
      message: 'Name fehlt.',
    });
  });

  it('readProblem_ProblemDetailsAsText_ReadsCodeAndText', () => {
    const error = new HttpErrorResponse({
      status: 409,
      error: JSON.stringify({ title: 'LanParty.Ended', detail: 'Schon beendet.', status: 409 }),
    });

    expect(readProblem(error)).toEqual({
      status: 409,
      code: 'LanParty.Ended',
      message: 'Schon beendet.',
    });
  });

  it('readProblem_NoProblemDetailsBody_ReturnsNullCode', () => {
    const error = new HttpErrorResponse({ status: 502, error: 'Bad Gateway' });

    expect(readProblem(error)).toEqual({ status: 502, code: null, message: null });
  });

  it('readProblem_ModelStateErrorsObject_ReturnsNullCode', () => {
    const error = new HttpErrorResponse({
      status: 400,
      error: { title: 'One or more validation errors occurred.', errors: { Name: ['required'] } },
    });

    expect(readProblem(error)).toEqual({ status: 400, code: null, message: null });
  });

  it('readProblem_NotAnHttpError_ReturnsStatusZero', () => {
    expect(readProblem(new Error('boom'))).toEqual({ status: 0, code: null, message: null });
  });
});
