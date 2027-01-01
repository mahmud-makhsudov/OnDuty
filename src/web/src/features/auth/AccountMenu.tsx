import { useId } from 'react';
import { MonoLabel, UserIcon } from '../../components/ui';
import type { UserRole } from './types';

export type AccountMenuProps = {
  name: string;
  role: UserRole;
  signOutFailed?: boolean;
  onSignOut: () => void;
};

const roleLabels: Record<UserRole, string> = {
  Staff: 'Staff',
  Admin: 'Admin',
  SuperAdmin: 'Super admin',
};

export function AccountMenu({ name, role, signOutFailed = false, onSignOut }: AccountMenuProps) {
  const id = useId();

  return (
    <>
      <button
        type="button"
        aria-label="Account"
        popoverTarget={id}
        className="-mr-3 flex size-11 shrink-0 cursor-pointer items-center justify-center"
      >
        <UserIcon />
      </button>
      <div
        id={id}
        popover="auto"
        className="inset-auto top-[54px] right-3.5 m-0 w-58 rounded border border-[#333] bg-surface text-paper shadow-xl shadow-black/60"
      >
        <div className="flex flex-col gap-1 border-b border-line px-4 py-3.5">
          <span className="truncate font-medium">{name}</span>
          <MonoLabel>{roleLabels[role]}</MonoLabel>
        </div>
        <button
          type="button"
          onClick={onSignOut}
          className="h-12 w-full cursor-pointer px-4 text-left text-sm hover:bg-raised"
        >
          Sign out
        </button>
        {signOutFailed && (
          <p role="alert" className="border-t border-line px-4 py-3 text-sm text-warn">
            We couldn’t sign you out. Try again.
          </p>
        )}
      </div>
    </>
  );
}
