# LanPlanner – API debuggen und von Hand testen

Stand: 2026-12-06

## Überblick

Für Breakpoints läuft die API **nicht** im Container, sondern direkt in VS Code im Debugger. Aus dem Compose-Setup kommen nur die Datenbank und einmal der Migrator. Getestet wird per Swagger, Daten für Sonderfälle schreibst du per `psql` direkt in die Datenbank.

```text
VS Code Debugger ── API (localhost:5275) ── localhost:5432 ── Podman: db
Swagger / curl ─────┘                                        psql ──┘
```

Frontend und API-Container werden dafür nicht gebraucht.

## Einmalig: VS Code einrichten

### Ordner öffnen

VS Code muss im **Wurzelordner** des Repos geöffnet sein, sonst findet es die Konfiguration nicht und `${workspaceFolder}` zeigt auf den falschen Pfad.

```bash
cd ~/code/github/KolleMnize/LanPlanner
code .
```

Im Explorer steht ganz oben `LANPLANNER`, darunter `backend`, `frontend`, `scripts`.

### `.vscode/tasks.json`

Baut die API vor jedem Debug-Start.

```json
{
  "version": "2.0.0",
  "tasks": [
    {
      "label": "build-api",
      "type": "process",
      "command": "dotnet",
      "args": [
        "build",
        "${workspaceFolder}/backend/src/LanPlanner.Api/LanPlanner.Api.csproj"
      ],
      "problemMatcher": "$msCompile"
    }
  ]
}
```

### `.vscode/launch.json`

```json
{
  "version": "0.2.0",
  "configurations": [
    {
      "name": "API debuggen",
      "type": "coreclr",
      "request": "launch",
      "preLaunchTask": "build-api",
      "program": "${workspaceFolder}/backend/src/LanPlanner.Api/bin/Debug/net10.0/LanPlanner.Api.dll",
      "cwd": "${workspaceFolder}/backend/src/LanPlanner.Api",
      "env": {
        "ASPNETCORE_ENVIRONMENT": "Development",
        "ASPNETCORE_URLS": "http://localhost:5275"
      }
    },
    {
      "name": "API anhängen",
      "type": "coreclr",
      "request": "attach",
      "processId": "${command:pickProcess}"
    }
  ]
}
```

| Eintrag               | Bedeutung                                                                                               |
| --------------------- | ------------------------------------------------------------------------------------------------------- |
| `"type": "coreclr"`   | .NET-Debugger der C#-Erweiterung                                                                        |
| `"request": "launch"` | VS Code startet die API selbst im Debugger                                                              |
| `"preLaunchTask"`     | vorher `build-api` aus `tasks.json` ausführen; der Name muss exakt übereinstimmen                       |
| `"program"`           | die gebaute API-DLL                                                                                     |
| `"cwd"`               | Arbeitsordner; von dort wird `appsettings.Development.json` gelesen                                     |
| `"env"`               | dieselben Werte wie das Profil `http` aus `launchSettings.json`                                         |
| „API anhängen"        | Alternative, wenn die API schon per `dotnet run` läuft: Prozess `LanPlanner.Api` wählen, nicht `dotnet` |

### Git

`.gitignore` ignoriert `.vscode/`. Damit die beiden Dateien im Repo landen, die Zeile ersetzen durch:

```gitignore
.vscode/*
!.vscode/launch.json
!.vscode/tasks.json
```

## Jede Session: starten

Alle Befehle im Wurzelordner.

1. **Datenbank und Migrator starten.** `compose.override.yaml` öffnet den Datenbank-Port `127.0.0.1:5432` (Compose lädt sie automatisch), damit die API außerhalb des Containers drankommt. `up -d migrate` startet `db` mit, bringt das Schema auf Stand und beendet sich.
   ```bash
   podman compose up -d migrate
   podman compose ps -a      # db: healthy, migrate: Exited (0)
   ```
2. **API- und Frontend-Container anhalten**, falls sie laufen. Sonst testest du versehentlich den Container ohne Debugger.
   ```bash
   podman compose stop api frontend
   ```
3. **Port prüfen.** Die Ausgabe muss leer sein, sonst läuft noch eine alte API (`Strg+C` im Terminal oder `kill <PID>`).
   ```bash
   ss -ltnp | grep 5275
   ```
4. **Debugger starten:** `Strg+Umschalt+D` → oben „API debuggen" wählen → **F5**.
   In der Debug Console erscheint `LanPlanner.Api.dll … Symbole wurden geladen` und `Now listening on: http://localhost:5275`.
5. **Token erzeugen** (1 Stunde gültig, pro Test eine neue E-Mail):
   ```bash
   ./scripts/create-test-token.sh user3@test.de
   ```
6. **Swagger öffnen:** `http://localhost:5275/swagger` → „Authorize" → Token in `Cf-Access-Jwt-Assertion` einfügen (ohne `Bearer`).

Voraussetzung: Das Passwort im Connection String der lokalen `appsettings.Development.json` stimmt mit `POSTGRES_PASSWORD` in der `.env` überein. Mit einer frischen Kopie von `.env.example` ist das der Fall.

## Breakpoints

- Klick links neben die Zeilennummer. **Voller** roter Punkt = gebunden, **hohler** Kreis = passt nicht zum laufenden Code (neu bauen und starten).
- Hält der Debugger an, ist die Zeile gelb markiert.

| Taste       | Wirkung                                  |
| ----------- | ---------------------------------------- |
| F5          | weiterlaufen bis zum nächsten Breakpoint |
| F10         | nächste Zeile                            |
| F11         | in die Methode hinein                    |
| Umschalt+F5 | Debugger beenden                         |

Hält der Debugger an einer Exception, die dein Code nicht fängt, mit **F5** weiterlaufen lassen.

