import { describe, expect, it } from 'vitest';
import { formatDay } from './formatDay';

describe('formatDay', () => {
  it.each([
    ['2026-12-25', '2026-12-25', 'Today'],
    ['2026-12-26', '2026-12-25', 'Tomorrow'],
    ['2027-01-01', '2026-12-31', 'Tomorrow'],
    ['2026-12-28', '2026-12-25', 'Mon, Dec 28'],
  ])('shows %s as seen on %s', (date, today, expected) => {
    expect(formatDay(date, today)).toBe(expected);
  });
});
