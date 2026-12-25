import { describe, expect, it } from 'vitest';
import { formatTime } from './formatTime';

describe('formatTime', () => {
  it.each([
    ['09:00:00', '9:00 AM'],
    ['17:00:00', '5:00 PM'],
    ['23:30:00', '11:30 PM'],
    ['11:59:00', '11:59 AM'],
    ['12:00:00', '12:00 PM'],
    ['12:05:00', '12:05 PM'],
    ['00:00:00', '12:00 AM'],
    ['00:10:00', '12:10 AM'],
  ])('turns %s into %s', (time, expected) => {
    expect(formatTime(time)).toBe(expected);
  });
});
