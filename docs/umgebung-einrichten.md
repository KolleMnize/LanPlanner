# LanPlanner – Umgebung einrichten (Dev & Prod)

Stand: 2026-12-05

## Überblick

Alle Anfragen laufen über Caddy ins Frontend; nginx reicht `/api` an die API weiter, API und Datenbank bleiben intern.

```text
Browser ──▶ Cloudflare ──▶ Caddy ──▶ ┌─ LanPlanner-Compose ───────────────────┐
  HTTPS     Access+Tunnel  homelab-  │ Frontend ──/api──▶ API                 │
                           caddy     │ lanplanner-web     ASP.NET :8080       │
                                     │                      │                 │
                                     │ Migrator ─────────▶ Datenbank          │
                                     │ einmal vor API      Postgres 17        │
                                     └────────────────────────────────────────┘
```

Nur das Frontend hängt zusätzlich im Netz `homelab-proxy`. API und Datenbank sind von außen nicht erreichbar.

Lokal fällt Cloudflare weg: Der Browser spricht unter `http://localhost:8080` direkt mit Caddy, und Caddy hängt das Dev-Token an. Der Migrator läuft bei jedem Start einmal und muss mit Code 0 enden, sonst startet die API nicht.

## Weg einer Anfrage

Eine Anfrage an `http://localhost:8080` geht durch zwei Netze: `homelab-proxy` verbindet Caddy und Frontend, `lanplanner_default` verbindet Frontend, API und Datenbank.

1. **Browser → Caddy:** Podman leitet Port 8080 deines Rechners an Port 80 im Container `homelab-caddy` weiter.
2. **Caddy wählt den Block:** Der Host `localhost` passt auf `http://localhost { … }`. Caddy hängt den Header `Cf-Access-Jwt-Assertion` mit dem Dev-Token an.
3. **Caddy → Frontend:** Den Namen `lanplanner-web` löst der Namensdienst des Netzes `homelab-proxy` auf.
4. **nginx wählt nach Pfad:** `/` und Dateien → Angular-App; `/api/` → weiter an `api:8080` über `lanplanner_default`.
5. **API:** prüft den Token (Signatur, Issuer, Audience, Ablauf), liest den Claim `email` und fragt die Datenbank unter `Host=db`.
6. **Zurück:** Die Antwort läuft denselben Weg zum Browser.

Auf dem Server beginnt der Weg bei Cloudflare: Access meldet an und hängt den echten Token an, der Tunnel bringt die Anfrage zu Caddy, der Block `lan.suchtisamwerk.com` reicht sie ohne eigenen Token weiter. Die API prüft dort gegen die `JwksUrl` von Cloudflare.

Der Block `networks: proxy: name: homelab-proxy, external: true` am Ende der LanPlanner-`compose.yaml` gilt lokal und auf dem Server gleich: Das Netz gehört dem Caddy-Projekt, der LanPlanner benutzt es nur mit.

## Neuer Entwickler-PC

Auf einem neuen PC brauchst du fünf Programme, zwei Repos und zwei `.env`-Dateien; danach startet alles mit zwei Befehlen.

**Installieren:** .NET 10 SDK, Node 22, Podman mit Compose, Git, Google Chrome (für die Frontend-Tests). Unter Windows nach jedem Neustart einmal `podman machine start`.

