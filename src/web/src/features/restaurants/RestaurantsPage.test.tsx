import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { fakeApi } from '../../test/fakeApi';
import { RestaurantsPage } from './RestaurantsPage';

const robin = { displayName: 'Robin Blake', role: 'SuperAdmin', restaurantSlug: null };
const brokenServer = () => new Response(null, { status: 500 });

function renderPage() {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } });

  render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter>
        <RestaurantsPage />
      </MemoryRouter>
    </QueryClientProvider>,
  );
}

describe('RestaurantsPage', () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('offers to try again when the restaurants do not load', async () => {
    fakeApi({ '/api/auth/me': () => Response.json(robin), '/api/restaurants': brokenServer });

    renderPage();

    expect(await screen.findByRole('button', { name: 'Try again' })).toBeInTheDocument();
  });

  it('offers to try again when it cannot find out who is signed in', async () => {
    fakeApi({ '/api/auth/me': brokenServer });

    renderPage();

    expect(await screen.findByRole('button', { name: 'Try again' })).toBeInTheDocument();
  });
});
