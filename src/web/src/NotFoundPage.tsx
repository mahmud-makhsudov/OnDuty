import { AppShell, DisplayHeading, TopBar } from './components/ui';

export function NotFoundPage() {
  return (
    <AppShell topBar={<TopBar title="OnDuty" nav={[]} />}>
      <DisplayHeading className="mt-2 mb-6">Not found</DisplayHeading>
      <p>There’s no restaurant at this address. Check the link you were given.</p>
    </AppShell>
  );
}
