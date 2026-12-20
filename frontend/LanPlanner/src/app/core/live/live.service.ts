import { inject, InjectionToken, Service } from '@angular/core';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { LiveRetryPolicy } from './live-retry-policy';

/** Adresse des Hubs im Backend (`LiveHub`). */
export const LIVE_HUB_URL = '/api/hubs/live';

/** Der Teil der `HubConnection`, den `LiveService` braucht. Tests setzen hier einen Fake ein. */
export type LiveConnection = Pick<HubConnection, 'on' | 'onreconnected' | 'onclose' | 'start'>;

/** Baut die Verbindung zum Hub. Tests ersetzen das Token durch eine Fake-Verbindung. */
export const LIVE_CONNECTION_FACTORY = new InjectionToken<() => LiveConnection>(
  'LIVE_CONNECTION_FACTORY',
  {
    providedIn: 'root',
    factory: () => () =>
      new HubConnectionBuilder()
        .withUrl(LIVE_HUB_URL)
        .withAutomaticReconnect(new LiveRetryPolicy())
        .build(),
  },
);

/**
 * Die eine Live-Verbindung der Sitzung (Entscheidung 1 in #140, A7, F27).
 * Der Hub sendet nur Signale; Abonnenten laden daraufhin selbst neu.
 * Fehler der Verbindung landen nur in der Konsole, nie als Toast (Annahme 4).
 */
@Service()
export class LiveService {
  private readonly createConnection = inject(LIVE_CONNECTION_FACTORY);
  private readonly retryPolicy = new LiveRetryPolicy();
  private readonly catalogChangedHandlers = new Set<(gameId: string) => void>();
  private readonly reconnectedHandlers = new Set<() => void>();
  private started: Promise<void> | null = null;
  /** Läuft gerade eine Startschleife? Verhindert zwei parallele Schleifen nach `onclose`. */
  private starting = false;

  /**
   * Baut die Verbindung und startet sie. Weitere Aufrufe tun nichts.
   * Scheitert der Start, wird er mit den Wartezeiten der `LiveRetryPolicy` wiederholt, ohne aufzugeben.
   */
  start(): Promise<void> {
    this.started ??= this.connect();
    return this.started;
  }

  /** @returns Funktion zum Abmelden */
  onCatalogChanged(handler: (gameId: string) => void): () => void {
    this.catalogChangedHandlers.add(handler);
    return () => this.catalogChangedHandlers.delete(handler);
  }

  /** @returns Funktion zum Abmelden */
  onReconnected(handler: () => void): () => void {
    this.reconnectedHandlers.add(handler);
    return () => this.reconnectedHandlers.delete(handler);
  }

  private async connect(): Promise<void> {
    const connection = this.createConnection();
    connection.on('CatalogChanged', (gameId: string) =>
      this.catalogChangedHandlers.forEach((handler) => handler(gameId)),
    );
    connection.onreconnected(() => this.notifyReconnected());
    // `onclose` feuert, wenn die Verbindung endgültig zu ist und das automatische Reconnect nicht greift
    // (z. B. Server schließt ohne `allowReconnect`). Dann selbst neu starten, ohne aufzugeben (Entscheidung 2).
    connection.onclose((error) => {
      console.error('Live-Verbindung wurde geschlossen.', error);
      if (!this.starting) {
        void this.startWithRetry(connection).then(() => this.notifyReconnected());
      }
    });

    await this.startWithRetry(connection);
  }

  /** Startet die Verbindung und wiederholt den Start mit den Wartezeiten der `LiveRetryPolicy`. */
  private async startWithRetry(connection: LiveConnection): Promise<void> {
    this.starting = true;
    try {
      for (let previousRetryCount = 0; ; previousRetryCount++) {
        try {
          await connection.start();
          return;
        } catch (error) {
          console.error('Live-Verbindung konnte nicht starten.', error);
          const delay = this.retryPolicy.nextRetryDelayInMilliseconds({ previousRetryCount });
          await new Promise((resolve) => setTimeout(resolve, delay));
        }
      }
    } finally {
      this.starting = false;
    }
  }

  /** Nach einem Neuaufbau laden Abonnenten neu, damit verpasste Signale nicht verloren gehen (F27). */
  private notifyReconnected(): void {
    this.reconnectedHandlers.forEach((handler) => handler());
  }
}
