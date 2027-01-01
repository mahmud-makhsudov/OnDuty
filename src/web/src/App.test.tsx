import { QueryClientProvider } from '@tanstack/react-query';
import { fireEvent, render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router';
import { afterEach, describe, expect, it, vi } from 'vitest';
import App from './App';
import { createQueryClient } from './lib/createQueryClient';
import { fakeApi } from './test/fakeApi';

function openAddress(address: string) {
  const queryClient = createQueryClient();

  render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter initialEntries={[address]}>
        <App />
      </MemoryRouter>
    </QueryClientProvider>,
  );

  return queryClient;
}

function swipe(fromX: number, toX: number) {
  fireEvent.touchStart(document.body, { touches: [{ clientX: fromX, clientY: 300 }] });
  fireEvent.touchEnd(document.body, { changedTouches: [{ clientX: toX, clientY: 300 }] });
}

function answerWithTheRequestedWeek(input: RequestInfo | URL) {
  const { pathname, searchParams } = new URL(String(input), 'http://localhost');

  return Promise.resolve(
    pathname === '/api/auth/me'
      ? new Response(null, { status: 401 })
      : Response.json({
          restaurantName: 'Demo Kitchen',
          today: '2026-12-26',
          weekStart: searchParams.get('week') ?? '2026-12-21',
          shifts: [],
        }),
  );
}

const onDutyNow = {
  restaurantName: 'Demo Kitchen',
  today: '2026-12-25',
  onDuty: [],
  nextUp: [],
};

const alex = { displayName: 'Alex Rivera', role: 'Staff', restaurantSlug: 'demo-kitchen' };

function fakeSignIn() {
  let isSignedIn = false;

  return fakeApi({
    '/api/auth/me': () => (isSignedIn ? Response.json(alex) : new Response(null, { status: 401 })),
    '/api/auth/sign-in': () => {
      isSignedIn = true;
      return new Response(null, { status: 204 });
    },
    '/api/auth/sign-out': () => {
      isSignedIn = false;
      return new Response(null, { status: 204 });
    },
    '/api/restaurants/demo-kitchen/on-duty': () => Response.json(onDutyNow),
  });
}

function submitSignInForm() {
  fireEvent.change(screen.getByLabelText('Email'), { target: { value: 'staff@example.com' } });
  fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'demo-password' } });
  fireEvent.click(screen.getByRole('button', { name: 'Sign in' }));
}

