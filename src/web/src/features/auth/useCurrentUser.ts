import { queryOptions, useQuery } from '@tanstack/react-query';
import { getCurrentUser } from './getCurrentUser';

export const currentUserQuery = queryOptions({
  queryKey: ['current-user'],
  queryFn: getCurrentUser,
});

export function useCurrentUser() {
  return useQuery(currentUserQuery);
}
