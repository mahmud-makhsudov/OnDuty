import { QueryClientProvider } from '@tanstack/react-query';
import { fireEvent, render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { createQueryClient } from '../../lib/createQueryClient';
import { fakeApi } from '../../test/fakeApi';
import { SignInPage } from './SignInPage';

function submitForm() {
  render(
    <QueryClientProvider client={createQueryClient()}>
      <MemoryRouter>
        <SignInPage />
      </MemoryRouter>
    </QueryClientProvider>,
  );

  fireEvent.change(screen.getByLabelText('Email'), { target: { value: 'maya@example.com' } });
  fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'demo-password' } });
  fireEvent.click(screen.getByRole('button', { name: 'Sign in' }));
}

describe('SignInPage', () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('shows why the API refused', async () => {
    fakeApi({
      '/api/auth/sign-in': () =>
        Response.json({ detail: 'The email or password is wrong.' }, { status: 401 }),
    });

    submitForm();

    expect(await screen.findByRole('alert')).toHaveTextContent('The email or password is wrong.');
  });

  it('shows a general message when the API cannot be reached', async () => {
    fakeApi({ '/api/auth/sign-in': () => Promise.reject(new TypeError('Failed to fetch')) });

    submitForm();

    expect(await screen.findByRole('alert')).toHaveTextContent('We couldn’t sign you in.');
  });

  it('shows a general message when the browser did not keep the cookie', async () => {
    fakeApi({ '/api/auth/sign-in': () => new Response(null, { status: 204 }) });

    submitForm();

    expect(await screen.findByRole('alert')).toHaveTextContent('We couldn’t sign you in.');
  });

  it('waits for the answer before it can be sent again', async () => {
    fakeApi({ '/api/auth/sign-in': () => new Promise(() => {}) });

    submitForm();

    expect(await screen.findByRole('button', { name: 'Signing in…' })).toBeDisabled();
  });
});
