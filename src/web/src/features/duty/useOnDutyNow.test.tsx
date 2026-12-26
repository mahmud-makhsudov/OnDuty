import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { renderHook, waitFor } from '@testing-library/react';
import type { ReactNode } from 'react';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { useOnDutyNow } from './useOnDutyNow';

function wrapper({ children }: { children: ReactNode }) {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } });

  return <QueryClientProvider client={queryClient}>{children}</QueryClientProvider>;
}

describe('useOnDutyNow', () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('starts pending and then holds the answer', async () => {
    const answer = { onDuty: [], nextUp: [] };
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(Response.json(answer));

    const { result } = renderHook(() => useOnDutyNow('demo-kitchen'), { wrapper });

    expect(result.current.isPending).toBe(true);
    await waitFor(() => expect(result.current.data).toEqual(answer));
  });

  it('reports an error when loading fails', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(Response.json({}, { status: 404 }));

    const { result } = renderHook(() => useOnDutyNow('nowhere'), { wrapper });

    await waitFor(() => expect(result.current.isError).toBe(true));
  });
});
