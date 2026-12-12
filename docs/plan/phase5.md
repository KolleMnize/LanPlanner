# LanPlanner – Phase 5: Umsetzungsplan

Stand: 2026-11-11 · Basis: `main` nach Merge #53 (`feature/delete-game`) · Änderung 2026-12-05: A8 und S25 auf Migration-Bundle umgestellt, Deployment lokal erfolgreich getestet · Änderung 2026-12-05 (2): S1 umgesetzt, A1/F3 an die Umsetzung angepasst (ErrorOr im Repository), S2 neu zugeschnitten · Änderung 2026-12-06: Compose ohne Homelab (lokal `compose.override.yaml`, Server `compose.homelab.yaml`) · Änderung 2026-12-09: S7 umgesetzt (#78), A5/A13 angepasst

## 1. Entscheidungen (bestätigt)

| Nr. | Thema | Entscheidung |
|---|---|---|
| F1 | Speichern | Unit of Work: Repositories merken nur vor (`Create`, später `Remove`) und lesen (`Get…`), gespeichert wird einmal pro Command über `IUnitOfWork` (liegt in `Domain/SharedKernel`) |
| F3 | Nicht gefunden | **Geändert 2026-12-05 (aus S1 übernommen):** Lesende Repository-Methoden liefern `ErrorOr<T>`, „nicht gefunden" ist ein `NotFound`-Fehler (z. B. `UserErrors.NotFound`). Der Handler reicht ihn durch oder deutet ihn um (z. B. Registrierung: NotFound = E-Mail frei) |
| F4 | Registrierung | Bleibt explizit: Frontend fragt beim ersten Login den Namen ab, E-Mail kommt aus dem Cloudflare-Token. #1 bleibt ein eigener Handler |
| F5 | Nutzername | Eindeutig (Unique-Index bleibt) |
| F8 | Fehler im Event-Handler | Loggen, restliche Handler laufen weiter, Command meldet Erfolg |
| F9 | Spielmodus fehlt | `GameErrors.GameModeNotFound` wiederverwenden; in Abfragen heißt es „nicht mehr vorhanden" |
| F10 | Gleichzeitige Änderung | Optimistische Sperre, Verlierer bekommt 409 |
| F11 | Normalisierter Spielname | Eigene Spalte `NameNormalized`, aus `GameName.Normalized` befüllt, Unique-Index darauf |
| F12 | Owners | Eigene Tabelle `GameOwners` |
| F13 | LanParty-Persistenz | Relational (Participants, Proposals, Votes, Vetos) |
| F16 | Gelöschte Spiele in alten Partys | „nicht mehr vorhanden" ohne Namen ist akzeptiert |
| F17 | Abfragen | Katalog, Spieldetails, LanParty-Liste/-Details gehören zu Phase 5 (nur Backend) |
| F18 | Endpunkte | Dünne Controller für alle Commands, Teil von Phase 5 |
| F20 | Frontend | Nicht in Phase 5 |
| F21 | Vorgehen | Durchstich zuerst, dann Feature für Feature komplett durch alle Schichten |
| R1 | Sicht für Nicht-Teilnehmer | Sehen von einer Veranstaltung nur den Namen und können beitreten. Details, Vorschläge, Stimmen, Vetos, Ranking und die SignalR-Gruppe sind Teilnehmern vorbehalten |
| R2 | Code in den Karten | Signaturen und Testnamen, Code-Ausschnitte nur bei neuer API oder neuem Konzept |

### Ranking (F15)

- Zeigt alle vorgeschlagenen Spielmodi einer Veranstaltung als „Spielname (Modus)".
- Sortierung: Score (Up = +1, Down = −1) → Sterne-Schnitt des Spiels → Spielname → Modusname.
- Veto: Eintrag bleibt an seiner Position und wird ausgegraut.
- Zusatzinfo: Sterne-Schnitt und Anzahl Bewertungen.
- Nicht mehr vorhanden: bleibt an der Score-Position, ohne Name/Sterne/Modus. Bei Gleichstand hinter vorhandenen Einträgen, untereinander nach ID.
- Ein Veto auf einem nicht mehr vorhandenen Eintrag bleibt sichtbar, damit man es entfernen kann.

