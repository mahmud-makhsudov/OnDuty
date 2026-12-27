const lastHour = 24;
const usualFirstHour = 6;

export type ShiftBar = {
  left: number;
  width: number;
};

export function firstHourOf(shifts: { start: string }[]): number {
  return shifts.some((shift) => toHours(shift.start) < usualFirstHour) ? 0 : usualFirstHour;
}

export function toShiftBar(start: string, end: string, firstHour: number): ShiftBar {
  const hours = lastHour - firstHour;

  return {
    left: ((toHours(start) - firstHour) / hours) * 100,
    width: ((toHours(end) - toHours(start)) / hours) * 100,
  };
}

export function hourLabels(firstHour: number): string[] {
  const step = (lastHour - firstHour) / 3;

  return [0, 1, 2, 3].map((index) => formatHour(firstHour + index * step));
}

function toHours(time: string): number {
  const [hour = '', minute = ''] = time.split(':');

  return Number(hour) + Number(minute) / 60;
}

function formatHour(hour: number): string {
  const period = hour % 24 < 12 ? 'AM' : 'PM';

  return `${hour % 12 === 0 ? 12 : hour % 12} ${period}`;
}
