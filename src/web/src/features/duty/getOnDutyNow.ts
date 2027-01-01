import { checkResponse } from '../../lib/checkResponse';
import type { OnDutyNow } from './types';

export async function getOnDutyNow(slug: string): Promise<OnDutyNow> {
  const response = await fetch(`/api/restaurants/${encodeURIComponent(slug)}/on-duty`);

  checkResponse(response, 'Could not load who is on duty');

  return response.json();
}
