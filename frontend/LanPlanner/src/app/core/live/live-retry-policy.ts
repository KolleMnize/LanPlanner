import { IRetryPolicy, RetryContext } from '@microsoft/signalr';

/** Wartezeiten der ersten Versuche in Millisekunden; danach gilt die letzte immer wieder. */
const DELAYS_MS = [0, 2_000, 10_000, 30_000];

/**
 * Wartezeiten für den Reconnect der Live-Verbindung (Entscheidung 2 in #140):
 * 0 s, 2 s, 10 s, 30 s, danach alle 30 s. Gibt nie auf, liefert also nie `null`.
 */
export class LiveRetryPolicy implements IRetryPolicy {
  nextRetryDelayInMilliseconds(context: Pick<RetryContext, 'previousRetryCount'>): number {
    const index = Math.min(context.previousRetryCount, DELAYS_MS.length - 1);
    return DELAYS_MS[index];
  }
}
