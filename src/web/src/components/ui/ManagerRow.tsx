import { ButtonLink } from './Button';
import { PhoneIcon } from './Icons';
import { StatusDot } from './StatusDot';
import { cn } from '../../lib/cn';

export type ManagerRowProps = {
  name: string;
  detail: string;
  detailTone?: 'normal' | 'warn';
  onDuty?: boolean;
  phone?: string;
};

export function ManagerRow({
  name,
  detail,
  detailTone = 'normal',
  onDuty = true,
  phone,
}: ManagerRowProps) {
  return (
    <div className="flex items-center gap-3 border-b border-line py-3.5">
      <div className="flex min-w-0 flex-1 flex-col gap-1">
        <div className="flex items-center gap-2 text-[22px] leading-tight font-medium tracking-tight">
          {onDuty && <StatusDot />}
          <span className="truncate">{name}</span>
        </div>
        <span
          className={cn(
            'font-mono text-xs uppercase',
            detailTone === 'warn' ? 'text-warn' : 'text-muted',
          )}
        >
          {detail}
        </span>
      </div>
      {phone && (
        <>
          <ButtonLink href={`tel:${phone}`} aria-label={`Call ${name}`} className="w-11 px-0">
            <PhoneIcon />
          </ButtonLink>
          <ButtonLink href={`sms:${phone}`} variant="primary" aria-label={`Text ${name}`}>
            Text
          </ButtonLink>
        </>
      )}
    </div>
  );
}
