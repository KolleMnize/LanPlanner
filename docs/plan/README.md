# Pläne

**Kein aktueller Phasenplan.** Phase 6 ist seit 2026-12-23 abgeschlossen, eine Phase 7 gibt es nicht. Neue Arbeit läuft über Issues und Meilensteine im GitHub-Repo.

| Phase | Datei       | Inhalt   | Stand                    |
| ----- | ----------- | -------- | ------------------------ |
| 5     | `phase5.md` | Backend  | Abgeschlossen 2026-12-19 |
| 6     | `phase6.md` | Frontend | Abgeschlossen 2026-12-23 |

## Regeln

- Ein Issue beschreibt ein Paket, ein Meilenstein bündelt die Issues einer Version. Beides legt der Admin an.
- Reihenfolge: zuerst offene Bugs (Label `bug`), dann die Meilensteine nach Fälligkeit. Einzelheiten: `docs/zusammenarbeit.md`, Abschnitt „Reihenfolge“.
- Entscheidungen (F…) und Annahmen (A…) aus `phase5.md` und `phase6.md` gelten weiter. Ein Issue nennt ausdrücklich, welche es ändert.
- Die Pläne der Phasen bekommen keine neuen Pakete und keine Erledigt-Vermerke mehr.

## Offene Punkte ohne Issue

Gesammelt in Phase 5 und 6 und noch nicht entschieden. Wird ein Punkt zum Issue, entfällt er hier.

- Deploy auf dem Server (offener Teil aus S25): **erledigt in Phase 6 (F35)**. Offen bleibt: Durchlauf mit Daten aus dem Betrieb
- CD nach dem Merge auf `main`: self-hosted GitHub Runner auf dem Server oder Images in einer Registry, die der Server zieht
- Zugriff auf die Datenbank mit DBeaver über einen SSH-Tunnel; Postgres lauscht auf dem Server nur auf `127.0.0.1`, nie öffentlich
- Persistenz-Integrationstests mit Testcontainers (optionales Paket aus Phase 5)
- E2E-Test des Abstimmungsablaufs mit Playwright (S19 aus Phase 6, verschoben am 2026-12-23): Umfang wie in `phase6.md`, dazu die Frage aus A26, ob er in der CI läuft
- Admin-Vergabe: heute von Hand in der Datenbank, offen ist, ob das so bleibt
