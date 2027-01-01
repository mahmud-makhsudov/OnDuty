import { AppShell, ButtonRouteLink, PageHeader, TopBar } from './components/ui';

export function NotFoundPage() {
  return (
    <AppShell topBar={<TopBar />}>
      <PageHeader title="Not found" />
      <p>There’s no restaurant at this address. Check the link you were given.</p>
      <div className="mt-auto flex flex-col pt-8">
        <ButtonRouteLink to="/">Back to start</ButtonRouteLink>
      </div>
    </AppShell>
  );
}
