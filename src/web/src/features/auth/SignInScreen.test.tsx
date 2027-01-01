import { fireEvent, render, screen } from '@testing-library/react';
import { describe, expect, it, vi } from 'vitest';
import { SignInScreen } from './SignInScreen';

describe('SignInScreen', () => {
  it('sends the email and the password', () => {
    const onSubmit = vi.fn();
    render(<SignInScreen isSubmitting={false} onSubmit={onSubmit} />);

    fireEvent.change(screen.getByLabelText('Email'), { target: { value: 'maya@example.com' } });
    fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'demo-password' } });
    fireEvent.click(screen.getByRole('button', { name: 'Sign in' }));

    expect(onSubmit).toHaveBeenCalledExactlyOnceWith({
      email: 'maya@example.com',
      password: 'demo-password',
    });
  });

  it('cannot be sent twice', () => {
    render(<SignInScreen isSubmitting onSubmit={vi.fn()} />);

    expect(screen.getByRole('button', { name: 'Signing in…' })).toBeDisabled();
  });

  it('explains what signing in is for when there is no notice', () => {
    render(<SignInScreen isSubmitting={false} onSubmit={vi.fn()} />);

    expect(screen.getByText('Sign in to see who’s on duty.')).toBeInTheDocument();
    expect(screen.queryByRole('alert')).not.toBeInTheDocument();
  });

  it('shows the notice', () => {
    render(
      <SignInScreen
        notice="The email or password is wrong."
        isSubmitting={false}
        onSubmit={vi.fn()}
      />,
    );

    expect(screen.getByRole('alert')).toHaveTextContent('The email or password is wrong.');
  });
});
