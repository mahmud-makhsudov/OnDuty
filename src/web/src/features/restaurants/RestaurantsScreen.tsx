import { Link } from 'react-router';
import { AppShell, Button, MonoLabel, PageHeader, TopBar } from '../../components/ui';
import { AccountMenu, type AccountMenuProps } from '../auth/AccountMenu';

export type RestaurantRow = {
  name: string;
  path: string;
};

export type RestaurantsScreenState =
  | { status: 'loading' }
  | { status: 'error'; onRetry: () => void }
  | { status: 'ready'; restaurants: RestaurantRow[] };

type RestaurantsScreenProps = {
  account?: AccountMenuProps;
  state: RestaurantsScreenState;
};

export function RestaurantsScreen({ account, state }: RestaurantsScreenProps) {
  return (
    <AppShell topBar={<TopBar action={account && <AccountMenu {...account} />} />}>
      <PageHeader title="Restaurants" />
      <RestaurantsContent state={state} />
    </AppShell>
  );
}

function RestaurantsContent({ state }: { state: RestaurantsScreenState }) {
  if (state.status === 'loading') {
    return (
      <p role="status">
        <MonoLabel>Loading…</MonoLabel>
      </p>
    );
  }

  if (state.status === 'error') {
    return (
      <div role="alert" className="flex flex-col items-start gap-4 border-t border-line pt-4">
        <p>We couldn’t load the restaurants. Check your connection and try again.</p>
        <Button variant="primary" onClick={state.onRetry}>
          Try again
        </Button>
      </div>
    );
  }

  return (
    <ul className="border-t border-line">
      {state.restaurants.map((restaurant) => (
        <li key={restaurant.path} className="border-b border-line">
          <Link
            to={restaurant.path}
            className="flex items-center justify-between gap-3 py-4 text-[22px] leading-tight font-medium tracking-tight no-underline"
          >
            <span className="min-w-0 truncate">{restaurant.name}</span>
            <span aria-hidden="true" className="text-muted">
              →
            </span>
          </Link>
        </li>
      ))}
    </ul>
  );
}
