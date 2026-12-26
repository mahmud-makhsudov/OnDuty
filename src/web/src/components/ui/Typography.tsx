import type { ReactNode } from 'react';
import { cn } from '../../lib/cn';

type TextProps = { children: ReactNode; className?: string };

export function DisplayHeading({ children, className }: TextProps) {
  return (
    <h1 className={cn('text-center font-display text-[64px] leading-[0.9] uppercase', className)}>
      {children}
    </h1>
  );
}

export function MonoLabel({ children, className }: TextProps) {
  return (
    <span className={cn('font-mono text-xs uppercase text-muted', className)}>{children}</span>
  );
}
