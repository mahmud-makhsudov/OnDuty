import { QueryCache, QueryClient } from '@tanstack/react-query';
import { currentUserQuery } from '../features/auth/useCurrentUser';
import { NotFoundError } from './NotFoundError';
import { UnauthorizedError } from './UnauthorizedError';

const maxRetries = 3;

export function createQueryClient() {
  const queryClient = new QueryClient({
    queryCache: new QueryCache({
      onError: (error) => {
        if (error instanceof UnauthorizedError) {
          void queryClient.invalidateQueries(currentUserQuery);
        }
      },
    }),
    defaultOptions: {
      queries: {
        retry: (failureCount, error) => canHelpToRetry(error) && failureCount < maxRetries,
      },
    },
  });

  return queryClient;
}

function canHelpToRetry(error: Error): boolean {
  return !(error instanceof NotFoundError || error instanceof UnauthorizedError);
}
