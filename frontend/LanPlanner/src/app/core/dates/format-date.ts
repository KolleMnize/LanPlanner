/**
 * Formatiert `yyyy-MM-dd` als `dd.MM.yyyy`. Arbeitet nur mit dem Text, ohne `Date`,
 * damit das Datum in keiner Zeitzone um einen Tag verrutscht.
 */
export function formatDate(isoDate: string): string {
  const [year, month, day] = isoDate.split('-');
  return `${day}.${month}.${year}`;
}
