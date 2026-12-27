import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router';
import { expect, it } from 'vitest';
import { NotFoundPage } from './NotFoundPage';

it('shows the OnDuty logo and says that there is no restaurant here', () => {
  render(<NotFoundPage />, { wrapper: MemoryRouter });

  expect(screen.getByRole('img', { name: 'OnDuty' })).toBeInTheDocument();
  expect(screen.getByRole('heading', { name: 'Not found' })).toBeInTheDocument();
});
