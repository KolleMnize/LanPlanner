# LanPlanner – Phase 6: Umsetzungsplan Frontend

Stand: 2026-12-20 · Basis: `main` nach Abschluss von Phase 5 (#127) · Entscheidungen (F…) und Annahmen (A…) aus `phase5.md` gelten weiter. Dieser Plan ändert keine davon, er ergänzt F22–F36 und A15–A31. Aktuelle Phase: siehe `docs/plan/README.md`

## 1. Entscheidungen (bestätigt am 2026-12-20)

| Nr. | Thema                   | Entscheidung                                                                                                                                                                                                                     |
| --- | ----------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| F22 | Basis                   | Frontend wird neu aufgesetzt (aktuelles Angular, `angular-new-app`). `Dockerfile`, `nginx.conf` und `proxy.conf.mjs` werden übernommen, die alten Views (`home`, `events`, `catalog`) verworfen                                  |
| F23 | Komponentenbibliothek   | Bootstrap + ng-bootstrap (Angular-Komponenten statt Bootstrap-JS und Popper). Aussehen über Sass-Variablen. Geprüft und verworfen: Siemens Element, Angular Material, Tailwind + Headless (Spartan/CDK)                            |
| F24 | API-Client              | Generiert aus dem OpenAPI-Schema, keine handgeschriebenen DTOs                                                                                                                                                                   |
| F25 | Schema                  | Das Backend schreibt `openapi.json` beim Build als Datei ins Repo. Die API muss dafür nicht laufen                                                                                                                                 |
| F26 | Zustand                 | Signals + Services, ein Store-Service pro Feature. Kein NgRx                                                                                                                                                                      |
| F27 | Live-Updates            | Wie A7: Bei `LanPartyChanged`/`CatalogChanged` lädt die betroffene Ansicht neu. Nach einem Reconnect tritt der Client der Gruppe der offenen LanParty wieder bei und lädt die offene Ansicht neu (verpasste Signale)               |
| F28 | Zielgerät               | Desktop zuerst. Das Handy muss benutzbar sein                                                                                                                                                                                    |
| F29 | Tests                   | Vitest für Unit- und Komponententests (ersetzt Karma/Jasmine), dazu wenige Playwright-E2E-Tests für den Abstimmungsablauf                                                                                                        |
| F30 | KI-Grundlage            | Im Repo: offizielle Angular-Skills (`angular-developer`, `angular-new-app`) unter `.claude/skills/`, Angular CLI MCP-Server in `.mcp.json`, Frontend-Regeln in `frontend/CLAUDE.md`                                                |
| F31 | Design                  | Design-Skill `frontend-design` (Anthropic-Plugin, jeder installiert ihn selbst). Weg: Vorbilder → Wegwerf-Prototypen (Katalog, Ranking) → `docs/design.md`. Jede Frontend-Karte verweist auf `docs/design.md`                   |
| F32 | Namen von Personen      | Backend-Erweiterung in Phase 6: `ParticipantDto`, `RatingDto` und Besitzer bekommen den Namen, `UserDto` bekommt `Id` und `IsAdmin`                                                                                                 |
| F33 | Schutzplanken           | In der CI: ESLint (angular-eslint), Prettier-Check, Schema-Check (`openapi.json` und Client neu erzeugen, Abweichung = Fehler). `pr-reviewer` prüft Frontend-PRs zusätzlich gegen `frontend/CLAUDE.md` und `docs/design.md`         |
| F34 | Sprache                 | Oberfläche nur auf Deutsch, Texte fest im Template, kein i18n-Gerüst                                                                                                                                                               |
| F35 | Liefertermin            | **Bestätigt 2026-12-20:** Ein MVP läuft spätestens am 25.12. auf dem Server und ist von den Gamern nutzbar. Umfang und Tagesplan in Abschnitt 4a. Der Deploy auf dem Server (S25 aus Phase 5) wird dafür aus Phase 7 vorgezogen. Steve hilft nicht mit, alles läuft nacheinander |
| F36 | Schnitt für das MVP     | **Bestätigt 2026-12-20:** Nach dem 25.12. kommen S4 (Design-Prototypen, stattdessen ein Bootswatch-Theme), S6 (Namen in den DTOs), S9, S12, S19, S20, Umbenennen, Spieleranzahl ändern, Besitz melden, Moderatoren ernennen/entlassen sowie ESLint, Prettier und Schema-Check in der CI. Die Entscheidungen F23–F33 bleiben gültig, ihre Umsetzung verschiebt sich nur. **Geändert 2026-12-20 (#145):** S9 schlank (Details ohne Namen) und „Modus hinzufügen“ in S10 schlank gehören zum MVP, weil nach dem Anlegen eines Spiels direkt die Detailseite öffnet. **Geändert 2026-12-22 (#153):** S6 vorgezogen, damit S14 Teilnehmer gleich mit Namen zeigt |

Bereits aus Phase 5 entschieden und hier umgesetzt: F4 (Namensdialog beim ersten Login), A9 (30 Zeichen nur im Frontend), R1 (eingeschränkte Sicht für Nicht-Teilnehmer), F15 (Darstellung des Rankings), A7 (Signale statt Daten).

## 2. Annahmen (bestätigt am 2026-12-20)

| Nr. | Annahme                                                                                                                                                                                                                                                       | Blockiert |
| --- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------- |
| A15 | Der Generator für den API-Client wird in S3 gewählt. Bedingungen: erzeugt Angular-Services auf `HttpClient`, funktioniert mit Standalone-Komponenten, braucht kein Java. Kandidaten: `ng-openapi-gen`, `@hey-api/openapi-ts`. Der erzeugte Code liegt im Repo   | S3        |
| A16 | Die Schema-Datei entsteht über das Build-Werkzeug des gewählten OpenAPI-Pakets (Swashbuckle CLI oder `Microsoft.Extensions.ApiDescription.Server`). Die Scheinwerte aus A8 (`AccessJwt`, Connection String) reichen, damit die API dafür startet          | S3        |
| A17 | Die Anmeldung bleibt außerhalb des Frontends: Cloudflare setzt `Cf-Access-Jwt-Assertion`, lokal setzt der Proxy das Test-Token. Das Frontend kennt kein Token und hat keine Login-Seite                                                                         | S7        |
| A18 | Erster Login: `GET api/users/me` liefert `User.ActorNotRegistered` (403) → das Frontend zeigt den Namensdialog, `POST api/users/me` registriert. `User.NameAlreadyTaken` (409) erscheint im Dialog am Feld                                                     | S7        |
| A19 | Namen sieht jeder registrierte Gamer, soweit er die Daten ohnehin sehen darf. Teilnehmernamen nur für Teilnehmer (R1), Namen bei Bewertungen und Besitzern für alle. Eine Migration ist nicht nötig, die Namen kommen per Join                                 | S5, S6    |
| A20 | Admin-Knöpfe (Spiel löschen, Modus entfernen) und Moderator-Knöpfe erscheinen nur bei passender Rolle (`IsAdmin` aus `/me`, `IsModerator` aus den Teilnehmern). Das Backend prüft weiter selbst                                                                | S12, S15  |
| A21 | Beim Verlassen der Detailseite einer LanParty und beim Verlassen der LanParty ruft der Client `LeaveLanParty` am Hub auf. Damit ist L4 aus S24 auf Client-Seite abgedeckt, das Backend bleibt unverändert                                                     | S14       |
| A22 | Fehler aus dem Backend (ProblemDetails) zeigt ein zentraler Baustein als Meldung an. Bei `…ConcurrentlyModified` (409) lautet die Meldung „Zwischenzeitlich geändert“, danach lädt die Ansicht neu. Fachliche 409 (Name vergeben) erscheinen am Feld           | S7, S10   |
| A23 | Ordnerstruktur: `src/app/core/` (Live-Verbindung, Fehleranzeige, aktueller Nutzer), `src/app/api/` (generiert, nicht von Hand ändern), `src/app/features/<feature>/` mit Seiten (Smart), Komponenten (Dumb) und `<feature>.store.ts`. Wird in S1 festgelegt   | S1        |
| A24 | `frontend/CLAUDE.md` folgt dem Muster im Repo-Wurzelordner: Die Regeln stehen in `frontend/AGENTS.md`, `frontend/CLAUDE.md` bindet sie per `@AGENTS.md` ein. So gelten sie für jedes Agent-Werkzeug                                                            | S2        |
| A25 | `AGENTS.md` (Abschnitt 1: Stack und Befehle) und `.github/workflows/ci.yml` werden in S1 auf Vitest, Lint und Prettier umgestellt                                                                                                                              | S1        |
| A26 | E2E-Tests laufen lokal gegen den Compose-Stack mit Test-Token, nicht in der CI. Ob sie später in die CI kommen, entscheidet Phase 7                                                                                                                             | S19       |
| A27 | Die Wegwerf-Prototypen aus S4 werden nicht gemergt. Ins Repo kommen nur `docs/design.md` und die Sass-Variablen. Die Screenshots der Vorbilder liegen unter `docs/design/vorbilder/`                                                                            | S4        |
| A29 | Zeitbudget bis zum 25.12. ca. 17 h: Sonntag 20.12. ca. 6 h, zwei Nachmittage je ca. 3,5 h, 24.12. ca. 4 h. Das MVP braucht ca. 17–19 h, es gibt also keinen Puffer                                                                                  | 4a        |
| A30 | Der erste Deploy auf den Server kommt am ersten Nachmittag direkt nach dem Durchstich und nicht erst am 24.12. So fallen Probleme mit Server, Cloudflare und Backup früh auf. Am 24.12. wird nur noch aktualisiert                                     | 4a        |
| A31 | Reihenfolge beim Streichen, wenn die Zeit nicht reicht: 1. Bewerten (S11), 2. Abstimmung schließen (S15, nur öffnen bleibt), 3. Live-Updates in Details und Ranking (Knopf „Neu laden“ statt Signal), 4. Spiel anlegen im Frontend (S10, ein Admin legt Spiele über Swagger an) | 4a        |
| A28 | Phase 6 ändert `backend/src/LanPlanner.Domain/**` nicht und braucht keine Migration. Backend-Änderungen betreffen nur DTOs, Abfragen und den Build (S3, S5, S6)                                                                                                | S3, S5, S6 |

## 3. Zielbild

```text
features/<feature>/
  Seite (Smart) ──► <Feature>Store (Signals) ──► api/ (generiert) ──► HttpClient ──► /api ──► Backend
        │                     ▲
        ▼                     │ reload()
  Komponenten (Dumb)    core/live (SignalR, /api/hubs/live)
                          LanPartyChanged(id) → Store der offenen LanParty
                          CatalogChanged(id)  → Katalog-, Spiel- und Ranking-Store
                          Reconnect           → Gruppe neu beitreten, offene Ansicht neu laden
```

Ablauf einer Seite, immer gleich: Store lädt beim Öffnen → Seite zeigt Laden/Leer/Fehler/Daten → Aktion ruft den generierten Client → bei Erfolg kommt das Signal, der Store lädt neu → bei Fehler zeigt `core` die Meldung (A22).

Schema-Kette (F24, F25, F33):

```text
Backend-Build ──► openapi.json (im Repo) ──► Generator ──► src/app/api/ (im Repo)
CI: beides neu erzeugen → git diff leer, sonst rot
```

## 4a. MVP bis 25.12. (F35, F36)

Gilt vor Abschnitt 4. Sessions sind nach Abschnitt 4 benannt, „schlank“ heißt: nur der genannte Teil. Wer hinter dem Plan liegt, streicht nach A31.

| Termin             | Sessions                                                                                                                                                                                                                         | ca.   |
| ------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----- |
| So 20.12.          | S1 schlank (ohne ESLint/Prettier in der CI, Bootswatch-Theme wählen) · S2 schlank (nur Angular-Skills + CLI-MCP) · S3 schlank (ohne Schema-Check in der CI) · S5 · S7                                                              | 6 h   |
| Nachmittag 1       | S8 · **Deploy auf dem Server** (S25-Rest aus Phase 5: Backup, `compose.homelab.yaml`, `.env`, Durchlauf), A30                                                                                                                       | 3,5 h |
| Nachmittag 2       | S9 schlank (Details ohne Namen) · S10 schlank (Spiel mit Standardmodus anlegen → Detailseite, Modus hinzufügen) · S21 · S13 · S14 schlank (Teilnehmer mit Namen dank S6, verlassen, Hub-Gruppe, `LanPartyChanged`)                                                                                                      | 3,5 h |
| Do 24.12.          | S15 schlank (nur Abstimmung öffnen/schließen) · S16 · S17 + S18 · Deploy aktualisieren                                                                                                                                             | 4 h   |
| Puffer (kein Slot) | S11 schlank (nur Bewerten). Erster Streichkandidat nach A31                                                                                                                                                                       | 1 h   |

Seit S6 (vorgezogen, #153) zeigen Teilnehmerlisten die Namen, die eigene Zeile wird über `Id` aus `/me` als „du“ markiert. Moderator-Knöpfe hängen an `IsModerator` des eigenen Eintrags.

## 4. Reihenfolge

Jede Zeile ist eine Session (1–2 h), endet mit grünen Tests und Commit. Frontend-Karten nennen die betroffenen Screens und verweisen auf `docs/design.md`. Jede Frontend-Session enthält Lade-, Leer- und Fehlerzustand ihrer Ansicht. Block H poliert nur noch nach.

### Block A – Grundlage

| S   | Branch                      | Inhalt                                                                                                                                                                                                                                                          | Hängt ab von |
| --- | --------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------ |
| S1  | `chore/frontend-reset`      | **Erledigt 2026-12-20 (#131).** Angular 22 neu erzeugt (zoneless, Vitest + jsdom), alte Views und Karma entfernt, `Dockerfile`/`nginx.conf`/`proxy.conf.mjs` unverändert. Bootstrap + ng-bootstrap, Bootswatch `slate` über Sass. angular-eslint und Prettier lokal. Ordner nach A23, Navbar-Shell mit Platzhalter-Startseite, Smoke-Tests. CI, `AGENTS.md` und `docs/umgebung-einrichten.md` auf Vitest. Mit Admin abgestimmte Abweichungen: Skill `angular-new-app` schon in S1; `frontend/LanPlanner/AGENTS.md` schon in S1 (per `--ai-config=open-ai-codex`, ohne `.codex/`). Ursprünglicher Zuschnitt: Neues Angular-Projekt per `angular-new-app` in `frontend/LanPlanner`, alte Views entfernen, `Dockerfile`/`nginx.conf`/`proxy.conf.mjs` übernehmen. Bootstrap + ng-bootstrap, Vitest, angular-eslint, Prettier. Ordnerstruktur (A23). CI und `AGENTS.md` anpassen (A25). Compose-Durchlauf grün | –            |
| S2  | `chore/frontend-ai-tooling` | **Erledigt 2026-12-20 (#133), schlank.** Skill `angular-developer` (angular/angular@ba8db1d), `.mcp.json` mit Angular CLI MCP (`--read-only`, ohne `--root`: Workspace wird vom Repo-Wurzelordner aus gefunden), `frontend/LanPlanner/CLAUDE.md`. Nach dem MVP (F36): `pr-reviewer` für Frontend, `docs/claude-code-einrichten.md`, `frontend-design`. Ursprünglicher Zuschnitt: Angular-Skills unter `.claude/skills/`, Angular CLI MCP in `.mcp.json`, `frontend/AGENTS.md` + `frontend/CLAUDE.md` (A24), `pr-reviewer` um Frontend-Prüfung erweitern, `docs/claude-code-einrichten.md` um MCP und `frontend-design` ergänzen                  | S1           |
| S3  | `chore/openapi-client`      | **Erledigt 2026-12-20 (#135), schlank.** Backend schreibt `openapi.json` bei jedem Build (`ApiDescription.Server`, Scheinkonfiguration nur unter `GetDocument.Insider`), Swagger UI nur in Development. Generator `ng-openapi-gen` 1.1.0, Client in `src/app/api/`, Skript `generate:api`, `provideHttpClient()`. Nach dem MVP (F36): Schema-Check in der CI (F33). 4xx-Antworten (ProblemDetails) sind noch nicht im Schema, kommen mit A22/S7. Mit Admin abgestimmte Abweichungen: Controller mit `[ProducesResponseType]` (sonst keine Antworttypen im Client); Transformer in `OpenApi/` statt `Extensions/`. Ursprünglicher Zuschnitt: Backend schreibt `openapi.json` beim Build (A16), Generator wählen (A15), Client in `src/app/api/` erzeugen, npm-Skript `generate:api`, Schema-Check in der CI (F33) | S1           |

### Block B – Design

| S   | Branch                    | Inhalt                                                                                                                                                                                                                       | Hängt ab von |
| --- | ------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------ |
| S4  | `chore/design-direction`  | **Vorarbeit von dir:** 3–5 Screenshots von Vorbildern. Mit `frontend-design` und `prototype`: Wegwerf-Entwürfe von Katalog und Ranking (Desktop, dazu Handy-Kontrolle). Ergebnis: `docs/design.md` (Farben, Schriften, Abstände, Zustände) und Bootstrap-Sass-Variablen (A27) | S1, S2       |

### Block C – Backend-Lücken (F32)

| S   | Branch                     | Inhalt                                                                                                                                                                                    | Hängt ab von |
| --- | -------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------ |
| S5  | `feature/user-me-identity` | **Erledigt 2026-12-20 (#137).** `UserDto(Guid Id, string Name, bool IsAdmin)` für `GET`/`POST api/users/me`, `GET api/users/me` liefert für nicht Registrierte 403 `User.ActorNotRegistered` statt 404 `User.NotFound` (A18), Handler-Tests angepasst, `openapi.json` und Client neu erzeugt. Mit Admin abgestimmte Abweichungen: `Email` aus `UserDto` entfernt; Umdeutung 404 → 403 in S5 statt offen für S7; kein `ProducesResponseType` für Fehler (kommt mit S7); `docs/umgebung-einrichten.md` korrigiert. Ursprünglicher Zuschnitt: `UserDto` um `Id` und `IsAdmin` erweitern (`GET`/`POST api/users/me`), Handler-Tests anpassen, Client neu erzeugen | S3           |
| S6  | `feature/names-in-dtos`    | **Erledigt 2026-12-22 (#154).** `RatingDto` + `UserName`, `OwnerDto(UserId, Name)` statt `Guid`, `ParticipantDto` + `Name`. Eigene Lese-Abfragen `IGameDetailsQuery`/`ILanPartyDetailsQuery` mit `INNER JOIN users` (je eine SQL-Abfrage) ersetzen Repository und Mapper in `GetGame`/`GetLanParty`; R1 bleibt im Handler. Client neu erzeugt, im Frontend nur „besitze ich“ angepasst. Mit Admin abgestimmte Abweichungen: vorgezogen vor das MVP (F36, #153); Modi nach Name sortiert; Testnamen `…QueryFails…`/`…Empty…Id…`; eine Abfrage je Aufruf trotz kartesischer Explosion (kein `AsSplitQuery()`). Ursprünglicher Zuschnitt: `ParticipantDto` + `Name`, `RatingDto` + `UserName`, Besitzer als `OwnerDto(UserId, Name)` statt `Guid`. Abfragen per Join (A19), Tests, Client neu erzeugen | S3           |

### Block D – Durchstich

| S   | Branch                          | Inhalt                                                                                                                                                                                                                     | Hängt ab von  |
| --- | ------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------------- |
| S7  | `feature/app-shell-registration` | **Erledigt 2026-12-20 (#139).** Shell nach Zustand von `/me` (Laden, Kein Zugang, Namensdialog, Fehler mit „Erneut versuchen“), Navbar mit Katalog/Veranstaltungen (Platzhalter) und eigenem Namen, Namensdialog mit Signal Forms als nicht schließbares `NgbModal`, `ErrorService` + Toasts, `readProblem`. Mit Admin abgestimmte Abweichungen: Toast-Ersatztext „Unerwarteter Fehler. Bitte versuch es später noch einmal.“; Registrierung mit 5xx/Netzwerkfehler → Toast, Dialog bleibt offen; bei `unregistered` nur Marke in der Navbar, Inhalt leer; Startseite ohne Theme-Vorschau; Backend-Text (`detail`) unübersetzt am Feld, sonst „Dieser Name geht nicht.“; Initial-Budget-Warnung in `angular.json` auf 700 kB angehoben (Bundle 614 kB, gzip ~121 kB). Ursprünglicher Zuschnitt: App-Shell (Navigation: Katalog, Veranstaltungen), `core/current-user` mit `/me`, Namensdialog beim ersten Login (F4, A18, max. 30 Zeichen nach A9), zentrale Fehleranzeige (A22) | S3, S4, S5    |
| S8  | `feature/game-catalog-view`     | **Erledigt 2026-12-20 (#141).** Katalog als Tabelle (Name + Badge „besitze ich“, Sterne-Schnitt mit einer Nachkommastelle bzw. „–“, Anzahl Bewertungen, Besitzer, Modi), nach Name sortiert, `table-responsive`. `core/live/LiveService`: eine SignalR-Verbindung pro Sitzung, startet bei `ready`, Reconnect und erster Start mit `LiveRetryPolicy` (0/2/10/30 s, danach 30 s, gibt nie auf), Neustart nach `onclose`, Fehler nur in der Konsole. `CatalogStore` lädt bei `CatalogChanged` und nach Reconnect still neu. Mit Admin abgestimmte Abweichungen: `CatalogStore` pro Seite (`autoProvided: false` + `providers`) statt Singleton; ältere Antworten werden verworfen; Retry-Policy nimmt `Pick<RetryContext, 'previousRetryCount'>`; Testhilfe `core/live/fake-live.service.ts`; Spaltenüberschriften selbst gewählt. Ursprünglicher Zuschnitt: Spielekatalog-Liste (Name, Sterne-Schnitt, Besitzer-Anzahl), `core/live` mit SignalR-Verbindung und Reconnect (F27), `CatalogChanged` → Katalog lädt neu. Prüfung von Hand mit zwei Browsern | S7            |

### Block E – Spiele

| S   | Branch                         | Inhalt                                                                                                                                       | Hängt ab von |
| --- | ------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------ | ------------ |
| S9  | `feature/game-details-view`    | **Erledigt 2026-12-20 (#146), schlank.** Detailseite `katalog/:id` (Link aus dem Katalog): Modi mit Spieleranzahl (nach Name sortiert), Sterne-Schnitt, Anzahl Bewertungen, eigene Bewertung, Anzahl Besitzer und „besitze ich“ über die `Id` aus `/me`. `GameDetailsStore` lädt bei `CatalogChanged` für dieses Spiel und nach Reconnect still neu. 404 → „Spiel nicht gefunden“. Nach dem MVP (F36): Bewertungen und Besitzer mit Namen (nach S6). Mit Admin abgestimmte Abweichungen: jede 404 ergibt „nicht gefunden“ (Annahme 2 erweitert); Id aus `ActivatedRoute` statt Input-Binding; `catalog.spec.ts` braucht `provideRouter`; Testnamen nach dem Muster von `catalog.store.spec.ts`. Ursprünglicher Zuschnitt: Spieldetails: Modi mit Spieleranzahl, Bewertungen mit Namen, Besitzer mit Namen; `CatalogChanged` für dieses Spiel → neu laden | S8 (Namen: S6) |
| S10 | `feature/game-create-edit`     | **Erledigt 2026-12-20 (#148), schlank.** Knopf „Spiel anlegen“ im Katalog öffnet einen schließbaren Dialog (Name ≤ 100 Zeichen, Spieleranzahl ganzzahlig ≥ 1, startet mit 1; während des Sendens nicht schließbar); nach Erfolg Detailseite des neuen Spiels. Formular „Modus hinzufügen“ unter der Modus-Tabelle (Name ≤ 50 Zeichen), wird nach Erfolg geleert; Tabelle aktualisiert sich über `CatalogChanged`. Fachliche 400/409 am Feld, sonst Toast (A22); bei `ConcurrentlyModified` lädt die Detailseite selbst neu. Nach dem MVP (F36): Spiel umbenennen, Modus umbenennen, Spieleranzahl ändern. Mit Admin abgestimmte Abweichungen: `fieldErrorFor`/`FieldError` im Katalog-Store; `AddGameModeForm.fieldError` als `{ field, text }` und zusätzliche Methode `reset()`; `<ng-content />` in `GameDetailsView`; Dialog mit dem Injector der Katalogseite und `beforeDismiss`; Annahmen A-2 bis A-4 aus #148. Ursprünglicher Zuschnitt: Spiel anlegen, umbenennen, Modus hinzufügen/umbenennen, Spieleranzahl ändern. `Game.NameAlreadyTaken` am Feld, Sperrkonflikt nach A22 | S9           |
| S11 | `feature/game-rating-ownership` | Eigene Bewertung abgeben/ändern/entfernen, Besitz melden/zurückziehen (eigene Einträge über `Id` aus `/me`)                                 | S9           |
| S12 | `feature/game-admin-actions`   | Spiel löschen, Modus entfernen, nur für Admins sichtbar (A20), mit Bestätigung                                                             | S10          |

### Block F – Veranstaltungen

| S   | Branch                         | Inhalt                                                                                                                                                                                       | Hängt ab von |
| --- | ------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------------ |
| S13 | `feature/lanparty-list`        | **Erledigt 2026-12-20 (#152).** Seite „Veranstaltungen“ mit `LanPartiesStore` (Neuladen beim Öffnen, nach eigenen Aktionen und nach Reconnect, kein Live-Update), `LanPartyTable` (Name mit Link nur bei Teilnahme, Zeitraum, Status, „Beitreten“; beendet ausgegraut ohne „Beitreten“), `CreateLanPartyDialog` (Start/Ende leer, `EndBeforeStart` am Feld „Ende“); Route `veranstaltungen/:id` mit Platzhalter bis S14. Mit Admin abgestimmte Abweichungen: `formatDate` nach `core/dates/format-date.ts` (dazu `home.ts`/`home.spec.ts`); `readProblem` liest Text-Bodies als JSON (204-Endpunkte liefern Fehler als Text); Ausgrauen mit `text-body-secondary` statt `opacity`; Name > 100 Zeichen sperrt „Anlegen“, Hinweis bleibt, kein eigener Fehlertext; Ersatztext am Feld „Diese Eingabe geht nicht.“; Sperre gegen Doppelklick auf „Beitreten“ nach S20 verschoben. Ursprünglicher Zuschnitt: Liste der Veranstaltungen (Nicht-Teilnehmer sehen nur Namen, R1), anlegen, beitreten | S7           |
| S14 | `feature/lanparty-details`     | Details mit Teilnehmern (Namen, Moderatoren markiert), verlassen, Details ändern (Moderator); Hub-Gruppe beitreten/verlassen (A21), `LanPartyChanged` → neu laden                              | S6, S8, S13  |
| S15 | `feature/lanparty-moderation`  | Moderatoren ernennen/entlassen, Abstimmung öffnen/schließen, Veranstaltung beenden (A20); `LanParty.LastModerator` und andere fachliche Fehler verständlich anzeigen                           | S14          |

### Block G – Abstimmen

| S   | Branch                         | Inhalt                                                                                                                                                                                                     | Hängt ab von |
| --- | ------------------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------ |
| S16 | `feature/lanparty-proposals`   | Spielmodus vorschlagen (Auswahl aus dem Katalog: Spiel → Modus), Vorschlag entfernen                                                                                                                        | S9, S14      |
| S17 | `feature/ranking-view`         | Ranking-Ansicht nach F15: „Spielname (Modus)“, Score, Sterne-Schnitt, Anzahl Bewertungen, Veto ausgegraut, „nicht mehr vorhanden“ ohne Namen. Lädt bei `LanPartyChanged` und `CatalogChanged` neu (A7)          | S16          |
| S18 | `feature/ranking-votes-vetos`  | Aus dem Ranking: Stimme abgeben/umdrehen/entfernen (`MyVote`), Veto setzen/entfernen (`VetoedByMe`, ein Veto pro Gamer). Gesperrt, wenn die Abstimmung geschlossen oder die Veranstaltung beendet ist          | S17          |

### Block H – Abschluss

| S   | Branch                      | Inhalt                                                                                                                                                          | Hängt ab von |
| --- | --------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------ |
| S19 | `feature/e2e-voting-flow`   | Playwright: Party anlegen → beitreten (zweiter Test-Gamer) → vorschlagen → abstimmen → Ranking prüfen (A26)                                                     | S18          |
| S20 | `feature/frontend-polish`   | Durchgang über alle Screens: Lade-, Leer- und Fehlerzustände, Fokus- und Tastaturbedienung, Hover-Effekte, Handy-Kontrolle (F28), Abgleich mit `docs/design.md`; Knopf „Beitreten“ in der Veranstaltungsliste während des Aufrufs sperren (aus S13, #152) | S18          |
| S21 | `feature/home-changelog`    | **Erledigt 2026-12-20 (#151).** Startseite mit Badge „Early Access“ im Titel, Lead-Satz, Info-Kasten und Changelog „Neu im LanPlanner“ aus `features/home/changelog.ts` (`CHANGELOG`, `formatDate`), nach Merge-Datum gruppiert, neueste zuerst. Regel in `AGENTS.md` §7, Abschnitt „Changelog“ in der Issue-Vorlage, Prüfpunkt in `pr-reviewer`. Mit Admin abgestimmte Abweichungen: `formatDate` in `changelog.ts` statt eigener Datei; Badge `text-bg-warning`, Kasten `alert-info`; Lead-Satz bleibt; Info-Kasten mit `role="note"` statt `alert`; zusätzlicher Test `changelog_Dates_HaveIsoFormat`. Ursprünglicher Zuschnitt: Neu 2026-12-20 (#149), läuft im Tagesplan 4a vor S13. Startseite: Badge „Early Access“, Info-Kasten, Changelog „Neu im LanPlanner“ aus `features/home/changelog.ts`, nach Merge-Datum gruppiert, neueste zuerst. Ab S21 trägt jedes Paket mit sichtbarer Änderung seinen Eintrag ein (`AGENTS.md`, Issue-Vorlage, `pr-reviewer`) | S10          |

Parallel möglich: S2/S3 nach S1, S5/S6 nach S3, Block E und S13 nach dem Durchstich.

## 5. Abhaken gegen die Vorbereitung

- Angular-Grundlage (Skills, MCP, Regeldatei) → S1, S2
- Design-Skill, Vorbilder, Entwürfe, `docs/design.md` → S2, S4
- API-Client aus OpenAPI → S3 · Signals + Services → ab S7 · SignalR mit Neuladen → S8, S14, S17
- Namensdialog (F4, A9) → S7 · eingeschränkte Ansicht (R1) → S13
- Reihenfolge Katalog → Spiel bearbeiten/Bewertungen → Veranstaltungen → Vorschläge/Stimmen/Vetos → Ranking → Blöcke E–G
- Feinschliff (Zustände, 409, Tastatur) → in jeder Karte, Durchgang in S20
- Schutzplanken (ESLint, Prettier, Review-Agent) → S1, S2, S3
- Neu gegenüber der Vorbereitung: Backend-Lücken bei Namen und `/me` (S5, S6), Schema-Check in der CI
