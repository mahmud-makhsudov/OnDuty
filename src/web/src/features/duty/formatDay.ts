const millisecondsPerDay = 24 * 60 * 60 * 1000;

export function formatDay(date: string, today: string): string {
  const daysAhead = (Date.parse(date) - Date.parse(today)) / millisecondsPerDay;

  if (daysAhead === 0) {
    return 'Today';
  }

  if (daysAhead === 1) {
    return 'Tomorrow';
  }

  return new Date(date).toLocaleDateString('en-US', {
    weekday: 'short',
    month: 'short',
    day: 'numeric',
    timeZone: 'UTC',
  });
}
