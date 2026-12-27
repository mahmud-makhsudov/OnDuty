export function addDays(date: string, days: number): string {
  const result = new Date(date);
  result.setUTCDate(result.getUTCDate() + days);

  return result.toISOString().slice(0, 10);
}

export function formatDate(date: string): string {
  return format(date, { weekday: 'short', month: 'short', day: 'numeric' });
}

export function formatWeekday(date: string): string {
  return format(date, { weekday: 'short' });
}

export function formatWeek(weekStart: string): string {
  const weekEnd = addDays(weekStart, 6);
  const sameMonth = weekStart.slice(0, 7) === weekEnd.slice(0, 7);

  const start = format(weekStart, { month: 'short', day: 'numeric' });
  const end = format(weekEnd, sameMonth ? { day: 'numeric' } : { month: 'short', day: 'numeric' });

  return `${start} – ${end}`;
}

export function isDate(text: string): boolean {
  return /^\d{4}-\d{2}-\d{2}$/.test(text) && !Number.isNaN(Date.parse(text));
}

function format(date: string, options: Intl.DateTimeFormatOptions): string {
  return new Date(date).toLocaleDateString('en-US', { ...options, timeZone: 'UTC' });
}
