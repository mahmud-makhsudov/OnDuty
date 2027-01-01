export function homePath(slug: string): string {
  return `/r/${slug}`;
}

export function startPath(restaurantSlug: string | null): string {
  return restaurantSlug ? homePath(restaurantSlug) : '/restaurants';
}

export function schedulePath(slug: string, week?: string): string {
  return week ? `/r/${slug}/schedule?week=${week}` : `/r/${slug}/schedule`;
}
