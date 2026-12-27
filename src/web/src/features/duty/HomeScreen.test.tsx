import { fireEvent, render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router';
import { describe, expect, it, vi } from 'vitest';
import { HomeScreen, type HomeScreenState } from './HomeScreen';

const maya = { id: '1', name: 'Maya Chen', detail: 'Until 5:00 PM' };
const jordan = {
  id: '2',
  name: 'Jordan Reyes',
  area: 'Front of house',
  day: 'Today',
  time: '4:00 PM',
};

function renderScreen(state: HomeScreenState) {
  render(
    <HomeScreen
      restaurantName="Demo Kitchen"
      homePath="/r/demo-kitchen"
      schedulePath="/r/demo-kitchen/schedule"
      state={state}
    />,
    { wrapper: MemoryRouter },
  );
}

describe('HomeScreen', () => {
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

  it('shows who is on duty, without next up', () => {
    renderScreen({
      status: 'ready',
      frontOfHouse: [maya],
      backOfHouse: [],
      nextUp: [jordan],
      today: 'Fri, Dec 25',
      updatedAt: '2:52 PM',
    });

    expect(screen.getByText('Maya Chen')).toBeInTheDocument();
    expect(screen.getByText('Until 5:00 PM')).toBeInTheDocument();
    expect(screen.getByText('Nobody right now')).toBeInTheDocument();
    expect(screen.getByText('Updated 2:52 PM')).toBeInTheDocument();
    expect(screen.queryByText('Jordan Reyes')).not.toBeInTheDocument();
  });

  it('shows who is next when nobody is on duty', () => {
    renderScreen({
      status: 'ready',
      frontOfHouse: [],
      backOfHouse: [],
      nextUp: [jordan],
      today: 'Fri, Dec 25',
      updatedAt: '3:10 AM',
    });

    expect(screen.getByRole('heading', { name: 'Off duty' })).toBeInTheDocument();
    expect(screen.getByRole('link', { name: 'See this week’s schedule' })).toHaveAttribute(
      'href',
      '/r/demo-kitchen/schedule',
    );
    expect(screen.getByText('Next on duty')).toBeInTheDocument();
    expect(screen.getByText('Jordan Reyes')).toBeInTheDocument();
  });
});
