import { useMutation, useQueryClient, type QueryKey } from '@tanstack/react-query';
import { useEffect } from 'react';
import { Navigate } from 'react-router';
import { startPath } from '../../lib/paths';
import { SignInError } from './SignInError';
import { SignInScreen } from './SignInScreen';
import { signIn } from './signIn';
import { currentUserQuery, useCurrentUser } from './useCurrentUser';

export function SignInPage() {
  const { data: user } = useCurrentUser();
  const queryClient = useQueryClient();
  const { error, isPending, mutate } = useMutation({
    mutationFn: signIn,
    gcTime: 0,
    onSuccess: async () => {
      await queryClient.cancelQueries(currentUserQuery);
      const signedInUser = await queryClient.fetchQuery(currentUserQuery);

      if (!signedInUser) {
        throw new Error('The browser did not keep the sign-in cookie.');
      }
    },
  });

  useEffect(() => {
    if (user === null) {
      queryClient.removeQueries({ predicate: ({ queryKey }) => !isCurrentUser(queryKey) });
    }
  }, [user, queryClient]);

  if (user) {
    return <Navigate to={startPath(user.restaurantSlug)} replace />;
  }

  return (
    <SignInScreen
      notice={error ? noticeFor(error) : undefined}
      isSubmitting={isPending}
      onSubmit={(credentials) => mutate(credentials)}
    />
  );
}

function isCurrentUser(queryKey: QueryKey): boolean {
  return queryKey[0] === currentUserQuery.queryKey[0];
}

function noticeFor(error: Error): string {
  return error instanceof SignInError
    ? error.message
    : 'We couldn’t sign you in. Check your connection and try again.';
}
