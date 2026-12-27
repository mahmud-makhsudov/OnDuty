import { AppShell, Logo, PageHeader, TopBar } from './components/ui';

export function NotFoundPage() {
  return (
    <AppShell topBar={<TopBar nav={[]} action={<Logo />} />}>
      <PageHeader title="Not found" />
      <p>There’s no restaurant at this address. Check the link you were given.</p>
    </AppShell>
  );
}