## Datenbank direkt ansehen und ändern (psql)

```bash
podman compose exec db psql -U lanplanner -d lanplanner
```

```sql
SELECT "Email", "Name", "IsAdmin" FROM users;   -- alle User
\d users                                        -- Spalten und Indizes
\q                                              -- beenden
```

Spaltennamen stehen in Anführungszeichen, weil EF sie mit Großbuchstaben angelegt hat. Ohne Anführungszeichen liest Postgres `Email` als `email` und findet die Spalte nicht.

Einzelner Befehl ohne interaktive Sitzung:

```bash
podman compose exec db psql -U lanplanner -d lanplanner -c "SELECT \"Email\", \"Name\" FROM users;"
```

## Testrezept: Race Condition bei der Registrierung

Prüft, dass eine Verletzung des Unique-Index beim Speichern als 409 mit fachlichem Fehler ankommt (S2).

**Idee:** Die API steht am Breakpoint, nachdem der Handler „frei" gesehen hat. Den „anderen Request" spielst du per `psql` direkt in die Datenbank. Die Datenbank ist ein eigener Prozess und wird vom Debugger nicht angehalten.

Zwei echte Requests gleichzeitig funktionieren **nicht**: Hält der Debugger an, steht der ganze API-Prozess still, auch der zweite Request.

### Name schon vergeben

1. Breakpoint im `RegisterUserHandler` auf die Zeile mit `unitOfWork.SaveChanges`.
2. Token mit neuer E-Mail, in Swagger `POST /api/users/me` mit Name `Racer1` → Debugger hält.
3. Zweites Terminal, Wurzelordner:
   ```bash
   podman compose exec db psql -U lanplanner -d lanplanner -c \
     "INSERT INTO users (\"Id\", \"Email\", \"Name\", \"IsAdmin\") VALUES (gen_random_uuid(), 'other1@test.de', 'Racer1', false);"
   ```
   Antwort: `INSERT 0 1`.
4. In VS Code **F5**.
5. Erwartung: **409** `User.NameAlreadyTaken`, in der Debug Console ein Info-Eintrag zu `NameIndex`.

### E-Mail schon registriert

Wie oben, mit neuem Token (z. B. `race2@test.de`) und Name `Racer2`. In Schritt 3 einen User mit **derselben E-Mail** und anderem Namen einfügen:

```bash
podman compose exec db psql -U lanplanner -d lanplanner -c \
  "INSERT INTO users (\"Id\", \"Email\", \"Name\", \"IsAdmin\") VALUES (gen_random_uuid(), 'race2@test.de', 'Other2', false);"
```

Erwartung: **409** `User.EmailAlreadyRegistered`, Info-Eintrag zu `EmailIndex`.

Kommt schon beim `INSERT` `duplicate key value violates unique constraint`, gibt es den Wert aus einem früheren Versuch: neue Werte nehmen.

## Testrezept: globaler Exception-Handler

Prüft, dass unerwartete Exceptions als 500 mit ProblemDetails ankommen (S2).

1. In `UserManagementController.GetCurrentUser` als erste Zeile einfügen:
   ```csharp
   throw new InvalidOperationException("Test");   // NUR ZUM TESTEN
   ```
2. Debugger neu starten (Umschalt+F5, dann F5).
3. In Swagger `GET /api/users/me` → Debugger hält an der Exception → **F5**.
4. Erwartung: **500** mit ProblemDetails-JSON. In Development zusätzlich mit Exception-Details (Entwickler-Fehlerseite), im Log ein `fail`-Eintrag mit `InvalidOperationException: Test`.
5. Zeile wieder entfernen, mit `git diff` prüfen.

Eine leere Antwort ohne Body heißt: `AddProblemDetails` oder `UseExceptionHandler` fehlt in `Program.cs`.

## Stolpersteine

| Symptom                                                                     | Ursache                                                                                                 | Lösung                                                                                         |
| --------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------- |
| `could not find the task "build-api"`                                       | `tasks.json` fehlt, liegt im falschen Ordner, ist ungespeichert, ungültiges JSON oder Name weicht ab    | `ls -la .vscode`, `python3 -m json.tool .vscode/tasks.json`, danach „Developer: Reload Window" |
| Debug Console zeigt `LanPlanner.Application.Tests.dll … exited with code 0` | VS Code hat ohne `launch.json` das Testprojekt gestartet                                                | „API debuggen" in der Auswahlliste wählen; VS Code im Wurzelordner öffnen                      |
| Swagger antwortet 200, Debugger hält nicht                                  | Request ging an eine andere API (alter `dotnet run`, Container) oder Debugger hängt am falschen Prozess | `ss -ltnp \| grep 5275`, alles beenden, mit „API debuggen" neu starten                         |
| 401 in Swagger                                                              | Kein Token oder abgelaufen (1 h)                                                                        | neues Token, „Authorize"                                                                       |
| 409 statt Halt am Breakpoint                                                | Handler steigt vorher aus (E-Mail/Name schon vergeben)                                                  | neue E-Mail und neuen Namen nehmen oder Breakpoint früher setzen                               |
| Breakpoint ist ein hohler Kreis                                             | Code seit dem Start geändert                                                                            | Debugger neu starten                                                                           |
| `Skipped loading symbols … optimized`                                       | .NET-Bibliotheken, „Just My Code"                                                                       | harmlos                                                                                        |
| API startet nicht, Datenbankfehler                                          | `db` läuft nicht oder Passwort passt nicht                                                              | `podman compose ps -a`, Connection String mit `.env` vergleichen                               |

## Aufräumen

```bash
podman compose stop db              # Datenbank anhalten, Daten bleiben
podman compose down -v              # alles löschen inkl. lokaler Testdaten
```
