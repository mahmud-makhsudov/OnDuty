import type { ReactNode } from 'react';

type SectionProps = {
  title: string;
  count?: number;
  children: ReactNode;
};

export function Section({ title, count, children }: SectionProps) {
  return (
    <section className="flex flex-col">
      <div className="flex justify-between border-b border-line pb-2 font-mono text-xs uppercase text-muted">
        <h2 className="font-normal">{title}</h2>
        {count !== undefined && <span>{String(count).padStart(2, '0')}</span>}
      </div>
      {children}
    </section>
  );
}
