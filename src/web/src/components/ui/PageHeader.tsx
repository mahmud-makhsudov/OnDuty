import type { ReactNode } from 'react';
import { cn } from '../../lib/cn';
import { DisplayHeading } from './Typography';

type PageHeaderProps = {
  title: string;
  dimmed?: boolean;
  children?: ReactNode;
};

export function PageHeader({ title, dimmed = false, children }: PageHeaderProps) {
  return (
    <>
      <div className="-mt-2 flex h-11 items-center justify-between">{children}</div>
      <DisplayHeading className={cn('mt-1 mb-5', dimmed && 'text-dim')}>{title}</DisplayHeading>
    </>
  );
}
