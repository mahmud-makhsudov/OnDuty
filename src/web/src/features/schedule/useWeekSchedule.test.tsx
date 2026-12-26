import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { renderHook, waitFor } from '@testing-library/react';
import type { ReactNode } from 'react';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { useWeekSchedule } from './useWeekSchedule';

describe('useWeekSchedule', () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('loads again when the week changes', async () => {
    const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } });
    vi.spyOn(globalThis, 'fetch').mockImplementation(async (address) =>
      Response.json({ weekStart: String(address).split('week=')[1] }),
    );

    const { result, rerender } = renderHook(({ week }) => useWeekSchedule('demo-kitchen', week), {
      initialProps: { week: '2026-12-21' },
      wrapper: ({ children }: { children: ReactNode }) => (
        <QueryClientProvider client={queryClient}>{children}</QueryClientProvider>
      ),
    });
    await waitFor(() => expect(result.current.data?.weekStart).toBe('2026-12-21'));

    rerender({ week: '2026-12-28' });

    await waitFor(() => expect(result.current.data?.weekStart).toBe('2026-12-28'));
  });
});
