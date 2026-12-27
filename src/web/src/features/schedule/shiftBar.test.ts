import { describe, expect, it } from 'vitest';
import { firstHourOf, hourLabels, toShiftBar } from './shiftBar';

describe('toShiftBar', () => {
  it.each([
    ['06:00:00', '15:00:00', 6, { left: 0, width: 50 }],
    ['15:00:00', '19:30:00', 6, { left: 50, width: 25 }],
    ['00:00:00', '12:00:00', 0, { left: 0, width: 50 }],
  ])('places %s to %s on a day from hour %i', (start, end, firstHour, expected) => {
    expect(toShiftBar(start, end, firstHour)).toEqual(expected);
  });
});

describe('firstHourOf', () => {
  it('is 6 AM on a usual day', () => {
    expect(firstHourOf([{ start: '06:00:00' }, { start: '16:00:00' }])).toBe(6);
  });

  it('is midnight when someone starts before 6 AM', () => {
    expect(firstHourOf([{ start: '05:30:00' }, { start: '16:00:00' }])).toBe(0);
  });
});

describe('hourLabels', () => {
  it.each([
    [6, ['6 AM', '12 PM', '6 PM', '12 AM']],
    [0, ['12 AM', '8 AM', '4 PM', '12 AM']],
  ])('labels a day from hour %i', (firstHour, expected) => {
    expect(hourLabels(firstHour)).toEqual(expected);
  });
});
