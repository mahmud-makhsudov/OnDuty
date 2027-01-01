export type Restaurant = {
  name: string;
  slug: string;
};

export async function getRestaurants(): Promise<Restaurant[]> {
  const response = await fetch('/api/restaurants');

  if (!response.ok) {
    throw new Error(`Could not load the restaurants (status ${response.status}).`);
  }

  return response.json();
}
