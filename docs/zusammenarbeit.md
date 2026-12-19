# Zusammenarbeit mit Claude Code

Stand: 2026-12-06 · Für Admins und Contributors

Alles Wissen steckt in Dateien im Repo, nicht in Gesprächsverläufen. Einrichtung: `docs/claude-code-einrichten.md`.

## Rollen

| Wer | Macht |
|---|---|
| Admin | Wählt Pakete (`/weiter`), setzt „Selbst"-Pakete um, schreibt Pakete für Contributors (`/paket`), prüft und merged jeden PR. Ist Code Owner |
| Contributor | Setzt Issues mit Label `contributor` mit dem eigenen Claude Code um und öffnet den PR |
| Claude Code | Setzt „Agent"-Pakete um, schreibt Issues, prüft PRs vor (`/review`). Pusht nie auf `main`, merged nie |

## Dateien, die den Ablauf steuern

| Datei | Inhalt |
|---|---|
| `AGENTS.md` | Verbindliche Regeln für jeden Agenten: Architektur, Benennung, Fehlerkonvention, Tests, Persistenz, Git |
| `CLAUDE.md` | Importiert `AGENTS.md`, dazu Hinweise nur für Claude Code |
| `docs/plan/README.md` | Einstieg: welche Phase aktuell ist und welcher Plan gilt |
| `docs/plan/phase<n>.md` | Plan einer Phase mit Entscheidungen, Annahmen und Reihenfolge der Pakete (Entscheidungen und Annahmen aus `phase5.md` gelten weiter, solange ein späterer Plan sie nicht ändert) |
| `.claude/skills/` | `/weiter`, `/paket`, `/review` |
| `.claude/agents/pr-reviewer.md` | Subagent, der einen PR nur lesend prüft |
| `.claude/settings.json` | Gemeinsame Erlaubnisse und Verbote für Claude Code |
| `.github/ISSUE_TEMPLATE/arbeitspaket.md` | Vorlage für jedes Paket-Issue |

## Modi

- **Selbst:** Ein Admin setzt das Paket selbst um. Claude liefert eine Karte mit „Hintergrund" und „Verständnis-Check", Code nur als Signaturen und kurze Ausschnitte. Gilt beim ersten Auftreten eines Konzepts.
- **Agent:** Claude Code setzt um, der Admin prüft. Gilt, wenn der Admin das Muster schon selbst gebaut hat **und** die Verständnisfragen sicher beantwortet.
- Claude schlägt den Modus vor, der Admin entscheidet.

## Labels

| Label | Bedeutung |
|---|---|
| `selbst` | Ein Admin setzt selbst um |
| `agent` | Claude Code setzt um, ein Admin prüft |
| `contributor` | Ein Contributor setzt mit dem eigenen Claude Code um |
| `migration` | Paket enthält eine EF-Migration |

## Ablauf

1. **Admin:** `/clear`, dann `/weiter`. Claude wählt das nächste Paket, stellt 2–4 Fragen und schlägt den Modus vor. Nach den Antworten des Admins legt Claude das Issue an.
2. **Für Contributors:** `/paket S<nr> contributor`. Claude zeigt den Entwurf. Erst nach Freigabe durch den Admin entsteht das Issue mit Label `contributor`.
3. **Umsetzen:** frischer Branch von aktuellem `main`, Plan-Modus, kleine Commits, Tests grün.
4. **PR:** Beschreibung darf leer bleiben, `/review` schreibt sie.
5. **Vorprüfung:** `/review <pr>`. Ergebnis in drei Abschnitten (Muss vor dem Merge, Empfohlen, Übernommen), dazu vollständiger PR-Titel und PR-Beschreibung (`Closes #<nr>`, Abweichungen vom Issue) und der vorbereitete Eintrag im aktuellen Plan.
6. **Nacharbeit:** Admin arbeitet die Muss-Punkte ein oder akzeptiert sie als Abweichung. Danach prüft Claude Build und Tests und trägt die Änderung im aktuellen Plan auf dem PR-Branch ein.
7. **Merge:** nur ein Admin, nach grüner CI und eigener Durchsicht.

## Spielregeln

- **Frischer Branch** pro Issue, immer von aktuellem `main`: `feature/…`, `refactor/…`, `chore/…`.
- **Nur ein offener PR mit Migration** (Label `migration`). Sonst kollidieren die Snapshots der Migrationen.
- **CI grün und Freigabe durch einen Admin** vor jedem Merge. CODEOWNERS (`.github/CODEOWNERS`) verlangt für alles die Freigabe eines Code Owners.
- Änderungen an der Domäne (`backend/src/LanPlanner.Domain/**`) und an Migrationen nur, wenn das Issue sie erlaubt.

## Schutz von `main`

Die Verbote in `.claude/settings.json` (kein Push auf `main`, kein `--force`, `.env` nicht lesen) sind nur eine erste Hürde. Sie prüfen den Befehlstext und lassen sich mit anderen Schreibweisen umgehen.

Den echten Schutz liefert das GitHub-Ruleset „Default branch" auf `main`:
- Änderungen nur per PR mit einer Freigabe durch den Code Owner
- kein Force-Push, kein Löschen des Branches
- Merge nur als Squash
