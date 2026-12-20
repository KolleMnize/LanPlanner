import { HttpErrorResponse } from '@angular/common/http';

/** Das Wichtigste aus einer Fehlerantwort des Backends (ProblemDetails, RFC 9457). */
export interface Problem {
  /** HTTP-Status; `0` bei Netzwerkfehlern oder wenn der Fehler keine HTTP-Antwort ist. */
  status: number;
  /** Fehlercode wie `User.NameAlreadyTaken`, `null` ohne ProblemDetails-Body. */
  code: string | null;
  /** Fehlertext aus dem Backend, `null` ohne ProblemDetails-Body. */
  message: string | null;
}

/**
 * Liest Code und Text aus einem Fehler.
 *
 * Das Backend liefert zwei Formen (siehe `ErrorOrExtensions.cs`):
 * - ein Fehler: Code in `title`, Text in `detail`
 * - mehrere Fehler: `errors[]` mit `{ code, message }`, hier zählt der erste
 *
 * Bei Endpunkten ohne Antwort-Body (204) fordert der generierte Client Text an. Dann kommt auch der
 * Fehler-Body als Text und wird hier als JSON gelesen.
 */
export function readProblem(error: unknown): Problem {
  if (!(error instanceof HttpErrorResponse)) {
    return { status: 0, code: null, message: null };
  }

  const body = parseIfText(error.error);
  if (!isObject(body)) {
    return { status: error.status, code: null, message: null };
  }

  const errors = body['errors'];
  if (Array.isArray(errors) && errors.length > 0 && isObject(errors[0])) {
    return {
      status: error.status,
      code: asString(errors[0]['code']),
      message: asString(errors[0]['message']),
    };
  }

  // ASP.NET-ModelState (`errors` als Objekt): `title` ist ein englischer Satz, kein Fehlercode.
  if (isObject(errors) && !Array.isArray(errors)) {
    return { status: error.status, code: null, message: asString(body['detail']) };
  }

  return {
    status: error.status,
    code: asString(body['title']),
    message: asString(body['detail']),
  };
}

/** Liest einen Text als JSON. Kein gültiges JSON (z. B. „Bad Gateway“): der Text bleibt, wie er ist. */
function parseIfText(body: unknown): unknown {
  if (typeof body !== 'string') {
    return body;
  }
  try {
    return JSON.parse(body) as unknown;
  } catch {
    return body;
  }
}

function isObject(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null;
}

function asString(value: unknown): string | null {
  return typeof value === 'string' ? value : null;
}
