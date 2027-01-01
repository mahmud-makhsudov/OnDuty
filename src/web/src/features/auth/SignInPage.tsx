import { useMutation, useQueryClient, type QueryKey } from '@tanstack/react-query';
import { useEffect } from 'react';
import { Navigate, useLocation } from 'react-router';
import { SignInError } from './SignInError';
import { SignInScreen } from './SignInScreen';
import { pageAfterSignIn } from './pageAfterSignIn';
import { signIn } from './signIn';
import type { SignInState } from './types';
import { currentUserQuery, useCurrentUser } from './useCurrentUser';

export function SignInPage() {
  const { data: user } = useCurrentUser();
  const state = useLocation().state as SignInState | null;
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
    return <Navigate to={pageAfterSignIn(user, state?.requestedPage)} replace />;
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
