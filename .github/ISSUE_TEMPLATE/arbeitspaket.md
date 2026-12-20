---
name: Arbeitspaket
about: Ein Paket aus dem aktuellen Plan (siehe docs/plan/README.md), für einen Admin (selbst), einen Agenten oder einen Contributor
title: "P5-S<nr>: <Titel>"
labels: []
---

**Branch:** `feature/…` · **Modus:** Selbst / Agent / Contributor
**Voraussetzung:** <Pakete, die gemergt sein müssen>

## Ziel
<Was nach dem Paket funktioniert, in zwei, drei Sätzen.>

## Hintergrund
<Warum das Paket nötig ist. Verweise auf Entscheidungen (F…) und Annahmen (A…) im aktuellen Plan oder in `docs/plan/phase5.md`. Vorlage im Repo, z. B. „wie `CreateGameHandler`".>

## Umfang

**Dazu:**
- …

**Nicht dazu:**
- …

## Dateien (erlaubt)
Nur diese Dateien anlegen oder ändern. Braucht es mehr, im PR begründen.
- `…`

**Nicht anfassen:** `backend/src/LanPlanner.Domain/**`, Migrationen (außer ausdrücklich erlaubt)

## Schritte
1. …

## Signaturen
```csharp
// …
```

## Changelog
<Stichpunkte für die Startseite (`features/home/changelog.ts`), aus Sicht der Gamer. „–“, wenn ein Gamer in der Oberfläche nichts bemerkt.>
- …

## Testfälle
- `Method_Situation_Result`
- Pro Repository-Aufruf ein Durchreich-Test
- Jeder Fehlerfall prüft zusätzlich: nichts gespeichert, `SaveChangesCalls == 0`

## Prüfung von Hand
- [ ] …

## Fertig, wenn
- [ ] Alle Testfälle vorhanden und grün, CI grün
- [ ] Prüfung von Hand durchlaufen
- [ ] PR mit `Closes #<nr>` gemergt

## Annahmen
1. …

## Verständnis-Check
<Nur bei Modus „Selbst": Fragen, die der Admin nach dem Paket beantworten kann.>
- …
