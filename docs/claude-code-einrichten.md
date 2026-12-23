# Claude Code lokal einrichten (Linux)

Stand: 2026-12-23 · Für Admins und Contributors

## 1. Claude Code installieren

```bash
curl -fsSL https://claude.ai/install.sh | bash
```

Der native Installer legt den Befehl unter `~/.local/bin/claude` ab und aktualisiert sich selbst im Hintergrund. Node.js ist nicht nötig.

Prüfen:

```bash
claude --version
claude doctor          # prüft Installation, Pfad und Updates
```

Falls `claude` nicht gefunden wird: `~/.local/bin` fehlt im `PATH`. In `~/.bashrc` ergänzen:

```bash
export PATH="$HOME/.local/bin:$PATH"
```

## 2. Anmelden

```bash
cd ~/code/github/KolleMnize/LanPlanner
claude
```

Beim ersten Start fragt Claude Code nach dem Konto. Wähle die Anmeldung mit deinem **Claude-Abo** (Pro), nicht mit einem API-Key. Der Browser öffnet sich, danach bist du verbunden.

Beim ersten Start in einem Ordner fragt Claude Code, ob du dem Ordner vertraust. Nur bei eigenen Repos mit „Ja" antworten.

**Nicht `/init` ausführen.** `/init` würde eine allgemeine `CLAUDE.md` erzeugen. Unsere Regeldateien (`AGENTS.md`, `CLAUDE.md`) kommen mit dem Einrichtungs-Issue ins Repo.

## 3. Verbindung zu GitHub

Claude Code arbeitet mit GitHub über die GitHub-Kommandozeile `gh`. Damit liest es Issues, legt Issues an, schaut PRs und deren CI-Status an.

```bash
sudo apt install gh          # Ubuntu/Debian
gh auth login                # GitHub.com → HTTPS → im Browser anmelden
gh auth status               # muss "Logged in to github.com" zeigen
```

Test in Claude Code: „Zeig mir die offenen Issues im Repo." Claude ruft dann `gh issue list` auf.

### Optional: `@claude` direkt auf GitHub

Mit `/install-github-app` (in Claude Code, im Repo ausgeführt) installierst du die Claude-GitHub-App. Danach kann man in Issues und PRs `@claude` erwähnen, und Claude arbeitet in GitHub Actions.

Würde ich vorerst **nicht** einrichten:

- Die App läuft mit einem Token deines Abos, das als Repo-Secret gespeichert wird. Jede `@claude`-Erwähnung, auch von Contributors, verbraucht dann dein Kontingent.
- Für unseren Ablauf reicht es, wenn jeder lokal mit seinem eigenen Claude Code arbeitet.

Wenn ihr es später wollt: Admin-Rechte am Repo nötig, Ablauf über `/install-github-app`, Token über `claude setup-token`.

## 4. Plugins und MCP-Server

### Caveman

