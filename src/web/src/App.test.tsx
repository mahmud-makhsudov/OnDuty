import { QueryClientProvider } from '@tanstack/react-query';
import { fireEvent, render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router';
import { afterEach, describe, expect, it, vi } from 'vitest';
import App from './App';
import { createQueryClient } from './lib/createQueryClient';

function openAddress(address: string) {
  render(
    <QueryClientProvider client={createQueryClient()}>
      <MemoryRouter initialEntries={[address]}>
        <App />
      </MemoryRouter>
    </QueryClientProvider>,
  );
}

function swipe(fromX: number, toX: number) {
  fireEvent.touchStart(document.body, { touches: [{ clientX: fromX, clientY: 300 }] });
  fireEvent.touchEnd(document.body, { changedTouches: [{ clientX: toX, clientY: 300 }] });
}

function answerWithTheRequestedWeek(url: RequestInfo | URL) {
  const { searchParams } = new URL(String(url), 'http://localhost');

  return Promise.resolve(
    Response.json({
      restaurantName: 'Demo Kitchen',
      today: '2026-12-26',
      weekStart: searchParams.get('week') ?? '2026-12-21',
      shifts: [],
    }),
  );
}

describe('App', () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('opens the restaurant named in the address', async () => {
    const fetchSpy = vi.spyOn(globalThis, 'fetch').mockResolvedValue(
      Response.json({
        restaurantName: 'Demo Kitchen',
        today: '2026-12-25',
        onDuty: [],
        nextUp: [],
      }),
    );

    openAddress('/r/demo-kitchen');

    expect(await screen.findByText('Demo Kitchen')).toBeInTheDocument();
    expect(fetchSpy.mock.calls[0]?.[0]).toBe('/api/restaurants/demo-kitchen/on-duty');
  });

  it('opens the schedule of the week in the address', async () => {
    const fetchSpy = vi.spyOn(globalThis, 'fetch').mockResolvedValue(
      Response.json({
        restaurantName: 'Demo Kitchen',
        today: '2026-12-26',
        weekStart: '2026-12-28',
        shifts: [],
      }),
    );

    openAddress('/r/demo-kitchen/schedule?week=2026-12-28');

    expect(await screen.findByText('Dec 28 – Jan 3')).toBeInTheDocument();
    expect(screen.getByRole('heading', { name: 'Next week' })).toBeInTheDocument();
    expect(fetchSpy.mock.calls[0]?.[0]).toBe(
      '/api/restaurants/demo-kitchen/schedule?week=2026-12-28',
    );
  });

  it('opens the current week when the week in the address is not a date', () => {
    const fetchSpy = vi.spyOn(globalThis, 'fetch').mockReturnValue(new Promise(() => {}));

    openAddress('/r/demo-kitchen/schedule?week=banana');

    expect(fetchSpy.mock.calls[0]?.[0]).toBe('/api/restaurants/demo-kitchen/schedule');
  });

  it('moves to the next week on a swipe left and back on a swipe right', async () => {
    vi.spyOn(globalThis, 'fetch').mockImplementation(answerWithTheRequestedWeek);

    openAddress('/r/demo-kitchen/schedule');
    await screen.findByText('Dec 21 – 27');

    swipe(300, 100);
    expect(await screen.findByText('Dec 28 – Jan 3')).toBeInTheDocument();

    swipe(100, 300);
    expect(await screen.findByText('Dec 21 – 27')).toBeInTheDocument();
  });

  it('moves two weeks on two quick swipes', async () => {
    vi.spyOn(globalThis, 'fetch').mockImplementation(answerWithTheRequestedWeek);

    openAddress('/r/demo-kitchen/schedule');
    await screen.findByText('Dec 21 – 27');

    swipe(300, 100);
    swipe(300, 100);

    expect(await screen.findByText('Jan 4 – 10')).toBeInTheDocument();
  });

  it('says so at once when the restaurant does not exist', async () => {
    const fetchSpy = vi
      .spyOn(globalThis, 'fetch')
      .mockResolvedValue(Response.json({ status: 404 }, { status: 404 }));

    openAddress('/r/nowhere');

    expect(await screen.findByRole('heading', { name: 'Not found' })).toBeInTheDocument();
    expect(fetchSpy).toHaveBeenCalledOnce();
  });

  it('shows not found for any other address', () => {
    openAddress('/');

    expect(screen.getByRole('heading', { name: 'Not found' })).toBeInTheDocument();
  });
});
