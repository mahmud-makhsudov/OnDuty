import { Navigate, Outlet } from 'react-router';
import { AppShell, MonoLabel, PageHeader, TopBar } from '../../components/ui';
import { useCurrentUser } from './useCurrentUser';

export function RequireSignIn() {
  const { data: user, isFetched } = useCurrentUser();

  if (!isFetched) {
    return <CheckingSignIn />;
  }

  return user === null ? <Navigate to="/sign-in" replace /> : <Outlet />;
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
