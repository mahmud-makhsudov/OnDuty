import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { fireEvent, render, screen, within } from '@testing-library/react';
import { MemoryRouter } from 'react-router';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { HomePage } from './HomePage';
import type { OnDutyManager, OnDutyNow, Shift } from './types';

const maya: OnDutyManager = {
  managerName: 'Maya Chen',
  area: 'FrontOfHouse',
  date: '2026-12-25',
  start: '09:00:00',
  end: '17:00:00',
  phoneNumber: '+14165550101',
  handover: null,
};
const priya: OnDutyManager = { ...maya, managerName: 'Priya Nair', area: 'BackOfHouse' };
const jordan: Shift = {
  managerName: 'Jordan Reyes',
  area: 'FrontOfHouse',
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

  it('lets staff call and text a manager on duty', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(apiAnswers({ onDuty: [maya], nextUp: [] }));

    renderPage();

    expect(await screen.findByRole('link', { name: 'Call Maya Chen' })).toHaveAttribute(
      'href',
      'tel:+14165550101',
    );
    expect(screen.getByRole('link', { name: 'Text Maya Chen' })).toHaveAttribute(
      'href',
      'sms:+14165550101',
    );
  });

  it('shows a manager without a phone number, but no way to reach them', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(
      apiAnswers({ onDuty: [{ ...maya, phoneNumber: null }], nextUp: [] }),
    );

    renderPage();

    expect(await screen.findByText('Maya Chen')).toBeInTheDocument();
    expect(screen.queryByRole('link', { name: /Maya Chen/ })).not.toBeInTheDocument();
  });

  it.each([
    [['Jordan Reyes'], 'Leaves 5:00 PM → Jordan Reyes'],
    [['Alex Kim', 'Jordan Reyes'], 'Leaves 5:00 PM → Alex Kim, Jordan Reyes'],
    [[], 'Leaves 5:00 PM'],
  ])('highlights a manager who leaves soon: %j', async (takingOver, expected) => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(
      apiAnswers({ onDuty: [{ ...maya, handover: { takingOver } }], nextUp: [] }),
    );

    renderPage();

    expect(await screen.findByText(expected)).toHaveClass('text-warn');
  });

  it('shows who starts next when nobody is on duty', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(apiAnswers({ onDuty: [], nextUp: [jordan] }));

    renderPage();

    expect(await screen.findByText('Jordan Reyes')).toBeInTheDocument();
    expect(screen.getByRole('heading', { name: 'Off duty' })).toBeInTheDocument();
    expect(screen.getByRole('listitem')).toHaveTextContent(
      'Jordan ReyesFront of house4:00 PMTomorrow',
    );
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
