import { cn } from '../../lib/cn';

export type StatusTone = 'signal' | 'warn' | 'muted';

const tones: Record<StatusTone, string> = {
  signal: 'bg-signal',
  warn: 'bg-warn',
  muted: 'bg-muted',
};

/** Small coloured dot. Decorative: always pair it with text that says the same thing. */
export function StatusDot({ tone = 'signal' }: { tone?: StatusTone }) {
  return (
    <span aria-hidden="true" className={cn('size-[7px] shrink-0 rounded-full', tones[tone])} />
  );
}
