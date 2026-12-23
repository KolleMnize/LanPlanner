# Pläne

**Aktuelle Phase: Phase 6 – Frontend** (`phase6.md`)

| Phase | Datei       | Inhalt                  | Stand                         |
| ----- | ----------- | ----------------------- | ----------------------------- |
| 5     | `phase5.md` | Backend                 | Abgeschlossen 2026-12-19      |
| 6     | `phase6.md` | Frontend                | In Arbeit, MVP ohne S11 auf dem Server (2026-12-22) |
| 7     | `phase7.md` | Deployment und Betrieb  | Geplant, nach Phase 6         |

## Regeln

- Entscheidungen (F…) und Annahmen (A…) aus `phase5.md` gelten weiter. Ein späterer Plan nennt ausdrücklich, welche er ändert.
- Beim Wechsel der Phase ändert sich nur die Zeile „Aktuelle Phase“ oben. Skills, Agents und Vorlagen lesen den aktuellen Plan über diese Datei.

## Stichpunkte für Phase 7

Gesammelt beim Abschluss von Phase 5. Wird erst beim Planen von Phase 7 entschieden.

- Deploy auf dem Server (offener Teil aus S25): **vorgezogen in Phase 6 (F35, MVP bis 25.12.)**. Für Phase 7 bleibt: Durchlauf mit Daten aus dem Betrieb
- CD nach dem Merge auf `main`: self-hosted GitHub Runner auf dem Server oder Images in einer Registry, die der Server zieht
- Zugriff auf die Datenbank mit DBeaver über einen SSH-Tunnel; Postgres lauscht auf dem Server nur auf `127.0.0.1`, nie öffentlich
- Persistenz-Integrationstests mit Testcontainers (optionales Paket aus Phase 5)
- E2E-Test des Abstimmungsablaufs mit Playwright (S19 aus Phase 6, verschoben am 2026-12-23): Umfang wie in `phase6.md`, dazu die Frage aus A26, ob er in der CI läuft
- Admin-Vergabe: heute von Hand in der Datenbank, offen ist, ob das so bleibt
