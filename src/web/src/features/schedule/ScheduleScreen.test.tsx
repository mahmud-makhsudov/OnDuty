import { fireEvent, render, screen, within } from '@testing-library/react';
import { MemoryRouter } from 'react-router';
import { describe, expect, it, vi } from 'vitest';
import { ScheduleScreen, type ScheduleDay, type ScheduleScreenState } from './ScheduleScreen';

const monday: ScheduleDay = {
  id: '2026-12-21',
  label: 'Mon, Dec 21',
  isToday: false,
  frontOfHouse: [
    { id: '1', name: 'Maya Chen', time: '9:00 AM – 5:00 PM', isOpening: true, isClosing: false },
    {
      id: '2',
      name: 'Jordan Reyes',
      time: '4:00 PM – 11:30 PM',
      isOpening: false,
      isClosing: true,
    },
  ],
  backOfHouse: [],
};
const tuesday: ScheduleDay = {
  id: '2026-12-22',
  label: 'Tue, Dec 22',
  isToday: true,
  frontOfHouse: [],
  backOfHouse: [],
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

function renderWeek() {
  renderScreen({
    status: 'ready',
    weekLabel: 'Dec 21 – 27',
    previousWeekPath: '/r/demo-kitchen/schedule?week=2026-12-14',
    nextWeekPath: '/r/demo-kitchen/schedule?week=2026-12-28',
    days: [monday, tuesday],
  });
}

function sectionOf(day: string) {
  return within(screen.getByRole('heading', { name: day }).closest('section')!);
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

    expect(screen.getByText('Dec 21 – 27')).toBeInTheDocument();
    expect(screen.getByRole('link', { name: 'Previous week' })).toHaveAttribute(
      'href',
      '/r/demo-kitchen/schedule?week=2026-12-14',
    );
    expect(screen.getByRole('link', { name: 'Next week' })).toHaveAttribute(
      'href',
      '/r/demo-kitchen/schedule?week=2026-12-28',
    );
  });

  it('labels who opens and who closes', () => {
    renderWeek();

    const [maya, jordan] = sectionOf('Mon, Dec 21').getAllByRole('listitem');

    expect(maya).toHaveTextContent('Maya ChenOpening9:00 AM – 5:00 PM');
    expect(jordan).toHaveTextContent('Jordan ReyesClosing4:00 PM – 11:30 PM');
  });

  it('marks today and says when nobody is scheduled', () => {
    renderWeek();

    expect(sectionOf('Tue, Dec 22').getByText('Today')).toBeInTheDocument();
    expect(sectionOf('Tue, Dec 22').getByText('Nobody scheduled')).toBeInTheDocument();
    expect(sectionOf('Mon, Dec 21').queryByText('Today')).not.toBeInTheDocument();
  });
});
