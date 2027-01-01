import { fireEvent, render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router';
import { describe, expect, it, vi } from 'vitest';
import { RestaurantsScreen } from './RestaurantsScreen';

describe('RestaurantsScreen', () => {
  it('links to every restaurant', () => {
    render(
      <RestaurantsScreen
        state={{
          status: 'ready',
          restaurants: [{ name: 'Demo Kitchen', path: '/r/demo-kitchen' }],
        }}
      />,
      { wrapper: MemoryRouter },
    );

    expect(screen.getByRole('link', { name: 'Demo Kitchen' })).toHaveAttribute(
      'href',
      '/r/demo-kitchen',
    );
  });

  it('offers to try again after an error', () => {
    const onRetry = vi.fn();
    render(<RestaurantsScreen state={{ status: 'error', onRetry }} />, { wrapper: MemoryRouter });

    fireEvent.click(screen.getByRole('button', { name: 'Try again' }));

    expect(onRetry).toHaveBeenCalledOnce();
  });
});