## 2. Annahmen (bestätigt am 2026-11-11)

| Nr. | Annahme | Blockiert |
|---|---|---|
| A1 | **Geändert 2026-12-05 (aus S1 übernommen):** Alle Repository-Methoden und `IUnitOfWork.SaveChanges` liefern `ErrorOr`. Technische Fehler fängt die Infrastruktur und gibt `Error.Unexpected` zurück (→ 500). Folge für jede Handler-Karte: Fakes bekommen pro Methode einen steuerbaren Fehler (`…Error`), und je Repository-Aufruf gibt es einen Durchreich-Test. Ein globaler Exception-Handler fängt nur noch, was trotzdem durchrutscht (Programmierfehler) | – |
| A2 | Der Dispatch sitzt in der EF-Implementierung der Unit of Work: speichern → Events der geänderten Aggregates einsammeln → dispatchen → leeren. Kein Outbox-Muster. Wird in S4 am Code gemeinsam durchgegangen | S4 |
| A3 | Akteur: Handler bekommen `IActorProvider` injiziert, der aus der Token-E-Mail den User lädt und `Actor(UserId, IsAdmin)` liefert. Ohne E-Mail: `User.ActorNotAuthenticated` (401). Nicht registriert: `User.ActorNotRegistered` (403) | S3 |
| A4 | Neue Fehler: `User.NameAlreadyTaken` (409, erledigt in S1), `Game.NotFound` (404), `LanParty.NotFound` (404), `Game.ConcurrentlyModified` und `LanParty.ConcurrentlyModified` (409) | S5, S7, S14 |
| A5 | Optimistische Sperre (`xmin`) auf `Game` und `LanParty` | S7, S14 |
| A6 | Ranking: höherer Sterne-Schnitt gewinnt, unbewertete Spiele stehen bei Gleichstand hinter bewerteten. Zeile enthält zusätzlich `VetoCount`, `VetoedByMe`, `MyVote`. Das Ranking sehen nur Teilnehmer der Veranstaltung (sonst `LanParty.NotAParticipant`), die Sterne am Spiel sieht jeder registrierte Nutzer | S21 |
| A7 | SignalR schickt nur Signale, der Client lädt neu: `LanPartyChanged(lanPartyId)` an die Gruppe der Party, `CatalogChanged(gameId)` an alle. Ranking-Ansichten laden bei beiden neu | S23 |
| A8 | Persistenz wird per Checkliste von Hand geprüft. Migrationen (geändert 2026-12-05): **EF-Migration-Bundle** als Stufe `migrator` im selben Dockerfile (self-contained, `runtime-deps`-Image, Scheinwerte per `ENV` für Connection String und `AccessJwt`, damit die API beim Bauen startet; keine Design-Time-Factory). Läuft in Compose als einmaliger Dienst `migrate` vor der API (`service_completed_successfully`). Die API migriert nicht selbst. Entwicklerwerte in `appsettings.Development.json` im Repo statt User Secrets | S25 |
| A9 | Abgelehnt: Die Domäne prüft keine Maximallänge für den Nutzernamen, die 30 Zeichen gelten nur im Frontend | – |
| A10 | #12 ist `RemoveMode`, #13 ist `Delete` | S10 |
| A12 | **Aus S4 übernommen:** `IDomainEventHandler<T>` und `IDomainEventDispatcher` liegen in `Domain/SharedKernel` (wie `IUnitOfWork`), die Implementierung `DomainEventDispatcher` in der Anwendungsschicht. Infrastructure braucht dadurch keine Referenz auf Application. Dispatch läuft sequenziell, alle Handler pro Event (`GetServices`) | S4, S23 |
| A11 | Index-Namen in Postgres sind pro Schema eindeutig. Neue Indizes heißen `IX_<tabelle>_<spalte>` (z. B. `IX_games_NameNormalized`), damit sie nicht mit `users.NameIndex` kollidieren. Die Übersetzung Index → fachlicher Fehler steht zentral in `UniqueConstraintErrors` (Infrastruktur) | S2, S7 |
| A13 | **Aus S7 übernommen:** Sperrkonflikte (`DbUpdateConcurrencyException`) werden zentral in `ConcurrencyErrors` (Infrastruktur) in den fachlichen Fehler des Aggregates übersetzt, unbekannter Typ → `Unexpected`. Kind-Entities zählen zum Aggregate: Ändert sich eine Kind-Zeile (`Added`, `Modified`, `Deleted`), wird das Aggregate auf `Modified` gesetzt, damit sich `xmin` ändert. Zuordnung über den Fremdschlüssel | S7, S14 |

