import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { fireEvent, render, screen, within } from '@testing-library/react';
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

function sectionOf(title: string) {
  return within(screen.getByRole('heading', { name: title }).closest('section')!);
}

describe('SchedulePage', () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('opens on today', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(Response.json(schedule));

    renderPage();
    await screen.findByRole('heading', { name: 'This week' });

    expect(screen.getByText('Dec 28 – Jan 3')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Mon, Dec 28', pressed: true })).toBeInTheDocument();
    expect(sectionOf('Front of house').getByRole('listitem')).toHaveTextContent(
      'Maya ChenOpening9:00 AM – 5:00 PM',
    );
    expect(sectionOf('Back of house').getByText('Nobody scheduled')).toBeInTheDocument();
  });

  it('shows the shifts of the day that is picked', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(Response.json(schedule));

    renderPage();
    fireEvent.click(await screen.findByRole('button', { name: 'Sun, Jan 3' }));

    expect(screen.getByRole('button', { name: 'Sun, Jan 3', pressed: true })).toBeInTheDocument();
    expect(sectionOf('Back of house').getByText('Priya Nair')).toBeInTheDocument();
    expect(screen.queryByText('Maya Chen')).not.toBeInTheDocument();
  });

  it.each([
    ['2026-12-21', 'Next week', 'Mon, Dec 28'],
    ['2027-01-04', 'Last week', 'Mon, Dec 28'],
    ['2027-02-01', 'Schedule', 'Mon, Dec 28'],
  ])('opens on Monday when today is %s: %s', async (today, title, monday) => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(Response.json({ ...schedule, today }));

    renderPage();

    expect(await screen.findByRole('button', { name: monday, pressed: true })).toBeInTheDocument();
    expect(screen.getByRole('heading', { name: title })).toBeInTheDocument();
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
