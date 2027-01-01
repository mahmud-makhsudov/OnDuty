import { Navigate, Outlet, useLocation } from 'react-router';
import { AppShell, MonoLabel, PageHeader, TopBar } from '../../components/ui';
import type { SignInState } from './types';
import { useCurrentUser } from './useCurrentUser';

export function RequireSignIn() {
  const { data: user, isFetched } = useCurrentUser();
  const { pathname, search } = useLocation();

  if (!isFetched) {
    return <CheckingSignIn />;
  }

  if (user === null) {
    const state: SignInState = { requestedPage: pathname + search };

    return <Navigate to="/sign-in" replace state={state} />;
  }

  return <Outlet />;
}

function CheckingSignIn() {
  return (
    <div className="animate-appear-late">
      <AppShell topBar={<TopBar />}>
        <PageHeader title="One moment" />
        <p role="status">
          <MonoLabel>Loading…</MonoLabel>
        </p>
      </AppShell>
    </div>
  );
}
