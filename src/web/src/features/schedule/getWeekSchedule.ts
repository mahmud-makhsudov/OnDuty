import { checkResponse } from '../../lib/checkResponse';
import type { WeekSchedule } from './types';

export async function getWeekSchedule(slug: string, week?: string): Promise<WeekSchedule> {
  const path = `/api/restaurants/${encodeURIComponent(slug)}/schedule`;
  const response = await fetch(week ? `${path}?week=${encodeURIComponent(week)}` : path);

  checkResponse(response, 'Could not load the schedule');

  return response.json();
}
