export function formatTime(time: string): string {
  const [hourText = '', minute = ''] = time.split(':');
  const hour = Number(hourText);

  const period = hour < 12 ? 'AM' : 'PM';
  const hourOnClock = hour % 12 === 0 ? 12 : hour % 12;

  return `${hourOnClock}:${minute} ${period}`;
}
