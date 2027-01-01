import type { ReactNode } from 'react';
import { Link } from 'react-router';
import { cn } from '../../lib/cn';
import { Logo } from './Logo';

export type NavItem = { label: string; href: string; active?: boolean };

type TopBarProps = {
  nav?: NavItem[];
  title?: string;
  action?: ReactNode;
};

export function TopBar({ nav = [], title, action }: TopBarProps) {
  return (
    <header className="flex h-[60px] items-center justify-between gap-3 border-b border-line px-5">
      {nav.length > 0 ? (
        <nav aria-label="Main" className="flex shrink-0 gap-4 text-sm">
          {nav.map((item) => (
            <Link
              key={item.href}
              to={item.href}
              aria-current={item.active ? 'page' : undefined}
              className={cn(
                'no-underline',
                item.active ? 'text-paper' : 'text-muted hover:text-paper',
              )}
            >
              {item.label}
            </Link>
          ))}
        </nav>
      ) : (
        <Logo />
      )}
      <div className="flex min-w-0 items-center gap-3">
        {title && <span className="truncate font-mono text-xs uppercase text-muted">{title}</span>}
        {action}
      </div>
    </header>
  );
}
