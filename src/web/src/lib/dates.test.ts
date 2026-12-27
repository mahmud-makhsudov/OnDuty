import { describe, expect, it } from 'vitest';
import { addDays, formatDate, formatWeek, formatWeekday, isDate } from './dates';

describe('addDays', () => {
  it.each([
    ['2026-12-21', 6, '2026-12-27'],
    ['2026-12-28', 7, '2027-01-04'],
    ['2027-01-04', -7, '2026-12-28'],
    ['2027-03-14', 1, '2027-03-15'],
  ])('adds to %s %i days', (date, days, expected) => {
    expect(addDays(date, days)).toBe(expected);
  });
});

describe('formatDate', () => {
  it('shows the weekday, month and day', () => {
    expect(formatDate('2026-12-21')).toBe('Mon, Dec 21');
  });
});

describe('formatWeekday', () => {
  it('shows the short weekday', () => {
    expect(formatWeekday('2026-12-21')).toBe('Mon');
  });
});

describe('formatWeek', () => {
  it.each([
    ['2026-12-21', 'Dec 21 – 27'],
    ['2026-12-28', 'Dec 28 – Jan 3'],
  ])('shows the week of %s as %s', (weekStart, expected) => {
    expect(formatWeek(weekStart)).toBe(expected);
  });
});

describe('isDate', () => {
  it.each([
    ['2026-12-21', true],
    ['2026-99-99', false],
    ['banana', false],
    ['', false],
  ])('%s: %s', (text, expected) => {
    expect(isDate(text)).toBe(expected);
  });
});
