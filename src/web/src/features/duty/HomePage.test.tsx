import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { fireEvent, render, screen, within } from '@testing-library/react';
import { MemoryRouter } from 'react-router';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { HomePage } from './HomePage';
import type { OnDutyNow, PublicShift } from './types';

const maya: PublicShift = {
  managerName: 'Maya Chen',
  area: 'FrontOfHouse',
  date: '2026-12-25',
  start: '09:00:00',
  end: '17:00:00',
};
const priya: PublicShift = { ...maya, managerName: 'Priya Nair', area: 'BackOfHouse' };
const jordan: PublicShift = {
  ...maya,
  managerName: 'Jordan Reyes',
  date: '2026-12-26',
  start: '16:00:00',
  end: '23:30:00',
};

function apiAnswers(shifts: Pick<OnDutyNow, 'onDuty' | 'nextUp'>) {
  const answer: OnDutyNow = { restaurantName: 'Demo Kitchen', today: '2026-12-25', ...shifts };

  return Response.json(answer);
}

function renderPage() {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } });

  render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter>
        <HomePage slug="demo-kitchen" />
      </MemoryRouter>
    </QueryClientProvider>,
  );

  return queryClient;
}

function sectionOf(title: string) {
  return within(screen.getByRole('heading', { name: title }).closest('section')!);
}

describe('HomePage', () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('shows each manager in their own area with the time they leave', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(
      apiAnswers({ onDuty: [maya, priya], nextUp: [] }),
    );

    renderPage();
    await screen.findByText('Maya Chen');

    expect(sectionOf('Front of house').getByText('Maya Chen')).toBeInTheDocument();
    expect(sectionOf('Front of house').getByText('Until 5:00 PM')).toBeInTheDocument();
    expect(screen.getByRole('link', { name: 'Now' })).toHaveAttribute('href', '/r/demo-kitchen');
    expect(sectionOf('Back of house').getByText('Priya Nair')).toBeInTheDocument();
  });

  it('shows who starts next when nobody is on duty', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(apiAnswers({ onDuty: [], nextUp: [jordan] }));

    renderPage();

    expect(await screen.findByText('Jordan Reyes')).toBeInTheDocument();
    expect(screen.getByText('Tomorrow at 4:00 PM')).toBeInTheDocument();
  });

  it('loads again when the visitor tries again after an error', async () => {
    vi.spyOn(globalThis, 'fetch')
      .mockRejectedValueOnce(new Error('network down'))
      .mockResolvedValueOnce(apiAnswers({ onDuty: [maya], nextUp: [] }));

    renderPage();
    fireEvent.click(await screen.findByRole('button', { name: 'Try again' }));

    expect(await screen.findByText('Maya Chen')).toBeInTheDocument();
  });

  it('keeps showing the last answer when a reload fails', async () => {
    vi.spyOn(globalThis, 'fetch')
      .mockResolvedValueOnce(apiAnswers({ onDuty: [maya], nextUp: [] }))
      .mockRejectedValueOnce(new Error('network down'));

    const queryClient = renderPage();
    await screen.findByText('Maya Chen');
    await queryClient.refetchQueries();

    expect(screen.getByText('Maya Chen')).toBeInTheDocument();
    expect(screen.queryByRole('alert')).not.toBeInTheDocument();
  });
});
