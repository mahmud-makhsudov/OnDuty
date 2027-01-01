import { checkResponse } from '../../lib/checkResponse';

export type Restaurant = {
  name: string;
  slug: string;
};

export async function getRestaurants(): Promise<Restaurant[]> {
  const response = await fetch('/api/restaurants');

  checkResponse(response, 'Could not load the restaurants');

  return response.json();
}