Caveman lässt Claude extrem knapp antworten („Fehler da. Fix: Zeile 12.") und spart so Tokens. Installation als Plugin:

```bash
claude plugin marketplace add JuliusBrussee/caveman
claude plugin install caveman@caveman
```

Oder in Claude Code selbst:

```text
/plugin marketplace add JuliusBrussee/caveman
/plugin install caveman@caveman
```

Test: `/caveman` eingeben, die Antwort sollte in kurzen Fragmenten kommen.

**Wichtig für unseren Ablauf:**

- Caveman ist ein Community-Plugin, nicht von Anthropic. Es bringt Hooks mit, also Code, der bei bestimmten Ereignissen automatisch läuft. Vor der Installation kurz das Repo `github.com/JuliusBrussee/caveman` ansehen.
- Laut Anleitung aktiviert es sich in Claude Code **automatisch**. Für Lern-Pakete (Modus „Selbst") willst du aber ausführliche Erklärungen. Schalte Caveman für `/weiter` und Lern-Sessions aus und nur für Agent-Umsetzungen ein. Wie das Plugin sich abschalten lässt, steht in seiner Hilfe (`/caveman-help`). Wenn das nicht sauber geht: `/plugin` → Caveman deaktivieren.

### `frontend-design`

Das Plugin von Anthropic hilft Claude beim Gestalten von Oberflächen. Du brauchst es nur, wenn du am Frontend arbeitest. Jeder installiert es selbst:

```bash
claude plugin install frontend-design@claude-plugins-official
```

Falls der Marketplace `claude-plugins-official` nicht gefunden wird, vorher hinzufügen:

```bash
claude plugin marketplace add anthropics/claude-plugins-official
```

Prüfen: `claude plugin list` zeigt `frontend-design@claude-plugins-official` als „enabled“.

Farben, Schriften und Bausteine stehen in `docs/design.md`. Widerspricht ein Vorschlag des Plugins dieser Datei, gilt `docs/design.md`.

### MCP-Server `angular-cli`

Über MCP (Model Context Protocol) bekommt Claude Code zusätzliche Werkzeuge von einem anderen Programm. Der Server `angular-cli` gehört zur Angular CLI. Mit ihm durchsucht Claude die Angular-Dokumentation und liest die Regeln für unsere Angular-Version.

Der Server steht in `.mcp.json` im Repo, du musst ihn nicht installieren:

1. Node.js muss installiert sein (siehe `docs/umgebung-einrichten.md`), denn der Server startet über `npx`.
2. Beim ersten Start im Repo fragt Claude Code, ob du dem Server aus `.mcp.json` vertraust. Bestätige `angular-cli`.
3. Prüfen: `/mcp` in Claude Code zeigt `angular-cli` als verbunden.

Der Server läuft mit `--read-only` und bietet nur Werkzeuge an, die nichts am Projekt ändern.

## 5. Persönliche Einstellungen

### Globale Anweisungen: `~/.claude/CLAUDE.md`

Gilt für alle deine Projekte, liegt nur bei dir:

```markdown
# Persönliche Vorlieben
- Antworte auf Deutsch, informell (du).
- Ich will verstehen, was der Code tut: Erkläre neue Konzepte kurz, bevor du sie benutzt.
- Triff keine fachlichen Entscheidungen für mich. Kennzeichne Annahmen und lass sie bestätigen.
- Dokumente als kopierbares Markdown (Obsidian).
```

### Projekt-Einstellungen

- `.claude/settings.json` im Repo: gemeinsame Erlaubnisse für alle im Projekt (kommt mit dem Einrichtungs-Issue).
- `.claude/settings.local.json`: nur für dich, wird nicht committet.

## 6. Arbeitsweise in Claude Code

| Was | Wie |
|---|---|
| Nächstes Issue starten | `/weiter` |
| Issue für Contributors ausarbeiten | `/paket 126 contributor` |
| PR prüfen lassen | `/review 72` |
| Erst planen, dann ändern | `Umschalt+Tab` wechselt in den Plan-Modus: Claude liest und schlägt vor, ändert aber nichts, bis du zustimmst |
| Neues Paket, frischer Kontext | `/clear` zwischen zwei Paketen. Alter Gesprächsverlauf verwirrt sonst und kostet Kontingent |
| Modell wählen | `/model` |
| Hilfe | `/help` |

## 7. Meine Empfehlungen

1. **VS Code-Erweiterung „Claude Code"** installieren. Dann siehst du Claudes Änderungen als Diff direkt im Editor und kannst sie einzeln annehmen oder ablehnen. Das ist für dein Review deutlich angenehmer als das Terminal.
2. **Plan-Modus für jedes Paket.** Vor jeder Umsetzung erst den Plan lesen. Hier fängst du falsche Annahmen ab, bevor Code entsteht (siehe `Task.WhenAll` in S4).
3. **Claude pusht nie direkt auf `main`.** Ist in den Projekt-Einstellungen verboten. Alles läuft über Branch, PR, CI und dein Review.
4. **Ein Paket, eine Sitzung.** Nach dem Merge `/clear`, dann `/weiter`. Das Wissen steckt in den Dateien im Repo, nicht im Gesprächsverlauf.
5. **Kontingent im Blick behalten.** Pro hat Nutzungsgrenzen. Große Agent-Umsetzungen lieber am Stück als verteilt über viele kurze Sitzungen mit jeweils neuem Einlesen.

## Für Contributors

Schritte 1–3 und 5 gelten genauso, aus Schritt 4 der MCP-Server `angular-cli`. Wer am Frontend arbeitet, installiert aus Schritt 4 auch `frontend-design`. Zusätzlich:

- Repo klonen: `gh repo clone KolleMnize/LanPlanner`
- Contributors arbeiten nur an Issues mit Label `contributor`. Start: „Setze Issue #<nr> um" in Claude Code, im Plan-Modus.
- PRs von Contributors brauchen grüne CI und die Freigabe eines Admins.
