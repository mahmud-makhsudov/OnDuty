import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useNavigate } from 'react-router';
import type { AccountMenuProps } from './AccountMenu';
import { signOut } from './signOut';
import { currentUserQuery, useCurrentUser } from './useCurrentUser';

export function useAccount(): AccountMenuProps | undefined {
  const { data: user } = useCurrentUser();
  const queryClient = useQueryClient();
  const navigate = useNavigate();
  const { mutate, isError } = useMutation({
    mutationFn: signOut,
    onSuccess: async () => {
      await queryClient.cancelQueries(currentUserQuery);
      queryClient.setQueryData(currentUserQuery.queryKey, null);
      void navigate('/sign-in');
    },
  });

  if (!user) {
    return undefined;
  }

  return {
    name: user.displayName,
    role: user.role,
    signOutFailed: isError,
    onSignOut: () => mutate(),
  };
}
