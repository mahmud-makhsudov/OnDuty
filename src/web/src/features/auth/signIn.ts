import { SignInError } from './SignInError';
import type { Credentials } from './types';

export async function signIn(credentials: Credentials): Promise<void> {
  const response = await fetch('/api/auth/sign-in', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(credentials),
  });

  if (response.status === 401 || response.status === 403) {
    const problem: { detail: string } = await response.json();

    throw new SignInError(problem.detail);
  }

  if (!response.ok) {
    throw new Error(`Could not sign in (status ${response.status}).`);
  }
}
