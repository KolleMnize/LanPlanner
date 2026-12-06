# Zusammenarbeit mit Claude Code

Stand: 2026-12-06 · Für Peter und Steve

Alles Wissen steckt in Dateien im Repo, nicht in Gesprächsverläufen. Einrichtung: `docs/claude-code-einrichten.md`.

## Rollen

| Wer | Macht |
|---|---|
| Peter | Wählt Pakete (`/weiter`), setzt „Selbst"-Pakete um, schreibt Pakete für Steve (`/paket`), prüft und merged jeden PR |
| Steve | Setzt Issues mit Label `steve` mit seinem Claude Code um und öffnet den PR |
| Claude Code | Setzt „Agent"-Pakete um, schreibt Issues, prüft PRs vor (`/review`). Pusht nie auf `main`, merged nie |

## Dateien, die den Ablauf steuern

| Datei | Inhalt |
|---|---|
| `AGENTS.md` | Verbindliche Regeln für jeden Agenten: Architektur, Benennung, Fehlerkonvention, Tests, Persistenz, Git |
| `CLAUDE.md` | Importiert `AGENTS.md`, dazu Hinweise nur für Claude Code |
| `docs/plan/phase5.md` | Plan mit Entscheidungen, Annahmen und Reihenfolge der Pakete |
| `.claude/skills/` | `/weiter`, `/paket`, `/review` |
| `.claude/agents/pr-reviewer.md` | Subagent, der einen PR nur lesend prüft |
| `.claude/settings.json` | Gemeinsame Erlaubnisse und Verbote für Claude Code |
| `.github/ISSUE_TEMPLATE/arbeitspaket.md` | Vorlage für jedes Paket-Issue |

## Modi

- **Selbst:** Peter setzt das Paket selbst um. Claude liefert eine Karte mit „Hintergrund" und „Verständnis-Check", Code nur als Signaturen und kurze Ausschnitte. Gilt beim ersten Auftreten eines Konzepts.
- **Agent:** Claude Code setzt um, Peter prüft. Gilt, wenn Peter das Muster schon selbst gebaut hat **und** die Verständnisfragen sicher beantwortet.
- Claude schlägt den Modus vor, Peter entscheidet.

## Labels

| Label | Bedeutung |
|---|---|
| `selbst` | Peter setzt selbst um |
| `agent` | Claude Code setzt um, Peter prüft |
| `steve` | Steve setzt mit seinem Claude Code um |
| `migration` | Paket enthält eine EF-Migration |

## Ablauf

1. **Peter:** `/clear`, dann `/weiter`. Claude wählt das nächste Paket, stellt 2–4 Fragen und schlägt den Modus vor. Nach Peters Antworten legt Claude das Issue an.
2. **Für Steve:** `/paket S<nr> steve`. Claude zeigt den Entwurf. Erst nach Peters Freigabe entsteht das Issue mit Label `steve`.
3. **Umsetzen:** frischer Branch von aktuellem `main`, Plan-Modus, kleine Commits, Tests grün.
4. **PR:** Beschreibung auf Deutsch, `Closes #<nr>`, Annahmen markiert.
5. **Vorprüfung:** `/review <pr>`. Ergebnis in drei Abschnitten: Muss vor dem Merge, Empfohlen, Übernommen.
6. **Merge:** nur Peter, nach grüner CI und eigener Durchsicht.

## Spielregeln

- **Frischer Branch** pro Issue, immer von aktuellem `main`: `feature/…`, `refactor/…`, `chore/…`.
- **Nur ein offener PR mit Migration** (Label `migration`). Sonst kollidieren die Snapshots der Migrationen.
- **CI grün und Freigabe durch Peter** vor jedem Merge. CODEOWNERS (`.github/CODEOWNERS`) verlangt Peters Freigabe für alles.
- Änderungen an der Domäne (`backend/src/LanPlanner.Domain/**`) und an Migrationen nur, wenn das Issue sie erlaubt.

## Schutz von `main`

Die Verbote in `.claude/settings.json` (kein Push auf `main`, kein `--force`, `.env` nicht lesen) sind nur eine erste Hürde. Sie prüfen den Befehlstext und lassen sich mit anderen Schreibweisen umgehen.

Den echten Schutz liefert das GitHub-Ruleset „Default branch" auf `main`:
- Änderungen nur per PR mit einer Freigabe durch den Code Owner
- kein Force-Push, kein Löschen des Branches
- Merge nur als Squash
