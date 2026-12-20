import { formatDate } from './format-date';

describe('formatDate', () => {
  it('formatDate_IsoDate_ReturnsGermanFormat', () => {
    expect(formatDate('2026-01-05')).toBe('05.01.2026');
  });
});
