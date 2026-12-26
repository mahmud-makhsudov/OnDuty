import { QueryClient } from '@tanstack/react-query';
import { NotFoundError } from './NotFoundError';

const maxRetries = 3;

export function createQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: {
        retry: (failureCount, error) =>
          !(error instanceof NotFoundError) && failureCount < maxRetries,
      },
    },
  });
}
