import { afterEach, describe, expect, it, vi } from 'vitest';
import { fakeApi } from '../../test/fakeApi';
import { getCurrentUser } from './getCurrentUser';

describe('getCurrentUser', () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('returns who is signed in', async () => {
    const user = { displayName: 'Alex Rivera', role: 'Staff', restaurantSlug: 'demo-kitchen' };
    fakeApi({ '/api/auth/me': () => Response.json(user) });

    await expect(getCurrentUser()).resolves.toEqual(user);
  });

  it('returns nobody when the visitor is not signed in', async () => {
    fakeApi({ '/api/auth/me': () => new Response(null, { status: 401 }) });

    await expect(getCurrentUser()).resolves.toBeNull();
  });

  it('fails when the server has a problem', async () => {
    fakeApi({ '/api/auth/me': () => new Response(null, { status: 500 }) });

    await expect(getCurrentUser()).rejects.toThrow('500');
  });
});
