export async function signOut(): Promise<void> {
  const response = await fetch('/api/auth/sign-out', { method: 'POST' });

  if (!response.ok) {
    throw new Error(`Could not sign out (status ${response.status}).`);
  }
}
