import { fireEvent, render, screen, within } from '@testing-library/react';
import { MemoryRouter } from 'react-router';
import { describe, expect, it, vi } from 'vitest';
import { ScheduleScreen, type ScheduleRow, type ScheduleScreenState } from './ScheduleScreen';

const maya: ScheduleRow = {
  id: '1',
  name: 'Maya Chen',
  time: '9:00 AM – 5:00 PM',
  bar: { left: 10, width: 40 },
  isOpening: true,
  isClosing: false,
};
const jordan: ScheduleRow = {
  id: '2',
  name: 'Jordan Reyes',
  time: '4:00 PM – 11:30 PM',
  bar: { left: 50, width: 40 },
  isOpening: false,
  isClosing: true,
};

function renderScreen(state: ScheduleScreenState) {
  render(
    <ScheduleScreen
      restaurantName="Demo Kitchen"
      homePath="/r/demo-kitchen"
      schedulePath="/r/demo-kitchen/schedule"
      state={state}
    />,
    { wrapper: MemoryRouter },
  );
}

function renderWeek(onSelectDay = vi.fn()) {
  renderScreen({
    status: 'ready',
    title: 'This week',
    weekLabel: 'Dec 21 – 27',
    previousWeekPath: '/r/demo-kitchen/schedule?week=2026-12-14',
    nextWeekPath: '/r/demo-kitchen/schedule?week=2026-12-28',
    days: [
      {
        date: '2026-12-21',
        label: 'Mon, Dec 21',
        weekday: 'Mon',
        dayOfMonth: 21,
        isToday: false,
        isSelected: true,
      },
      {
        date: '2026-12-22',
        label: 'Tue, Dec 22',
        weekday: 'Tue',
        dayOfMonth: 22,
        isToday: true,
        isSelected: false,
      },
    ],
    onSelectDay,
    frontOfHouse: [maya, jordan],
    backOfHouse: [],
    hourLabels: ['6 AM', '12 PM', '6 PM', '12 AM'],
  });
}

function sectionOf(title: string) {
  return within(screen.getByRole('heading', { name: title }).closest('section')!);
}

describe('ScheduleScreen', () => {
  it('says that it is loading', () => {
    renderScreen({ status: 'loading' });

    expect(screen.getByRole('status')).toHaveTextContent('Loading');
  });

  it('offers to try again after an error', () => {
    const onRetry = vi.fn();
    renderScreen({ status: 'error', onRetry });

    fireEvent.click(screen.getByRole('button', { name: 'Try again' }));

    expect(onRetry).toHaveBeenCalledOnce();
  });

  it('links to the previous and the next week', () => {
    renderWeek();

    expect(screen.getByRole('link', { name: 'Previous week' })).toHaveAttribute(
      'href',
      '/r/demo-kitchen/schedule?week=2026-12-14',
    );
    expect(screen.getByRole('link', { name: 'Next week' })).toHaveAttribute(
      'href',
      '/r/demo-kitchen/schedule?week=2026-12-28',
    );
  });

  it('marks the selected day and today', () => {
    renderWeek();

    expect(screen.getByRole('button', { name: 'Mon, Dec 21', pressed: true })).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Tue, Dec 22' })).toHaveAttribute(
      'aria-current',
      'date',
    );
  });

  it('reports which day was picked', () => {
    const onSelectDay = vi.fn();
    renderWeek(onSelectDay);

    fireEvent.click(screen.getByRole('button', { name: 'Tue, Dec 22' }));

    expect(onSelectDay).toHaveBeenCalledWith('2026-12-22');
  });

  it('shows the shifts of each area with opening and closing labels', () => {
    renderWeek();

    const [first, second] = sectionOf('Front of house').getAllByRole('listitem');

    expect(first).toHaveTextContent('Maya ChenOpening9:00 AM – 5:00 PM');
    expect(second).toHaveTextContent('Jordan ReyesClosing4:00 PM – 11:30 PM');
    expect(sectionOf('Back of house').getByText('Nobody scheduled')).toBeInTheDocument();
  });
});
