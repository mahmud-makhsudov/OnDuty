import { homePath, startPath } from '../../lib/paths';
import type { CurrentUser } from './types';

export function pageAfterSignIn(user: CurrentUser, requestedPage?: string): string {
  return requestedPage && canOpen(user, requestedPage)
    ? requestedPage
    : startPath(user.restaurantSlug);
}

function canOpen({ role, restaurantSlug }: CurrentUser, page: string): boolean {
  if (role === 'SuperAdmin') {
    return true;
  }

  if (!restaurantSlug) {
    return false;
  }

  const home = homePath(restaurantSlug);

  return page === home || page.startsWith(`${home}/`);
}
