import type { ReactNode } from 'react';
import { cn } from '../../lib/cn';

type TextProps = { children: ReactNode; className?: string };

/** Big condensed uppercase page headline (Anton). One per screen. */
export function DisplayHeading({ children, className }: TextProps) {
  return (
    <h1 className={cn('font-display text-[64px] leading-[0.9] uppercase', className)}>
      {children}
    </h1>
  );
}

/** Small uppercase monospace label for dates, times and metadata. */
export function MonoLabel({ children, className }: TextProps) {
  return (
    <span className={cn('font-mono text-xs uppercase text-muted', className)}>{children}</span>
  );
}
