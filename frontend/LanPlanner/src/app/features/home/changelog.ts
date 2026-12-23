/** Ein Stand im Changelog. `date` im Format `yyyy-MM-dd`, Datum des Merges. */
export interface ChangelogEntry {
  date: string;
  items: readonly string[];
}

/**
 * Neueste Einträge zuerst. Jedes Paket mit sichtbarer Änderung fügt hier seinen Eintrag ein
 * (Text aus dem Abschnitt „Changelog“ im Issue). Gleicher Tag: Stichpunkte unten anhängen.
 */
export const CHANGELOG: readonly ChangelogEntry[] = [
  {
    date: '2026-12-23',
    items: [
      'Spieldetails: Du kannst Spiele und Spielmodi umbenennen und die Spieleranzahl eines Modus ändern.',
      'Spieldetails: Admins können Spiele löschen und Spielmodi entfernen.',
      'Veranstaltungen: Moderatoren können Name und Zeitraum einer Veranstaltung ändern.',
      'Veranstaltungen: Moderatoren können andere Teilnehmer zu Moderatoren ernennen, Moderatoren entlassen und die Veranstaltung beenden.',
      'Veranstaltungen: Das Ranking zeigt, wie viele Teilnehmer ein Spiel besitzen.',
      'Veranstaltungen: Auf dem Handy zeigt das Ranking jeden Vorschlag als Karte. Du kannst abstimmen und ein Veto setzen, ohne seitlich zu scrollen.',
    ],
  },
  {
    date: '2026-12-22',
    items: [
      'Veranstaltungen: Auf der Detailseite siehst du, wer teilnimmt und wer Moderator ist. Du kannst die Veranstaltung verlassen. Änderungen anderer erscheinen ohne Neuladen.',
      'Veranstaltungen: Moderatoren können die Abstimmung öffnen und schließen.',
      'Veranstaltungen: Teilnehmer können bei offener Abstimmung Spielmodi vorschlagen, Moderatoren können Vorschläge entfernen.',
      'Veranstaltungen: Die Vorschläge zeigen jetzt das Ranking mit Score, Stimmen, Vetos, Sternen und Bewertungen. Vorschläge mit Veto sind ausgegraut.',
      'Veranstaltungen: Du kannst im Ranking für Vorschläge stimmen (👍/👎), deine Stimme umdrehen oder zurücknehmen und ein Veto setzen oder entfernen.',
      'Spieldetails: Du kannst Spiele mit 1 bis 5 Sternen bewerten, deine Bewertung ändern und wieder entfernen.',
      'LanPlanner hat ein neues Aussehen.',
      'Spieldetails: Du kannst angeben, dass du ein Spiel besitzt, und das wieder zurücknehmen.',
      'Spieldetails: Ein Diagramm zeigt, wie sich die Bewertungen auf 1 bis 5 Sterne verteilen.',
    ],
  },
  {
    date: '2026-12-20',
    items: [
      'Beim ersten Besuch wählst du deinen Namen.',
      'Katalog: alle Spiele mit Bewertungsschnitt, Anzahl der Bewertungen, Besitzern und Spielmodi. Änderungen von anderen erscheinen sofort.',
      'Spieldetails: Spielmodi mit Spieleranzahl, Bewertungsschnitt und ob du das Spiel besitzt.',
      'Du kannst Spiele anlegen und Spielmodi hinzufügen.',
      'Veranstaltungen: Du siehst alle Veranstaltungen, kannst eine neue anlegen und einer Veranstaltung beitreten.',
    ],
  },
];
