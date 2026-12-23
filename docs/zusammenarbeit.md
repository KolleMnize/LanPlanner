# Zusammenarbeit mit Claude Code

Stand: 2026-12-23 · Für Admins und Contributors

Alles Wissen steckt in Dateien im Repo, nicht in Gesprächsverläufen. Einrichtung: `docs/claude-code-einrichten.md`.

## Rollen

| Wer | Macht |
|---|---|
| Admin | Legt Issues an und ordnet sie Meilensteinen zu, startet das nächste mit `/weiter`, setzt „Selbst"-Pakete um, bereitet Issues für Contributors vor (`/paket`), prüft und merged jeden PR. Ist Code Owner |
| Contributor | Setzt Issues mit Label `contributor` mit dem eigenen Claude Code um und öffnet den PR |
| Claude Code | Setzt „Agent"-Pakete um, arbeitet Issues nach der Vorlage aus, prüft PRs vor (`/review`). Pusht nie auf `main`, merged nie |

## Dateien, die den Ablauf steuern

| Datei | Inhalt |
|---|---|
| `AGENTS.md` | Verbindliche Regeln für jeden Agenten: Architektur, Benennung, Fehlerkonvention, Tests, Persistenz, Git |
| `CLAUDE.md` | Importiert `AGENTS.md`, dazu Hinweise nur für Claude Code |
| `docs/plan/README.md` | Regeln für Issues und Meilensteine, offene Punkte ohne Issue |
| `docs/plan/phase<n>.md` | Abgeschlossene Pläne. Ihre Entscheidungen (F…) und Annahmen (A…) gelten weiter, solange ein Issue sie nicht ausdrücklich ändert |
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
| `bug` | Fehler, kommt vor allen Meilensteinen dran |
| `selbst` | Ein Admin setzt selbst um |
| `agent` | Claude Code setzt um, ein Admin prüft |
| `contributor` | Ein Contributor setzt mit dem eigenen Claude Code um |
| `migration` | Paket enthält eine EF-Migration |

## Reihenfolge

1. Offene Bugs (Label `bug`), kleinste Nummer zuerst.
2. Meilensteine nach Fälligkeit, ohne Datum der älteste. Darin die kleinste Issue-Nummer, deren Voraussetzungen erledigt sind.

Issues ohne `bug` und ohne Meilenstein bearbeitet `/weiter` nicht, es listet sie nur auf.

## Ablauf

1. **Admin:** legt Issues an. Bugs bekommen das Label `bug`, Features einen Meilenstein. Dann `/clear` und `/weiter`: Claude wählt das nächste Issue, stellt 2–4 Fragen und schlägt den Modus vor. Nach der Freigabe des Entwurfs ergänzt Claude das Issue nach der Vorlage, der Originaltext bleibt stehen.
2. **Für Contributors:** `/paket <issue-nr> contributor`. Claude zeigt den Entwurf. Erst nach Freigabe durch den Admin wird das Issue ergänzt und bekommt das Label `contributor`.
3. **Umsetzen:** frischer Branch von aktuellem `main`, Plan-Modus, kleine Commits, Tests grün.
4. **PR:** Beschreibung darf leer bleiben, `/review` schreibt sie.
5. **Vorprüfung:** `/review <pr>`. Ergebnis in drei Abschnitten (Muss vor dem Merge, Empfohlen, Übernommen), dazu vollständiger PR-Titel und PR-Beschreibung (`Closes #<nr>`, Abweichungen vom Issue). Der PR-Titel ist der Titel des Issues.
6. **Nacharbeit:** Admin arbeitet die Muss-Punkte ein oder akzeptiert sie als Abweichung. Danach prüft Claude Build und Tests und ergänzt die PR-Beschreibung.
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
