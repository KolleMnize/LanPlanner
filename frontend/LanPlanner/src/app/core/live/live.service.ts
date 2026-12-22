import { inject, InjectionToken, Service } from '@angular/core';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { LiveRetryPolicy } from './live-retry-policy';

/** Adresse des Hubs im Backend (`LiveHub`). */
export const LIVE_HUB_URL = '/api/hubs/live';

/** Der Teil der `HubConnection`, den `LiveService` braucht. Tests setzen hier einen Fake ein. */
export type LiveConnection = Pick<
  HubConnection,
  'on' | 'onreconnected' | 'onclose' | 'start' | 'invoke'
>;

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
  private readonly lanPartyChangedHandlers = new Set<(lanPartyId: string) => void>();
  private readonly reconnectedHandlers = new Set<() => void>();
  /**
   * Hub-Gruppen der Veranstaltungen, denen der Client beigetreten ist. Gruppen hängen auf dem Server
   * an der `ConnectionId`; nach einem Neuaufbau tritt der Service ihnen darum selbst wieder bei (F27).
   */
  private readonly lanPartyGroups = new Set<string>();
  private connection: LiveConnection | null = null;
  private started: Promise<void> | null = null;
  /**
   * Steht die Verbindung? `true` nach einem erfolgreichen Start, `false` nach `onclose`.
   * Während des automatischen Reconnects bleibt es `true`; Aufrufe scheitern dann und landen in der Konsole.
   */
  private connected = false;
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
  onLanPartyChanged(handler: (lanPartyId: string) => void): () => void {
    this.lanPartyChangedHandlers.add(handler);
    return () => this.lanPartyChangedHandlers.delete(handler);
  }

  /**
   * Merkt sich die Gruppe und tritt ihr bei, sobald die Verbindung steht. Fehler nur in der Konsole.
   * Steht die Verbindung, ist das Promise nach dem Beitritt erfüllt. Sonst sofort: Der Beitritt folgt beim
   * Start, danach meldet der Service `onReconnected`. So wartet keine Seite auf einen Hub, der nicht kommt.
   */
  async joinLanParty(lanPartyId: string): Promise<void> {
    this.lanPartyGroups.add(lanPartyId);
    void this.start();
    if (this.connected) {
      await this.invokeLogged('JoinLanParty', lanPartyId);
    }
  }

  /**
   * Vergisst die Gruppe und verlässt sie am Hub (A21). Fehler nur in der Konsole.
   * Für eine Gruppe, die nicht gemerkt ist, tut er nichts; ein zweiter Aufruf ist also harmlos.
   */
  async leaveLanParty(lanPartyId: string): Promise<void> {
    if (!this.lanPartyGroups.delete(lanPartyId)) {
      return;
    }
    // Ohne Verbindung ist der Client in keiner Gruppe; der nächste Start tritt ihr nicht mehr bei.
    if (this.connected) {
      await this.invokeLogged('LeaveLanParty', lanPartyId);
    }
  }

  /** @returns Funktion zum Abmelden */
  onReconnected(handler: () => void): () => void {
    this.reconnectedHandlers.add(handler);
    return () => this.reconnectedHandlers.delete(handler);
  }

  private async connect(): Promise<void> {
    const connection = this.createConnection();
    this.connection = connection;
    connection.on('CatalogChanged', (gameId: string) =>
      this.catalogChangedHandlers.forEach((handler) => handler(gameId)),
    );
    connection.on('LanPartyChanged', (lanPartyId: string) =>
      this.lanPartyChangedHandlers.forEach((handler) => handler(lanPartyId)),
    );
    connection.onreconnected(() => void this.rejoinThenNotify());
    // `onclose` feuert, wenn die Verbindung endgültig zu ist und das automatische Reconnect nicht greift
    // (z. B. Server schließt ohne `allowReconnect`). Dann selbst neu starten, ohne aufzugeben (Entscheidung 2).
    connection.onclose((error) => {
      console.error('Live-Verbindung wurde geschlossen.', error);
      this.connected = false;
      if (!this.starting) {
        void this.startWithRetry(connection).then(() => this.rejoinThenNotify());
      }
    });

    await this.startWithRetry(connection);
    // Gruppen, die vor dem ersten Start gemerkt wurden: jetzt beitreten und melden, damit die Seiten
    // nachladen, was sie ohne Gruppe verpasst haben. Ohne Gruppen meldet der erste Start nichts.
    if (this.lanPartyGroups.size > 0) {
      await this.rejoinThenNotify();
    }
  }

  /** Startet die Verbindung und wiederholt den Start mit den Wartezeiten der `LiveRetryPolicy`. */
  private async startWithRetry(connection: LiveConnection): Promise<void> {
    this.starting = true;
    try {
      for (let previousRetryCount = 0; ; previousRetryCount++) {
        try {
          await connection.start();
          this.connected = true;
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

  /**
   * Tritt nach einem (Neu-)Aufbau jeder gemerkten Gruppe wieder bei, nacheinander, und benachrichtigt erst danach
   * die Abonnenten. So kommt ein Signal, das nach ihrem Neuladen ausgelöst wird, sicher an (F27).
   */
  private async rejoinThenNotify(): Promise<void> {
    for (const lanPartyId of [...this.lanPartyGroups]) {
      await this.invokeLogged('JoinLanParty', lanPartyId);
    }
    this.notifyReconnected();
  }

  /** Ruft eine Methode am Hub auf. Fehler landen nur in der Konsole (Annahme 4 in #140). */
  private async invokeLogged(methodName: string, lanPartyId: string): Promise<void> {
    try {
      await this.connection?.invoke(methodName, lanPartyId);
    } catch (error) {
      console.error(`Live-Aufruf ${methodName} ist gescheitert.`, error);
    }
  }

  /** Nach einem Neuaufbau laden Abonnenten neu, damit verpasste Signale nicht verloren gehen (F27). */
  private notifyReconnected(): void {
    this.reconnectedHandlers.forEach((handler) => handler());
  }
}
