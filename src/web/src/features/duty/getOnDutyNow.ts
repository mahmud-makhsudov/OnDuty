import { NotFoundError } from '../../lib/NotFoundError';
import type { OnDutyNow } from './types';

export async function getOnDutyNow(slug: string): Promise<OnDutyNow> {
  const response = await fetch(`/api/restaurants/${encodeURIComponent(slug)}/on-duty`);

  if (response.status === 404) {
    throw new NotFoundError('The restaurant was not found.');
  }

  if (!response.ok) {
    throw new Error(`Could not load who is on duty (status ${response.status}).`);
  }

  return response.json();
}
