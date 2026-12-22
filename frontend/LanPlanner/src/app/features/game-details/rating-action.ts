/** Was ein Klick auf die Sterne auslöst: bewerten (`POST`), ändern (`PUT`) oder nichts. */
export type RatingAction = 'rate' | 'change' | 'none';

/**
 * Aktion für einen Klick auf `stars` bei der bisherigen Bewertung `myStars` (#167, Entscheidungen 1 und 4).
 * Derselbe Stern noch einmal ergibt `none`: so entsteht `Game.RatingUnchanged` gar nicht erst.
 */
export function ratingAction(myStars: number | null, stars: number): RatingAction {
  if (myStars === null) {
    return 'rate';
  }
  return myStars === stars ? 'none' : 'change';
}