describe('App', () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('opens the restaurant named in the address', async () => {
    fakeApi({ '/api/restaurants/demo-kitchen/on-duty': () => Response.json(onDutyNow) });

    openAddress('/r/demo-kitchen');

    expect(await screen.findByText('Demo Kitchen')).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Account' })).not.toBeInTheDocument();
  });

  it('opens the schedule of the week in the address', async () => {
    const fetchSpy = vi.spyOn(globalThis, 'fetch').mockImplementation(answerWithTheRequestedWeek);

    openAddress('/r/demo-kitchen/schedule?week=2026-12-28');

    expect(await screen.findByText('Dec 28 – Jan 3')).toBeInTheDocument();
    expect(screen.getByRole('heading', { name: 'Next week' })).toBeInTheDocument();
    expect(fetchSpy).toHaveBeenCalledWith('/api/restaurants/demo-kitchen/schedule?week=2026-12-28');
  });

  it('opens the current week when the week in the address is not a date', () => {
    const fetchSpy = vi.spyOn(globalThis, 'fetch').mockReturnValue(new Promise(() => {}));

    openAddress('/r/demo-kitchen/schedule?week=banana');

    expect(fetchSpy).toHaveBeenCalledWith('/api/restaurants/demo-kitchen/schedule');
  });

  it('moves to the next week on a swipe left and back on a swipe right', async () => {
    vi.spyOn(globalThis, 'fetch').mockImplementation(answerWithTheRequestedWeek);

    openAddress('/r/demo-kitchen/schedule');
    await screen.findByText('Dec 21 – 27');

    swipe(300, 100);
    expect(await screen.findByText('Dec 28 – Jan 3')).toBeInTheDocument();

    swipe(100, 300);
    expect(await screen.findByText('Dec 21 – 27')).toBeInTheDocument();
  });

  it('moves two weeks on two quick swipes', async () => {
    vi.spyOn(globalThis, 'fetch').mockImplementation(answerWithTheRequestedWeek);

    openAddress('/r/demo-kitchen/schedule');
    await screen.findByText('Dec 21 – 27');

    swipe(300, 100);
    swipe(300, 100);

    expect(await screen.findByText('Jan 4 – 10')).toBeInTheDocument();
  });

  it('says so at once when the restaurant does not exist', async () => {
    const answer = vi.fn(() => Response.json({ status: 404 }, { status: 404 }));
    fakeApi({ '/api/restaurants/nowhere/on-duty': answer });

    openAddress('/r/nowhere');

    expect(await screen.findByRole('heading', { name: 'Not found' })).toBeInTheDocument();
    expect(answer).toHaveBeenCalledOnce();
  });

  it('opens the restaurant of the person who signs in', async () => {
    fakeSignIn();

    openAddress('/sign-in');
    submitSignInForm();

    expect(await screen.findByRole('heading', { name: 'Off duty' })).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Account' })).toBeInTheDocument();
    expect(screen.getByText('Alex Rivera')).toBeInTheDocument();
  });

  it('opens the list of restaurants for a SuperAdmin', async () => {
    fakeApi({
      '/api/auth/me': () =>
        Response.json({ displayName: 'Robin Blake', role: 'SuperAdmin', restaurantSlug: null }),
      '/api/restaurants': () => Response.json([{ name: 'Demo Kitchen', slug: 'demo-kitchen' }]),
    });

    openAddress('/sign-in');

    expect(await screen.findByRole('link', { name: 'Demo Kitchen' })).toHaveAttribute(
      'href',
      '/r/demo-kitchen',
    );
    expect(screen.getByRole('button', { name: 'Account' })).toBeInTheDocument();
  });

  it('sends staff from the list of restaurants to their own', async () => {
    const restaurants = vi.fn(() => Response.json([]));
    fakeApi({
      '/api/auth/me': () => Response.json(alex),
      '/api/restaurants': restaurants,
      '/api/restaurants/demo-kitchen/on-duty': () => Response.json(onDutyNow),
    });

    openAddress('/restaurants');

    expect(await screen.findByRole('heading', { name: 'Off duty' })).toBeInTheDocument();
    expect(restaurants).not.toHaveBeenCalled();
  });

  it('asks to sign in before showing the list of restaurants', async () => {
    fakeApi({});

    openAddress('/restaurants');

    expect(await screen.findByRole('heading', { name: 'Sign in' })).toBeInTheDocument();
  });

  it('skips the form when somebody is already signed in', async () => {
    fakeApi({
      '/api/auth/me': () => Response.json(alex),
      '/api/restaurants/demo-kitchen/on-duty': () => Response.json(onDutyNow),
    });

    openAddress('/sign-in');

    expect(await screen.findByRole('heading', { name: 'Off duty' })).toBeInTheDocument();
  });

  it('goes back to the form and forgets everything after signing out', async () => {
    fakeSignIn();

    const queryClient = openAddress('/sign-in');
    submitSignInForm();
    fireEvent.click(await screen.findByText('Sign out'));

    expect(await screen.findByRole('heading', { name: 'Sign in' })).toBeInTheDocument();
    expect(queryClient.getQueryData(['on-duty', 'demo-kitchen'])).toBeUndefined();
  });

  it('shows not found for any other address', () => {
    openAddress('/');

    expect(screen.getByRole('heading', { name: 'Not found' })).toBeInTheDocument();
  });
});