## 3. Zielbild

```text
Controller ──► Handler ──► IActorProvider        (wer ruft?)
                  │──────► I…Repository           (laden / Create / Remove)
                  │──────► Aggregate-Methode      (fachliche Regeln, Raise)
                  └──────► IUnitOfWork.SaveChanges
                                 │  1. speichern (Unique-/Sperrkonflikt → fachlicher Fehler)
                                 │  2. Events einsammeln
                                 └► IDomainEventDispatcher ──► IDomainEventHandler<T> ──► ILiveNotifier ──► SignalR
```

Ablauf im Handler, immer gleich: Akteur holen → Aggregate laden → übergreifende Prüfungen (Name frei? Modus vorhanden? Admin?) → Aggregate-Methode → speichern.

Betrieb (Stand 2026-12-06). Server-Start: `podman compose -f compose.yaml -f compose.homelab.yaml up -d --build`. Lokal: `podman compose up -d --build`, Browser auf `localhost:8080` direkt ins Frontend, ohne Caddy und ohne Token (Arbeiten mit Anmeldung: API per `dotnet run`, Frontend per `yarn start` mit Proxy und Test-Token).

```text
Cloudflare Tunnel → homelab-caddy → (Netz homelab-proxy) → lanplanner-web (nginx, /api → api:8080) → api → db
                                                                                     migrate läuft vorher einmal
```

## 4. Reihenfolge

Jede Zeile ist eine Session (1–2 h), endet mit grünen Tests und Commit. Ab Block B enthält jede Handler-Session auch die zugehörigen Endpunkte.

### Block A – Fundament

