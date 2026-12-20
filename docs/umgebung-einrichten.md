# LanPlanner – Umgebung einrichten (Dev & Prod)

Stand: 2026-12-06

## Überblick

Der LanPlanner startet lokal mit einem einzigen Befehl, ohne Caddy, Cloudflare oder das Repo HomeLabInfrastructure. Nur auf dem Server hängt das Frontend zusätzlich hinter Caddy.

```text
Lokal:   Browser ──▶ localhost:8080 ──▶ ┌─ LanPlanner-Compose ───────────────────┐
                                        │ Frontend ──/api──▶ API                 │
Server:  Browser ──▶ Cloudflare ──▶     │ nginx :80          ASP.NET :8080       │
                     Caddy ────────▶    │                      │                 │
                     (homelab-proxy)    │ Migrator ─────────▶ Datenbank          │
                                        │ einmal vor API      Postgres 17        │
                                        └────────────────────────────────────────┘
```

Drei Compose-Dateien teilen sich die Arbeit:

| Datei                   | Wann geladen                                    | Inhalt                                                                  |
| ----------------------- | ----------------------------------------------- | ----------------------------------------------------------------------- |
| `compose.yaml`          | immer                                           | db, migrate, api, frontend; keine Ports, kein fremdes Netz              |
| `compose.override.yaml` | automatisch bei `podman compose …` **ohne** `-f` | nur lokal: Ports `127.0.0.1:8080` (Frontend) und `127.0.0.1:5432` (db)  |
| `compose.homelab.yaml`  | nur auf dem Server per `-f`                     | Frontend im externen Netz `homelab-proxy` mit Alias `lanplanner-web`    |

Compose lädt `compose.override.yaml` von selbst, sobald kein `-f` angegeben ist. Mit `-f` lädt es nur die genannten Dateien. Darum bekommt der Server keine offenen Ports.

Der Migrator läuft bei jedem Start einmal und muss mit Code 0 enden, sonst startet die API nicht.

**Docker statt Podman:** Alle Befehle funktionieren genauso mit `docker compose` und denselben Argumenten.

## Weg einer Anfrage

1. **Lokal:** Der Browser ruft `http://localhost:8080` auf, Compose leitet das an Port 80 im Frontend-Container weiter.
   **Server:** Cloudflare Access meldet an und hängt den Header `Cf-Access-Jwt-Assertion` an. Der Tunnel bringt die Anfrage zu Caddy, Caddy findet das Frontend über das Netz `homelab-proxy` unter `lanplanner-web`.
2. **nginx wählt nach Pfad:** `/` und Dateien gehen an die Angular-App, `/api/` geht unverändert an `api:8080`. `/api/hubs/` (SignalR) geht ebenfalls an `api:8080`, nginx reicht dabei die Header für das WebSocket-Upgrade (`Upgrade`, `Connection`) weiter.
3. **API:** prüft den Token (Signatur, Issuer, Audience, Ablauf), liest den Claim `email` und fragt die Datenbank unter `Host=db`.

Lokal hängt niemand einen Token an. Im ganzen Stack (Weg A) antwortet die API darum mit 401. Das ist gewollt. Zum Arbeiten mit Anmeldung gibt es Weg B.

## Neuer Entwickler-PC

**Installieren:** .NET 10 SDK, Node 22 (mindestens 22.22.3, verlangt Angular 22), Podman mit Compose (oder Docker), Git. Unter Windows nach jedem Neustart einmal `podman machine start`.

