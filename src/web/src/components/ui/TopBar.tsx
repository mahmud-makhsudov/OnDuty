import type { ReactNode } from 'react';
import { cn } from '../../lib/cn';

export type NavItem = { label: string; href: string; active?: boolean };

type TopBarProps = {
  nav: NavItem[];
  /** Restaurant name, shown in the middle. */
  title: string;
  /** Right-hand slot: account button or "Sign in" link. */
  action?: ReactNode;
};

/** The thin bar at the top of every screen. */
export function TopBar({ nav, title, action }: TopBarProps) {
  return (
    <header className="flex h-[60px] items-center justify-between gap-3 border-b border-line px-5">
      <nav aria-label="Main" className="flex gap-4 text-sm">
        {nav.map((item) => (
          <a
            key={item.href}
            href={item.href}
            aria-current={item.active ? 'page' : undefined}
            className={cn(
              'no-underline',
              item.active ? 'text-paper' : 'text-muted hover:text-paper',
            )}
          >
            {item.label}
          </a>
        ))}
      </nav>
      <span className="truncate font-mono text-xs uppercase text-muted">{title}</span>
      <div className="flex min-w-11 justify-end">{action}</div>
    </header>
  );
}
