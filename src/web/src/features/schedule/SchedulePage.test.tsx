import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen, within } from '@testing-library/react';
import { MemoryRouter } from 'react-router';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { SchedulePage } from './SchedulePage';
import type { ScheduledShift, WeekSchedule } from './types';

const maya: ScheduledShift = {
  managerName: 'Maya Chen',
  area: 'FrontOfHouse',
  date: '2026-12-28',
  start: '09:00:00',
  end: '17:00:00',
  isOpening: true,
  isClosing: false,
};
const priya: ScheduledShift = {
  ...maya,
  managerName: 'Priya Nair',
  area: 'BackOfHouse',
  date: '2027-01-03',
};
const schedule: WeekSchedule = {
  restaurantName: 'Demo Kitchen',
  today: '2026-12-28',
  weekStart: '2026-12-28',
  shifts: [maya, priya],
};

function renderPage() {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } });

  render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter>
        <SchedulePage slug="demo-kitchen" week="2026-12-28" />
      </MemoryRouter>
    </QueryClientProvider>,
  );
}

function sectionOf(day: string) {
  return within(screen.getByRole('heading', { name: day }).closest('section')!);
}

describe('SchedulePage', () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('shows seven days with every shift on its own day', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(Response.json(schedule));

    renderPage();
    await screen.findByText('Dec 28 – Jan 3');

    expect(screen.getAllByRole('heading', { level: 2 })).toHaveLength(7);
    expect(sectionOf('Mon, Dec 28').getByText('Front of house')).toBeInTheDocument();
    expect(sectionOf('Mon, Dec 28').getByRole('listitem')).toHaveTextContent(
      'Maya ChenOpening9:00 AM – 5:00 PM',
    );
    expect(sectionOf('Mon, Dec 28').getByText('Today')).toBeInTheDocument();
    expect(sectionOf('Sun, Jan 3').getByText('Back of house')).toBeInTheDocument();
    expect(sectionOf('Tue, Dec 29').getByText('Nobody scheduled')).toBeInTheDocument();
  });

  it('links to the weeks before and after', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(Response.json(schedule));

    renderPage();

    expect(await screen.findByRole('link', { name: 'Previous week' })).toHaveAttribute(
      'href',
      '/r/demo-kitchen/schedule?week=2026-12-21',
    );
    expect(screen.getByRole('link', { name: 'Next week' })).toHaveAttribute(
      'href',
      '/r/demo-kitchen/schedule?week=2027-01-04',
    );
  });

  it('offers to try again when loading fails', async () => {
    vi.spyOn(globalThis, 'fetch').mockRejectedValue(new Error('network down'));

    renderPage();

    expect(await screen.findByRole('button', { name: 'Try again' })).toBeInTheDocument();
  });
});
