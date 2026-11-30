import type { ReactNode } from 'react';

type AppShellProps = {
  topBar: ReactNode;
  children: ReactNode;
};

/** Page frame: top bar plus a centred, phone-width content column. */
export function AppShell({ topBar, children }: AppShellProps) {
  return (
    <div className="flex min-h-screen flex-col">
      {topBar}
      <main className="mx-auto flex w-full max-w-md flex-1 flex-col px-5 pt-5 pb-6">
        {children}
      </main>
    </div>
  );
}
