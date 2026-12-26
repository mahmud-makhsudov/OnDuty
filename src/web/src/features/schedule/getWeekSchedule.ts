import { NotFoundError } from '../../lib/NotFoundError';
import type { WeekSchedule } from './types';

export async function getWeekSchedule(slug: string, week?: string): Promise<WeekSchedule> {
  const path = `/api/restaurants/${encodeURIComponent(slug)}/schedule`;
  const response = await fetch(week ? `${path}?week=${encodeURIComponent(week)}` : path);

  if (response.status === 404) {
    throw new NotFoundError('The restaurant was not found.');
  }

  if (!response.ok) {
    throw new Error(`Could not load the schedule (status ${response.status}).`);
  }

  return response.json();
}
