import type { OnDutyNow } from './types';

export async function getOnDutyNow(slug: string): Promise<OnDutyNow> {
  const response = await fetch(`/api/restaurants/${encodeURIComponent(slug)}/on-duty`);

  if (!response.ok) {
    throw new Error(`Could not load who is on duty (status ${response.status}).`);
  }

  return response.json();
}
