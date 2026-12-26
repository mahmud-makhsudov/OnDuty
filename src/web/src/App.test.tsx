import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen } from '@testing-library/react';
import { afterEach, describe, expect, it, vi } from 'vitest';
import App from './App';

describe('App', () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('opens on the home page', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(Response.json({ onDuty: [], nextUp: [] }));

    render(
      <QueryClientProvider client={new QueryClient()}>
        <App />
      </QueryClientProvider>,
    );

    expect(await screen.findByText('Nobody is on duty right now.')).toBeInTheDocument();
  });
});