**Node und Yarn unter Linux:** Node nicht über `apt` installieren (meist veraltet, oft ohne corepack), sondern über [nvm](https://github.com/nvm-sh/nvm):

    nvm install 22
    nvm alias default 22
    corepack enable

Yarn kommt über corepack in der Version aus `packageManager` in `package.json`. `yarn --version` im Frontend-Ordner zeigt dann `4.18.1`. **Nie `apt install cmdtest`**, auch wenn Ubuntu es vorschlägt: Das ist ein anderes Programm, das zufällig auch `yarn` heißt.

1. **Repos klonen:** `LanPlanner` und `HomeLabInfrastructure` (darin liegt Caddy).
2. **EF-Werkzeug holen**, im Ordner `LanPlanner/backend/`:
   `dotnet tool restore`
3. **LanPlanner-`.env` anlegen**, im LanPlanner-Ordner:
   `cp .env.example .env`
   Die Vorlage enthält fertige Entwicklerwerte, passend zu `appsettings.Development.json` und `scripts/create-test-token.sh`. Nichts ändern.
4. **Caddy-`.env` anlegen**, im Caddy-Ordner: `cp .env.example .env`, dann einen Token erzeugen und als `DEV_ACCESS_TOKEN` eintragen (siehe Test-Token erzeugen).
5. **Caddy starten**, im Caddy-Ordner:
   `podman compose up -d`
6. **LanPlanner starten**, im LanPlanner-Ordner, mit der Zusatzdatei für die offene Datenbank-Tür:
   `podman compose -f compose.yaml -f compose.dev.yaml up -d --build`
7. **Prüfen:** `http://localhost:8080` öffnen (mit `http://`). Für Swagger im Ordner `backend/` `dotnet run --project src/LanPlanner.Api --launch-profile http` starten, dann `http://localhost:5275/swagger`.

Die `.env`-Dateien kommen nie ins Git; nur `.env.example` und `appsettings.Development.json` mit reinen Entwicklerwerten liegen im Repo.

### Frontend bauen und testen

Im Ordner `frontend/LanPlanner/`:

1. **Pakete holen:** `yarn install`
2. **Bauen:** `yarn build`
3. **Tests:** `yarn test --watch=false --browsers=ChromeHeadless`

Die Tests laufen mit Karma in einem echten Chrome ohne Fenster, genauso wie in der CI (`.github/workflows/ci.yml`). Was lokal grün ist, sollte im PR auch grün sein.

Google Chrome unter Linux installieren (das `./` ist wichtig, sonst sucht apt im Internet):

    wget https://dl.google.com/linux/direct/google-chrome-stable_current_amd64.deb
    sudo apt install ./google-chrome-stable_current_amd64.deb

Die Sass-Warnungen `@import rules are deprecated` beim Bauen sind bekannt und harmlos.

### Test-Token erzeugen

Der Dev-Token für Caddy kommt aus `scripts/create-test-token.sh` und ist **1 Stunde** gültig. Danach antwortet die API mit 401, bis ein neuer Token in der Caddy-`.env` steht.

1. Im LanPlanner-Ordner Token erzeugen (optional mit E-Mail als Argument):
   `./scripts/create-test-token.sh ich@example.com`
2. Ausgabe als `DEV_ACCESS_TOKEN=...` in die Caddy-`.env` eintragen.
3. Im Caddy-Ordner `podman compose up -d`.

Secret, Issuer und Audience im Skript müssen zu `AccessJwt` in `appsettings.Development.json` und zu den `ACCESS_JWT_*`-Werten der lokalen `.env` passen. Das Skript braucht Bash und `openssl`; unter Windows läuft es in Git Bash.

## Server (Prod)

Auf dem Server läuft dasselbe Setup ohne Entwicklerwerte: kein Dev-Token, keine offene Datenbank-Tür, echte Cloudflare-Werte.

**Voraussetzung:** Docker oder Podman mit Compose, Git, und der Cloudflare-Tunnel zeigt wie beim Durchstich auf Caddy.

### Erstes Einrichten

1. **Repos klonen:** `LanPlanner` und `HomeLabInfrastructure`.
2. **Caddyfile:** den Block `http://localhost { … }` löschen. Nur `http://lan.suchtisamwerk.com` bleibt. Die Caddy-`.env` braucht keinen `DEV_ACCESS_TOKEN`.
3. **LanPlanner-`.env` neu schreiben, nicht aus `.env.example` kopieren.** Die Vorlage enthält öffentliche Entwicklerwerte; mit ihnen könnte sich jeder per Skript einen gültigen Token bauen. Die Server-`.env` enthält genau diese Zeilen:
   - `POSTGRES_USER=lanplanner`
   - `POSTGRES_DB=lanplanner`
   - `POSTGRES_PASSWORD=<eigenes langes Passwort, nur Buchstaben und Ziffern>`
   - `ACCESS_JWT_ISSUER=https://vertraumirbruder.cloudflareaccess.com`
   - `ACCESS_JWT_AUDIENCE=<AUD-Tag der Access-App>`
   - `ACCESS_JWT_JWKS_URL=https://vertraumirbruder.cloudflareaccess.com/cdn-cgi/access/certs`
4. **`.env` prüfen**, im LanPlanner-Ordner:
   `grep -nE 'SIGNING_KEY|=dev$|local-dev|lanplanner-local' .env`
   Die Ausgabe muss **leer** sein. Jede Zeile, die erscheint, ist ein Entwicklerwert und muss raus.
5. **Caddy starten**, im Caddy-Ordner: `podman compose up -d`
6. **LanPlanner starten**, im LanPlanner-Ordner, **ohne** `compose.dev.yaml`:
   `podman compose up -d --build`
7. **Prüfen:** `podman compose ps -a` zeigt `migrate` mit `Exited (0)`, `api` und `frontend` laufen. Dann `https://lan.suchtisamwerk.com` im Browser.

### Neue Version einspielen

1. Im LanPlanner-Ordner `git pull`.
2. **Backup ziehen**, bevor neue Migrationen laufen:
   `podman compose exec -T db pg_dump -U <POSTGRES_USER> -Fc <POSTGRES_DB> > backup_$(date +%F_%H%M).dump`
3. `podman compose up -d --build`
4. Wie oben prüfen. Endet `migrate` nicht mit 0, startet die API nicht; den Grund zeigt `podman compose logs migrate`.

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
4. **Lokal testen:** `podman compose -f compose.yaml -f compose.dev.yaml up -d --build`. Das neue Bundle enthält die Migration, `migrate` muss mit `Exited (0)` enden.

Das Bundle baut die Docker-Stufe `migrator-build`. Damit die API dabei starten kann, setzt sie Scheinwerte per `ENV` für `ConnectionStrings__LanPlanner` und `AccessJwt__*`; eine Verbindung wird beim Bauen nicht geöffnet.

## Typische Stolpersteine

Die meisten Fehler kommen von der Startreihenfolge, alten Werten in Containern oder Firefox. Merkregel: **Caddy zuerst hoch, zuletzt runter**, denn Caddy besitzt das Netz `homelab-proxy`.

| Meldung                                                            | Ursache                                                    | Lösung                                                                                             |
| ------------------------------------------------------------------ | ---------------------------------------------------------- | -------------------------------------------------------------------------------------------------- |
| Firefox: `SSL_ERROR_RX_RECORD_TOO_LONG`                            | Firefox ruft `https://` auf, lokal gibt es nur `http://`   | `http://localhost:8080` komplett eintippen                                                         |
| `bind: address already in use` (8080)                              | Frontend hat noch einen eigenen `ports:`-Eintrag           | `ports` beim Frontend löschen, Caddy belegt 8080                                                   |
| Caddy: `no such host`                                              | Caddy hat ein altes Caddyfile oder ein anderes Netz        | LanPlanner runter, Caddy `down` + `up -d`, LanPlanner `up -d`                                      |
| `migrate` endet mit 1: `PendingModelChangesWarning`                | Modell geändert, Migration fehlt                           | `dotnet ef migrations add <Name> …`, dann `up -d --build`                                          |
| `password authentication failed`                                   | Volume wurde mit anderem Passwort angelegt                 | lokal: `podman compose down -v` (löscht Testdaten); auf dem Server nie                             |
| `dotnet ef`: `ConnectionStrings:LanPlanner ist nicht konfiguriert` | `appsettings.Development.json` fehlt oder ist leer         | Datei aus dem Repo holen bzw. Connection String eintragen                                          |
| API antwortet lokal plötzlich 401                                  | Dev-Token nach 1 Stunde abgelaufen                         | neuen Token erzeugen (Test-Token erzeugen), Caddy `up -d`                                          |
| Neuer Dev-Token wirkt nicht                                        | Umgebungsvariablen gelten ab Container-Start               | im Caddy-Ordner `podman compose up -d` (nicht `caddy reload`)                                      |
| `libgssapi_krb5.so.2` nicht gefunden                               | Kerberos-Bibliothek fehlt im Migrator-Image                | harmlos, ignorieren                                                                                |
| `Der Befehl 'yarn' wurde nicht gefunden`                           | corepack nicht aktiviert                                   | `corepack enable` (Node 22 über nvm, siehe Neuer Entwickler-PC); nicht `cmdtest` installieren      |
| `corepack enable`: Berechtigungsfehler                             | Node stammt aus `apt` (`which node` zeigt `/usr/bin/node`) | Node 22 über nvm installieren, Terminal neu öffnen                                                 |
| Karma: `No binary for Chrome browser`                              | Chrome fehlt                                               | Google Chrome installieren (siehe Frontend bauen und testen) oder `CHROME_BIN` auf Chromium setzen |

Nie `compose.dev.yaml` auf dem Server benutzen und nie eine `.env` committen.

## Dateien

Zum Betrieb gehören dreizehn Dateien in zwei Repos; zwei davon kommen nie ins Git.

| Datei                                                     | Repo                  | Im Git   | Zweck                                                                             |
| --------------------------------------------------------- | --------------------- | -------- | --------------------------------------------------------------------------------- |
| `compose.yaml`                                            | LanPlanner            | ja       | db, migrate, api, frontend; Frontend im Netz `homelab-proxy` als `lanplanner-web` |
| `compose.dev.yaml`                                        | LanPlanner            | ja       | nur lokal: Datenbank-Port `127.0.0.1:5432`                                        |
| `.env.example`                                            | LanPlanner            | ja       | fertige Entwicklerwerte; auf dem Server nie kopieren                              |
| `.env`                                                    | LanPlanner            | **nein** | Datenbank-Zugang, `ACCESS_JWT_*`                                                  |
| `scripts/create-test-token.sh`                            | LanPlanner            | ja       | lokaler Test-Token, 1 Stunde gültig                                               |
| `backend/Dockerfile`                                      | LanPlanner            | ja       | Stufen `build`, `migrator-build`, `migrator`, `runtime`                           |
| `backend/.config/dotnet-tools.json`                       | LanPlanner            | ja       | `dotnet-ef` 10.0.13                                                               |
| `backend/src/LanPlanner.Api/appsettings.Development.json` | LanPlanner            | ja       | reine Entwicklerwerte für `dotnet run` und `dotnet ef`                            |
| `frontend/LanPlanner/nginx.conf`                          | LanPlanner            | ja       | Angular ausliefern, `/api/` an `api:8080`                                         |
| `Caddyfile` + `compose.yaml`                              | HomeLabInfrastructure | ja       | Caddy, legt das Netz `homelab-proxy` an                                           |
| `.env.example` (Caddy)                                    | HomeLabInfrastructure | ja       | leeres `DEV_ACCESS_TOKEN=` mit Hinweis aufs Skript                                |
| `.env` (Caddy)                                            | HomeLabInfrastructure | **nein** | `DEV_ACCESS_TOKEN`, nur lokal                                                     |

Das Dev-Secret steht an drei Stellen: `scripts/create-test-token.sh`, `appsettings.Development.json`, `.env.example`. Wer es ändert, ändert alle drei.
