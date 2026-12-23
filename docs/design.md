# Design

Stand: 2026-12-22 · Gilt für alle Seiten und Komponenten im Frontend · Entstanden in S4 (#169)

## Grundidee

Dunkel und ruhig, mit Anleihen bei Spielkonsolen: Punktraster im Hintergrund, Pixelschrift in Überschriften, abgeschrägte Knöpfe. LanPlanner besteht vor allem aus Tabellen. Deshalb fallen nur Überschriften und Aktionen auf, die Daten bleiben schlicht.

## Wo steht was?

| Datei | Inhalt |
| --- | --- |
| `frontend/LanPlanner/src/styles/_variables.scss` | Alle Werte: Farben, Schriften, Größen, Rundungen |
| `frontend/LanPlanner/src/styles/_theme.scss` | Die wenigen Regeln, für die Bootstrap keine Variable hat |
| `frontend/LanPlanner/src/styles.scss` | Bindet beides in der richtigen Reihenfolge ein |

Bootstrap berechnet aus unseren Werten sein ganzes Aussehen. Seine eigenen Variablen gelten nur, wenn sie noch keinen Wert haben. Unsere Werte stehen deshalb **vor** Bootstrap, die Sonderregeln **danach**.

**Beispiel: Akzentfarbe ändern.** In `_variables.scss` `$primary` sowie `$link-color-dark` und `$link-hover-color-dark` (hellere Töne davon) anpassen. Mehr ist nicht nötig. Danach den Kontrast prüfen.

## Farben

| Farbe | Wert | Bedeutung | Klasse |
| --- | --- | --- | --- |
| Lila | `#c98bff` | Aktion, aktiver Menüpunkt, Rolle „Moderator“ | `primary` |
| Helles Lila | `#d9afff` | Links im Text | – |
| Grün | `#6fdca8` | dafür, trifft auf dich zu („besitze ich“, „du“) | `success` |
| Rot | `#ff7d9c` | dagegen, entfernen, verlassen, Fehler | `danger` |
| Gelb | `#ffcb6b` | Veto, Sterne, Early Access | `warning` |
| Blau | `#82cfff` | Hinweis | `info` |
| Grau | `#9c9ca8` | Nebensache, beendet, gedämpfter Text | `secondary` |

| Fläche | Wert | Einsatz |
| --- | --- | --- |
| Hintergrund | `#121214` | Seite, Dialoge, Eingabefelder |
| Fläche | `#1c1c20` | Navigation, Tabellen |
| Helle Fläche | `#29292f` | Knöpfe zweiter Ordnung, Punktraster |
| Rahmen | `#3a3a43` | Linien und Rahmen |
| Text | `#e4e6ec` | Text und Überschriften |

Regeln:

- Keine festen Farbwerte in Komponenten. Immer Bootstrap-Klassen oder `var(--bs-…)`.
- Grün, Rot und Gelb nur mit ihrer Bedeutung, nie als Schmuck.
- Farbe ist nie das einzige Zeichen. Es steht immer Text oder ein Symbol dabei.
- Schrift auf farbigen Flächen ist dunkel.
- Text erreicht mindestens 4,5:1 Kontrast (WCAG AA). Gesperrte Knöpfe sind ausgenommen.

## Schriften

- **Jersey 15:** Überschriften, Dialogtitel und Logo. Es gibt nur einen Schnitt (400), nie fett setzen.
- **Instrument Sans:** alles andere. 400 für Text, 600 für Knöpfe und Badges, 700 für Tabellenköpfe.

Beide kommen als npm-Paket (`@fontsource/…`) und liegen auf unserem Server. Keine Schriften oder Styles von fremden Servern.

## Formen

- **Eckig und abgeschrägt:** was man anklickt, also Knöpfe und der aktive Menüpunkt.
- **Rund:** was Inhalt trägt, also Tabellen, Dialoge, Felder, Hinweise und Badges.

Die Abschrägung schneidet alles außerhalb ab. Knöpfe haben deshalb keinen Rahmen und keinen Schatten, und der Fokusrahmen liegt innen. Neue abgeschrägte Elemente verwenden das Mixin `cut-corners`, das bringt den Fokusrahmen mit.

## Abstände

Es gelten die Stufen von Bootstrap (`1` = 0,25 rem, `2` = 0,5 rem, `3` = 1 rem, `4` = 1,5 rem, `5` = 3 rem). Keine eigenen Pixelwerte in Komponenten.

| Einsatz | Klasse |
| --- | --- |
| Seitenrand oben und unten | `py-4` am `main` |
| Unter der Kopfzeile einer Seite oder eines Abschnitts | `mb-3` |
| Zwischen Abschnitten | `mb-4` oder `mt-4` |
| Zwischen Text und Badge | `ms-2` |
| Zwischen Elementen in einer Zeile | `gap-2` |
| Ladeanzeige | `py-5` |

Unter Tabellen setzt das Theme den Abstand selbst.

## Bausteine

| Baustein | Klassen |
| --- | --- |
| Wichtigste Aktion einer Ansicht | `btn btn-primary`, höchstens eine pro Abschnitt |
| Weitere Aktion | `btn btn-outline-primary` |
| Umbenennen, Spieleranzahl ändern, Veranstaltung bearbeiten | `btn btn-sm btn-outline-primary`, öffnet einen Dialog mit den aktuellen Werten |
| Hinweis „Zwischenzeitlich geändert“ im Dialog | `alert alert-info` über den Feldern, in einem Container mit `role="status"` |
| Entfernen, verlassen | `btn btn-outline-danger` |
| Veranstaltung beenden, Moderator entlassen | `btn btn-sm btn-outline-danger` |
| Moderator ernennen | `btn btn-sm btn-outline-primary` |
| Grund, warum ein Knopf gesperrt ist | sichtbarer Text mit `form-text` beim Knopf, verbunden über `aria-describedby` |
| Bestätigen im Dialog, wenn etwas endet oder verloren geht | `btn btn-danger` |
| Eigene Bewertung entfernen | `btn btn-outline-secondary`, weil sie sich jederzeit neu abgeben lässt |
| Besitz melden | `btn btn-outline-primary` |
| Besitz zurückziehen | `btn btn-outline-secondary`, weil er sich jederzeit neu melden lässt |
| Veto setzen und entfernen | `btn btn-outline-warning` |
| Stimme dafür / dagegen | `btn-outline-success` / `btn-outline-danger`, eigene Stimme gefüllt (`btn-success` / `btn-danger`) |
| Abbrechen, erneut versuchen | `btn btn-outline-light` |
| Aktion in einer Tabellenzeile | zusätzlich `btn-sm` |
| Tabelle | `table align-middle` in einem `div` mit `table-responsive` |
| Tabelle als Karten | nur das Ranking, unter 992 px: jede Zeile wird per CSS zur Karte, die Beschriftung kommt aus `data-label`, die Knöpfe stehen in voller Breite. Das HTML bleibt eine Tabelle mit ausdrücklichen Rollen (`role="row"` usw.) |
| Kopfzeile mit Knopf | `d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3` |
| Sterneverteilung | `app-star-distribution`: fünf Säulen in `bg-warning`, Anzahl über jeder Säule, Höhe = Anteil an allen Bewertungen |
| Status oder Rolle | `badge text-bg-…` |

## Zustände

| Zustand | Darstellung |
| --- | --- |
| Laden | `spinner-border` in der Mitte, dazu „Lädt …“ für Screenreader |
| Leer | Ein kurzer Satz, z. B. „Noch keine Vorschläge.“ |
| Fehler beim Laden | `alert alert-danger` mit „Erneut versuchen“ |
| Fehler bei einer Aktion | Toast unten rechts, bei Eingaben direkt am Feld |
| Gesperrt | `disabled`, der Knopf wird blasser |
| Ausgegraut (Veto, beendet) | `text-body-secondary` |
| Fokus per Tastatur | Rahmen im Knopf, sonst Schein in Lila |
| Fokus nach einer Aktion | bleibt am Knopf oder an seinem Nachfolger, sonst an der Überschrift des Abschnitts: `appKeepFocus` am Abschnitt, `data-focus-key` am Knopf, `data-focus-fallback` an der Überschrift |

## Vorbilder

- [Tadeas Jalovec](https://www.awwwards.com/inspiration/work-gallery-with-pixel-laptop-mockups-tadeas-jalovec): Pixelschrift
- [Studio Macaco](https://www.awwwards.com/sites/studio-macaco): technische, kantige Formen
- [North](https://www.awwwards.com/sites/north-2): ruhige dunkle Fläche mit einer Akzentfarbe
- [Peaches](https://www.awwwards.com/sites/peaches): fast schwarzer Grund, klar abgesetzte Navigation
