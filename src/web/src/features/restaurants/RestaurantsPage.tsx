import { useQuery } from '@tanstack/react-query';
import { Navigate } from 'react-router';
import { homePath, startPath } from '../../lib/paths';
import type { AccountMenuProps } from '../auth/AccountMenu';
import { useCurrentUser } from '../auth/useCurrentUser';
import { getRestaurants } from './getRestaurants';
import { RestaurantsScreen, type RestaurantsScreenState } from './RestaurantsScreen';

export function RestaurantsPage({ account }: { account?: AccountMenuProps }) {
  const { data: user, isError: userFailed, refetch: refetchUser } = useCurrentUser();
  const restaurants = useQuery({
    queryKey: ['restaurants'],
    queryFn: getRestaurants,
    enabled: user?.role === 'SuperAdmin',
  });

  if (user === null) {
    return <Navigate to="/sign-in" replace />;
  }

  if (user && user.role !== 'SuperAdmin') {
    return <Navigate to={startPath(user.restaurantSlug)} replace />;
  }

  let state: RestaurantsScreenState = { status: 'loading' };

  if (restaurants.data) {
    state = {
      status: 'ready',
      restaurants: restaurants.data.map(({ name, slug }) => ({ name, path: homePath(slug) })),
    };
  } else if (restaurants.isError) {
    state = { status: 'error', onRetry: () => void restaurants.refetch() };
  } else if (userFailed) {
    state = { status: 'error', onRetry: () => void refetchUser() };
  }

  return <RestaurantsScreen account={account} state={state} />;
}
