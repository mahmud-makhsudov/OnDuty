import { afterEach, describe, expect, it, vi } from 'vitest';
import { SignInError } from './SignInError';
import { signIn } from './signIn';

const credentials = { email: 'maya@example.com', password: 'demo-password' };

describe('signIn', () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('sends the email and the password to the API', async () => {
    const fetchSpy = vi
      .spyOn(globalThis, 'fetch')
      .mockResolvedValue(new Response(null, { status: 204 }));

    await signIn(credentials);

    expect(fetchSpy).toHaveBeenCalledExactlyOnceWith('/api/auth/sign-in', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(credentials),
    });
  });

  it.each([401, 403])('passes on the reason when the API answers %i', async (status) => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(
      Response.json({ detail: 'The reason.' }, { status }),
    );

    await expect(signIn(credentials)).rejects.toThrow(new SignInError('The reason.'));
  });

  it('does not treat a broken server as a refusal', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(new Response(null, { status: 500 }));

    await expect(signIn(credentials)).rejects.not.toBeInstanceOf(SignInError);
  });
});