| S | Branch | Inhalt | Hängt ab von |
|---|---|---|---|
| S1 | `refactor/application-foundation` | **Erledigt 2026-12-05.** `LanPlanner.Application.Tests`, `IUnitOfWork` + `EfUnitOfWork`, neuer Repository-Vertrag, In-Memory-Fakes, User-Handler auf Fehlerkonvention inkl. `EmailAlreadyRegistered` / `NameAlreadyTaken`, `UserId.New()`, Migration `IsAdmin`. Auf demselben Branch zusätzlich: Migration-Bundle, Compose, Test-Token-Skript, `docs/umgebung-einrichten.md` | – |
| S2 | `feature/persistence-error-handling` | **Erledigt 2026-12-06 (#58).** Index-Verletzung (E-Mail, Name) beim Speichern in fachlichen Fehler übersetzen (`LanPlanner.Infrastructure.Tests`), toten Code in `BaseRepository` entfernen, globaler Exception-Handler, leeres `LanPlanner.Api.Tests` entfernen | S1 |
| S3 | `feature/actor-provider` | **Erledigt 2026-12-06 (#60).** `ICurrentUser` in die Anwendungsschicht, `Actor`, `IActorProvider` mit Tests. User-Handler lesen die E-Mail selbst über `ICurrentUser` statt aus dem Command; `User.Unauthorized` wird `User.ActorNotAuthenticated` | S1 |
| S4 | `feature/domain-event-dispatcher` | **Erledigt 2026-12-06 (#62).** `IDomainEventHandler<T>`, Dispatcher, Dispatch nach dem Speichern, Tests (Reihenfolge, fehlerhafter Handler, Events geleert) | S2 |

### Block B – Durchstich „Spiel anlegen"

| S | Branch | Inhalt | Hängt ab von |
|---|---|---|---|
| S5 | `feature/create-game-handler` | **Erledigt 2026-12-06 (#64).** `IGameRepository` + Fake, `CreateGameHandler` (#2) mit Namensprüfung | S3 |
| S6 | `feature/game-persistence` | **Erledigt 2026-12-08 (#75).** EF-Mapping Game: Converter, `NameNormalized` (Shadow Property, befüllt in `SaveChangesAsync`), Modi als Owned Collection (`game_modes`, Kaskade), `GameRepository` + DI, Modell-Tests, Migration. **Ratings und Owners vorerst `Ignore`, Mapping kommt in S11** | S4, S5 |
| S7 | `feature/game-unique-name` | **Erledigt 2026-12-09 (#78).** Unique-Index `IX_games_NameNormalized` → `Game.NameAlreadyTaken`, `xmin` als Concurrency Token auf `Game`, `ApplyGameChanges` setzt `Game` auf `Modified`, wenn ein `GameMode` `Added`, `Modified` oder `Deleted` ist (Zuordnung über FK `GameId`), `ConcurrencyErrors` (`Game`, `GameMode` → `Game.ConcurrentlyModified`), `IsNameTaken` über `NameNormalized`. Ursprünglicher Zuschnitt: Unique-Index Spielname + Eintrag in `UniqueConstraintErrors`, optimistische Sperre (`xmin`) inkl. Version des ganzen Aggregates bei Änderungen an Kind-Tabellen, Sperrkonflikt → 409 | S6 |
| S8 | `feature/games-api-create` | **Erledigt 2026-12-09 (#80).** `GamesController`: POST anlegen, GET Details. Handler registrieren, Durchstich per Swagger prüfen (Roundtrip inkl. Modi). `GetById` mit Value-Converter beim ersten Einsatz prüfen; `BaseRepository.GetById` liefert `Repository.NotFound` → in `Game.NotFound` übersetzen. **Offen aus S7:** `IsNameTaken` gegen echte DB prüfen. Übersetzung über `virtual BaseRepository.GetById` + Override im `GameRepository`. Mit Admin abgestimmte Abweichung: `GameDto(Id, Name, GameModes, Ratings, Owners)` statt `GameDto(Id, Name, Modes)`, dazu `RatingDto(UserId, Stars)`; `Ratings` und `Owners` sind bis S11 leer, weil EF sie noch ignoriert | S7 |

### Block C – Game in die Breite

| S | Branch | Inhalt | Hängt ab von |
|---|---|---|---|
| S9 | `feature/game-rename-and-modes` | `Game.Rename(GameName)`, `AddMode` liefert `ErrorOr<GameModeId>`. `IsNameTaken(name, excludeGameId, ct)` nimmt das eigene Spiel aus (#3), `CreateGame` übergibt `null`. Handler `RenameGame`, `AddGameMode`, `RenameGameMode`, `ChangeGameModeMaxPlayers`; Endpunkte `PUT api/games/{id}/name`, `POST api/games/{id}/modes` (201, `Location` auf `GET api/games/{id}`), `PUT …/modes/{gameModeId}/name`, `PUT …/modes/{gameModeId}/max-players`. `ErrorOrExtensions.ToNoContent`, `ToProblemDetails` → `ToOk`. Mit Admin abgestimmte Abweichungen: Request-Bodies `{ gameModeName, maxPlayers }` und `{ newGameModeName }` statt `{ name }`; `RenameGameMode` und `ChangeGameModeMaxPlayers` prüfen Eingaben vor `GetById`. **Offen aus S7:** `IsNameTaken` (mit und ohne Ausnahme) gegen echte DB per Infrastruktur-Test absichern. Ursprünglicher Zuschnitt: `Rename` (#3, eigenes Spiel ausnehmen), `AddMode`, `RenameMode`, `ChangeMaxPlayers` | S8 |
| S10 | `feature/game-admin-commands` | `RemoveMode`, `Delete` (#12, #13) mit Admin-Prüfung und Löschablauf | S9 |
| S11 | `feature/game-ratings-ownership` | EF-Mapping `Ratings` (`game_ratings`) und `Owners` (`GameOwners`, Mapping-Frage klären: `List<UserId>` lässt sich nicht direkt als eigene Tabelle abbilden), `Rate`, `ChangeRating`, `RemoveRating`, `ReportOwnership`, `WithdrawOwnership`. `GameDto.Ratings`/`Owners` und `RatingDto` gibt es seit S8, ab hier gefüllt | S8 |
| S12 | `feature/game-catalog-query` | Abfrage Spielekatalog (Liste mit Sterne-Schnitt, Besitzer-Anzahl) | S11 |

### Block D – LanParty

| S | Branch | Inhalt | Hängt ab von |
|---|---|---|---|
| S13 | `feature/create-lanparty-handler` | `ILanPartyRepository` + Fake, `Create`, `ChangeDetails` | S3 |
| S14 | `feature/lanparty-persistence` | EF-Mapping Participants + Proposals/Votes/Vetos, `xmin`, Migration (evtl. zwei Sessions) | S13, S4 |
| S15 | `feature/lanparty-api-basics` | `LanPartiesController`: anlegen, ändern, Liste, Details | S14 |
| S16 | `feature/lanparty-participants` | `Join`, `Leave`, `AppointModerator`, `DismissModerator` | S15 |
| S17 | `feature/lanparty-voting-lifecycle` | `OpenVoting`, `CloseVoting`, `EndParty` | S15 |
| S18 | `feature/lanparty-proposals` | `Propose` (Modus vorhanden?), `RemoveProposal` (ohne Prüfung, mit Test) | S17, S6 |
| S19 | `feature/lanparty-votes` | `CastVote`, `ChangeVote` (mit Prüfung), `RemoveVote` (ohne) | S18 |
| S20 | `feature/lanparty-vetos` | `CastVeto` (mit Prüfung), `RemoveVeto` (ohne) | S18 |

### Block E – Ranking

| S | Branch | Inhalt | Hängt ab von |
|---|---|---|---|
| S21 | `feature/ranking-read-model` | Sortierregeln als reine Logik mit Tests (Score, Sterne, Namen, nicht mehr vorhanden) | S20 |
| S22 | `feature/ranking-query` | Daten per EF-Abfrage, Endpunkt `GET …/ranking` | S21 |

### Block F – Live-Updates

| S | Branch | Inhalt | Hängt ab von |
|---|---|---|---|
| S23 | `feature/live-notifications` | `ILiveNotifier`, Event-Handler für Game- und LanParty-Events, Tests mit Fake-Notifier | S4, S20 |
| S24 | `feature/signalr-hub` | Hub, Gruppen pro LanParty, SignalR-Implementierung von `ILiveNotifier`, Prüfung von Hand | S23 |

### Block G – Abschluss

| S | Branch | Inhalt | Hängt ab von |
|---|---|---|---|
| S25 | `feature/migration-bundle` | **Lokal erledigt 2026-12-05 (auf dem S1-Branch):** Tool-Manifest `dotnet-ef`, Docker-Stufe `migrator` (Bundle), `compose.yaml` im LanPlanner-Repo (db, migrate, api, frontend; Frontend im Netz `homelab-proxy` als `lanplanner-web`), nginx leitet `/api` an die API, Caddy schickt alles an `lanplanner-web`. **Offen:** Deploy auf dem Server mit `podman compose -f compose.yaml -f compose.homelab.yaml up -d --build` (lokalen Caddy-Block in HomeLabInfrastructure entfernen, `.env` mit Cloudflare-Werten), Backup vor Deploy, Durchlauf mit Daten aus dem Betrieb | S24 |
| optional | `feature/persistence-integration-tests` | Testcontainers: Roundtrip Game/LanParty, Unique-Index, Kaskade | S14 |

## 5. Abhaken gegen die Startliste

- Handler pro Command → S1, S5, S9–S11, S13, S16–S20
- „Spielmodus ist vorhanden" inkl. Negativtests → S18–S20
- User beim ersten Login → S1 (Registrierung), S3 (Akteur)
- Read Model Ranking → S21, S22
- Dispatcher → S4
- In-Memory-Repositories → S1, S5, S13
- #1 E-Mail bekannt → S1 · #2 Name vergeben → S5, S7 · #3 eigenes Spiel ausnehmen → S9 · #12/#13 Admin → S10
- Ablauf Löschen → S10
- Migration `IsAdmin` → S1 · Converter, `NameNormalized`, Ratings, `GameOwners`, Kaskaden → S6 · Unique-Index + Übersetzung → S2 (User), S7 (Game)
- Events nach dem Speichern → S4 · SignalR → S23, S24
- Neu gegenüber der Startliste: LanParty-Persistenz (S14), Sperrkonflikte (S7, S14), Abfragen (S8, S12, S15), Endpunkte, Migrationen im Betrieb (S25)
