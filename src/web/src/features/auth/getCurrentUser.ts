import type { CurrentUser } from './types';

export async function getCurrentUser(): Promise<CurrentUser | null> {
  const response = await fetch('/api/auth/me');

  if (response.status === 401) {
    return null;
  }

  if (!response.ok) {
    throw new Error(`Could not load the current user (status ${response.status}).`);
  }

  return response.json();
}
