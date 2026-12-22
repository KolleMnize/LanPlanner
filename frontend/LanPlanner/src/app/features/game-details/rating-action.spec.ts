import { ratingAction } from './rating-action';

describe('ratingAction', () => {
  it('ratingAction_NoRating_ReturnsRate', () => {
    expect(ratingAction(null, 3)).toBe('rate');
  });

  it('ratingAction_OtherStars_ReturnsChange', () => {
    expect(ratingAction(4, 2)).toBe('change');
  });

  it('ratingAction_SameStars_ReturnsNone', () => {
    expect(ratingAction(4, 4)).toBe('none');
  });
});
