import { fireEvent, render, screen } from '@testing-library/react';
import { describe, expect, it, vi } from 'vitest';
import { AccountMenu } from './AccountMenu';

describe('AccountMenu', () => {
  it('shows who is signed in', () => {
    render(<AccountMenu name="Robin Blake" role="SuperAdmin" onSignOut={vi.fn()} />);

    expect(screen.getByText('Robin Blake')).toBeInTheDocument();
    expect(screen.getByText('Super admin')).toBeInTheDocument();
  });

  it('signs out', () => {
    const onSignOut = vi.fn();
    render(<AccountMenu name="Alex Rivera" role="Staff" onSignOut={onSignOut} />);

    fireEvent.click(screen.getByText('Sign out'));

    expect(onSignOut).toHaveBeenCalledOnce();
  });

  it('says so when signing out failed', () => {
    render(<AccountMenu name="Alex Rivera" role="Staff" signOutFailed onSignOut={vi.fn()} />);

    expect(screen.getByRole('alert')).toHaveTextContent('We couldn’t sign you out.');
  });
});