**Node und Yarn unter Linux:** Node nicht über `apt` installieren (meist veraltet, oft ohne corepack), sondern über [nvm](https://github.com/nvm-sh/nvm):

    nvm install 22
    nvm alias default 22
    corepack enable

Yarn kommt über corepack in der Version aus `packageManager` in `package.json`. `yarn --version` im Frontend-Ordner zeigt dann `4.18.1`. **Nie `apt install cmdtest`**, auch wenn Ubuntu es vorschlägt: Das ist ein anderes Programm, das zufällig auch `yarn` heißt.

1. **Repo klonen:** `LanPlanner`. HomeLabInfrastructure brauchst du nicht.
2. **EF-Werkzeug holen**, im Ordner `backend/`:
   `dotnet tool restore`
3. **`.env` anlegen**, im Wurzelordner:
   `cp .env.example .env`
   Die Vorlage enthält fertige Entwicklerwerte, passend zu `appsettings.Development.json` und `scripts/create-test-token.sh`. Nichts ändern.
4. **Frontend-Pakete holen**, im Ordner `frontend/LanPlanner/`:
   `yarn install`

Danach wählst du Weg A oder Weg B.

Die `.env` kommt nie ins Git; nur `.env.example` und `appsettings.Development.json` mit reinen Entwicklerwerten liegen im Repo.

### Weg A: ganzer Stack in Containern

Prüft, ob alles zusammen startet. Eine Anmeldung gibt es hier nicht.

1. Im Wurzelordner:
   `podman compose up -d --build`
2. `podman compose ps -a` zeigt `migrate` mit `Exited (0)`, `db`, `api` und `frontend` laufen.
3. `http://localhost:8080` öffnen (mit `http://`). Die App lädt, Aufrufe an `/api` antworten mit **401**. Das ist richtig so.

### Weg B: Datenbank im Container, API und Frontend direkt

So arbeitest du mit Anmeldung, Breakpoints und Hot Reload.

1. **Datenbank und Migrator starten**, im Wurzelordner. `migrate` startet `db` mit, bringt das Schema auf Stand und beendet sich:
   `podman compose up -d migrate`
   Laufen noch `api` und `frontend` aus Weg A, vorher `podman compose stop api frontend`.
2. **API starten**, im Wurzelordner:
   `dotnet run --project backend/src/LanPlanner.Api`
   Sie lauscht auf `http://localhost:5275`, Swagger unter `http://localhost:5275/swagger`.
3. **Frontend mit Token starten**, im Ordner `frontend/LanPlanner/`:
   - Linux / Git Bash:
     `LANPLANNER_DEV_TOKEN=$(../../scripts/create-test-token.sh ich@test.de) yarn start`
   - PowerShell (Token vorher in Git Bash erzeugen und einsetzen):
     `$env:LANPLANNER_DEV_TOKEN="<token>"; yarn start`
4. `http://localhost:4200` öffnen. Der Dev-Server leitet `/api` an die API weiter und hängt den Token als `Cf-Access-Jwt-Assertion` an (`proxy.conf.mjs`). Prüfen lässt sich das mit `http://localhost:4200/api/users/me`: Jede Antwort außer 401 zeigt, dass Proxy und Token funktionieren. Für eine noch nicht registrierte E-Mail kommt 403 `User.ActorNotRegistered`. Eine Registrierung in der App gibt es erst ab Phase 6, S7.

Fehlt `LANPLANNER_DEV_TOKEN`, warnt `yarn start` in der Konsole, und die API antwortet mit 401.

### Frontend bauen und testen

Im Ordner `frontend/LanPlanner/`:

1. **Pakete holen:** `yarn install`
2. **Bauen:** `yarn build`
3. **Tests:** `yarn test`
4. **Lint und Format (nur lokal, noch nicht in der CI):** `yarn lint` und `yarn format:check`. `yarn format` formatiert alle Dateien.

Die Tests laufen mit Vitest in Node (jsdom simuliert den Browser), ein Chrome ist nicht nötig. `yarn test` läuft einmal durch, genauso wie in der CI (`.github/workflows/ci.yml`). Was lokal grün ist, sollte im PR auch grün sein. Zum Weiterlaufen bei jeder Änderung: `yarn ng test`.

Die Sass-Warnungen von Bootstrap (`@import rules are deprecated`) sind in `angular.json` unter `stylePreprocessorOptions` stummgeschaltet. Bootstrap 5.3 unterstützt `@use` noch nicht.

### Test-Token erzeugen

Test-Tokens kommen aus `scripts/create-test-token.sh` und sind **1 Stunde** gültig. Danach antwortet die API mit 401.

1. Im Wurzelordner Token erzeugen (optional mit E-Mail als Argument, pro Registrierungstest eine neue):
   `./scripts/create-test-token.sh ich@test.de`
2. Verwenden:
   - Weg B: `yarn start` mit neuem `LANPLANNER_DEV_TOKEN` neu starten (die Variable wird nur beim Start gelesen).
   - Swagger: „Authorize“, Token in `Cf-Access-Jwt-Assertion` einfügen (ohne `Bearer`).

Am sichersten übernimmst du die Ausgabe per `$(…)` wie in Weg B. Beim Kopieren von Hand entstehen leicht kaputte Tokens.

Secret, Issuer und Audience im Skript müssen zu `AccessJwt` in `appsettings.Development.json` und zu den `ACCESSJWT_*`-Werten in `.env.example` passen. Das Skript braucht Bash und `openssl`; unter Windows läuft es in Git Bash.

## Server (Prod)

Auf dem Server läuft dasselbe Setup ohne Entwicklerwerte: kein Test-Token, keine offenen Ports, echte Cloudflare-Werte.

Startbefehl für den Server: `podman compose -f compose.yaml -f compose.homelab.yaml up -d --build`. Wegen `-f` lädt Compose die Override-Datei nicht.

**Alle** `podman compose`-Befehle auf dem Server brauchen diese beiden `-f`, auch `ps`, `logs` und `exec`. Sonst lädt Compose die Override-Datei und öffnet Ports.

**Voraussetzung:** Docker oder Podman mit Compose, Git, und der Cloudflare-Tunnel zeigt wie beim Durchstich auf Caddy. Caddy (HomeLabInfrastructure) läuft und hat das Netz `homelab-proxy` angelegt.

### Erstes Einrichten

1. **Repos klonen:** `LanPlanner` und `HomeLabInfrastructure`.
2. **Caddyfile:** den Block `http://localhost { … }` löschen. Nur `http://lan.suchtisamwerk.com` bleibt.
3. **LanPlanner-`.env` neu schreiben, nicht aus `.env.example` kopieren.** Die Vorlage enthält öffentliche Entwicklerwerte; mit ihnen könnte sich jeder per Skript einen gültigen Token bauen. Die Server-`.env` enthält genau diese Zeilen:
   - `POSTGRES_USER=lanplanner`
   - `POSTGRES_DB=lanplanner`
   - `POSTGRES_PASSWORD=<eigenes langes Passwort, nur Buchstaben und Ziffern>`
   - `ACCESSJWT_ISSUER=https://vertraumirbruder.cloudflareaccess.com`
   - `ACCESSJWT_AUDIENCE=<AUD-Tag der Access-App>`
   - `ACCESSJWT_JWKSURL=https://vertraumirbruder.cloudflareaccess.com/cdn-cgi/access/certs`
4. **`.env` prüfen**, im LanPlanner-Ordner:
   `grep -nE 'SIGNINGKEY|Gj3X95bqAMoC|local-dev|lanplanner-local' .env`
   Die Ausgabe muss **leer** sein. Jede Zeile, die erscheint, ist ein Entwicklerwert und muss raus.
5. **Caddy starten**, im Caddy-Ordner: `podman compose up -d`
6. **LanPlanner starten**, im LanPlanner-Ordner:
   `podman compose -f compose.yaml -f compose.homelab.yaml up -d --build`
7. **Prüfen:** `podman compose -f compose.yaml -f compose.homelab.yaml ps -a` zeigt `migrate` mit `Exited (0)`, `api` und `frontend` laufen. Dann `https://lan.suchtisamwerk.com` im Browser.

### Neue Version einspielen

1. Im LanPlanner-Ordner `git pull`.
2. **Backup ziehen**, bevor neue Migrationen laufen:
   `podman compose -f compose.yaml -f compose.homelab.yaml exec -T db pg_dump -U <POSTGRES_USER> -Fc <POSTGRES_DB> > backup_$(date +%F_%H%M).dump`
3. `podman compose -f compose.yaml -f compose.homelab.yaml up -d --build`
4. Wie oben prüfen. Endet `migrate` nicht mit 0, startet die API nicht; den Grund zeigt `podman compose -f compose.yaml -f compose.homelab.yaml logs migrate`.

## Mit Migrationen arbeiten

Migrationen legst du auf dem Entwickler-PC an; ausgeführt werden sie nur vom Migrator-Container. Die API migriert nie selbst.

Alle Befehle laufen im Ordner `backend/`:

1. **Prüfen, ob eine Migration fehlt:**
   `dotnet ef migrations has-pending-model-changes --project src/LanPlanner.Infrastructure --startup-project src/LanPlanner.Api`
2. **Migration anlegen:**
   `dotnet ef migrations add <Name> --project src/LanPlanner.Infrastructure --startup-project src/LanPlanner.Api`
3. **SQL ansehen**, bevor es in den Betrieb geht:
   `dotnet ef migrations script --idempotent --project src/LanPlanner.Infrastructure --startup-project src/LanPlanner.Api`
   Achte auf `DropColumn` oder `DropTable`, wo du umbenennen wolltest, und auf neue Pflichtspalten bei Tabellen mit Daten.
4. **Lokal testen**, im Wurzelordner: `podman compose up -d --build`. Das neue Bundle enthält die Migration, `migrate` muss mit `Exited (0)` enden.

Das Bundle baut die Docker-Stufe `migrator-build`. Damit die API dabei starten kann, setzt sie Scheinwerte per `ENV` für `ConnectionStrings__LanPlanner` und `AccessJwt__*`; eine Verbindung wird beim Bauen nicht geöffnet.

## Typische Stolpersteine

| Meldung                                                            | Ursache                                                       | Lösung                                                                                             |
| ------------------------------------------------------------------ | ------------------------------------------------------------- | -------------------------------------------------------------------------------------------------- |
| Weg A: API antwortet 401                                           | Im Container-Stack hängt niemand einen Token an               | normal; zum Arbeiten mit Anmeldung Weg B                                                           |
| Weg B: API antwortet 401                                           | `LANPLANNER_DEV_TOKEN` fehlt, ist abgelaufen (1 h) oder kaputt | neuen Token per `$(…)` erzeugen, `yarn start` neu starten                                          |
| Weg B: `/api` nicht erreichbar (Proxy-Fehler)                      | API läuft nicht auf `localhost:5275`                          | `dotnet run` starten, Ausgabe `Now listening on` prüfen                                            |
| Firefox: `SSL_ERROR_RX_RECORD_TOO_LONG`                            | Firefox ruft `https://` auf, lokal gibt es nur `http://`      | `http://localhost:8080` komplett eintippen                                                         |
| `bind: address already in use` (8080 oder 5432)                    | Port belegt, z. B. durch einen anderen Stack                  | anderen Dienst stoppen, dann `podman compose up -d`                                                |
| `network homelab-proxy not found`                                  | `compose.homelab.yaml` geladen, aber Caddy läuft nicht        | lokal ohne `-f` starten; auf dem Server zuerst Caddy hochfahren                                    |
| `migrate` endet mit 1: `PendingModelChangesWarning`                | Modell geändert, Migration fehlt                              | `dotnet ef migrations add <Name> …`, dann `up -d --build`                                          |
| `password authentication failed`                                   | Volume wurde mit anderem Passwort angelegt                    | lokal: `podman compose down -v` (löscht Testdaten); auf dem Server nie                             |
| `dotnet ef`: `ConnectionStrings:LanPlanner ist nicht konfiguriert` | `appsettings.Development.json` fehlt oder ist leer            | Datei aus dem Repo holen bzw. Connection String eintragen                                          |
| `./scripts/create-test-token.sh`: `Keine Berechtigung`             | Ausführrecht fehlt (z. B. alter Klon)                         | `bash scripts/create-test-token.sh …` oder `chmod +x scripts/create-test-token.sh`                 |
| `libgssapi_krb5.so.2` nicht gefunden                               | Kerberos-Bibliothek fehlt im Migrator-Image                   | harmlos, ignorieren                                                                                |
| `Failed to determine the https port for redirect`                  | API im Container spricht nur http                             | harmlos, ignorieren                                                                                |
| `Der Befehl 'yarn' wurde nicht gefunden`                           | corepack nicht aktiviert                                      | `corepack enable` (Node 22 über nvm, siehe Neuer Entwickler-PC); nicht `cmdtest` installieren      |
| `corepack enable`: Berechtigungsfehler                             | Node stammt aus `apt` (`which node` zeigt `/usr/bin/node`)    | Node 22 über nvm installieren, Terminal neu öffnen                                                 |
| `yarn start`: `http proxy error` … `ECONNREFUSED 127.0.0.1:5275`   | `yarn start` erwartet die API auf `localhost:5275` (Weg B), sie läuft dort nicht | `podman compose stop api frontend`, dann `dotnet run --project backend/src/LanPlanner.Api` |

Nie die lokale `.env` auf den Server kopieren und nie eine `.env` committen.

## Dateien

| Datei                                                     | Repo                  | Im Git   | Zweck                                                                    |
| --------------------------------------------------------- | --------------------- | -------- | ------------------------------------------------------------------------ |
| `compose.yaml`                                            | LanPlanner            | ja       | db, migrate, api, frontend; ohne Ports und ohne fremdes Netz             |
| `compose.override.yaml`                                   | LanPlanner            | ja       | nur lokal: Ports `127.0.0.1:8080` und `127.0.0.1:5432`                   |
| `compose.homelab.yaml`                                    | LanPlanner            | ja       | nur Server: Frontend im Netz `homelab-proxy` als `lanplanner-web`        |
| `.env.example`                                            | LanPlanner            | ja       | fertige Entwicklerwerte; auf dem Server nie kopieren                     |
| `.env`                                                    | LanPlanner            | **nein** | Datenbank-Zugang, `ACCESSJWT_*`                                          |
| `scripts/create-test-token.sh`                            | LanPlanner            | ja       | lokaler Test-Token, 1 Stunde gültig                                      |
| `backend/Dockerfile`                                      | LanPlanner            | ja       | Stufen `build`, `migrator-build`, `migrator`, `runtime`                  |
| `backend/.config/dotnet-tools.json`                       | LanPlanner            | ja       | `dotnet-ef` 10.0.13                                                      |
| `backend/src/LanPlanner.Api/appsettings.Development.json` | LanPlanner            | ja       | reine Entwicklerwerte für `dotnet run` und `dotnet ef`                   |
| `frontend/LanPlanner/nginx.conf`                          | LanPlanner            | ja       | Angular ausliefern, `/api/` an `api:8080`, `/api/hubs/` mit WebSocket-Upgrade |
| `frontend/LanPlanner/proxy.conf.mjs`                      | LanPlanner            | ja       | Weg B: `/api` an `localhost:5275`, Token aus `LANPLANNER_DEV_TOKEN`, `ws: true` für SignalR |
| `Caddyfile` + `compose.yaml`                              | HomeLabInfrastructure | ja       | nur Server: Caddy, legt das Netz `homelab-proxy` an                      |

Die Entwicklerwerte stehen an drei Stellen: `scripts/create-test-token.sh` (Secret, Issuer, Audience), `appsettings.Development.json` (dazu das db-Passwort), `.env.example` (alles). Wer einen Wert ändert, ändert alle Stellen.
