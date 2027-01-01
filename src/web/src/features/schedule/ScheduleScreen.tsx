import type { ReactNode } from 'react';
import { Link } from 'react-router';
import { AppShell, Button, MonoLabel, PageHeader, Section, TopBar } from '../../components/ui';
import { cn } from '../../lib/cn';
import { AccountMenu, type AccountMenuProps } from '../auth/AccountMenu';
import type { ShiftBar } from './shiftBar';

export type ScheduleRow = {
  id: string;
  name: string;
  time: string;
  bar: ShiftBar;
  isOpening: boolean;
  isClosing: boolean;
};

export type DayTab = {
  date: string;
  label: string;
  weekday: string;
  dayOfMonth: number;
  isToday: boolean;
  isSelected: boolean;
};

export type ScheduleScreenState =
  | { status: 'loading' }
  | { status: 'error'; onRetry: () => void }
  | {
      status: 'ready';
      title: string;
      weekLabel: string;
      previousWeekPath: string;
      nextWeekPath: string;
      days: DayTab[];
      onSelectDay: (date: string) => void;
      frontOfHouse: ScheduleRow[];
      backOfHouse: ScheduleRow[];
      hourLabels: string[];
    };

type ScheduleScreenProps = {
  account?: AccountMenuProps;
  restaurantName: string;
  homePath: string;
  schedulePath: string;
  state: ScheduleScreenState;
};

export function ScheduleScreen({
  account,
  restaurantName,
  homePath,
  schedulePath,
  state,
}: ScheduleScreenProps) {
  return (
    <AppShell
      topBar={
        <TopBar
          title={restaurantName}
          nav={[
            { label: 'Now', href: homePath },
            { label: 'Schedule', href: schedulePath, active: true },
          ]}
          action={account && <AccountMenu {...account} />}
        />
      }
    >
      <ScheduleContent state={state} />
    </AppShell>
  );
}

function ScheduleContent({ state }: { state: ScheduleScreenState }) {
  if (state.status === 'loading') {
    return (
      <>
        <PageHeader title="Schedule" />
        <p role="status">
          <MonoLabel>Loading…</MonoLabel>
        </p>
      </>
    );
  }

  if (state.status === 'error') {
    return (
      <>
        <PageHeader title="Schedule" />
        <div role="alert" className="flex flex-col items-start gap-4 border-t border-line pt-4">
          <p>We couldn’t load the schedule. Check your connection and try again.</p>
          <Button variant="primary" onClick={state.onRetry}>
            Try again
          </Button>
        </div>
      </>
    );
  }

  return (
    <>
      <PageHeader title={state.title}>
        <nav aria-label="Week" className="flex flex-1 items-center justify-between">
          <WeekLink to={state.previousWeekPath} label="Previous week">
            ← Prev
          </WeekLink>
          <MonoLabel>{state.weekLabel}</MonoLabel>
          <WeekLink to={state.nextWeekPath} label="Next week">
            Next →
          </WeekLink>
        </nav>
      </PageHeader>
      <DayStrip days={state.days} onSelectDay={state.onSelectDay} />
      <div className="mt-6 mb-8 flex flex-col gap-6">
        <AreaSection title="Front of house" rows={state.frontOfHouse} />
        <AreaSection title="Back of house" rows={state.backOfHouse} />
      </div>
      <div aria-hidden="true" className="mt-auto flex justify-between">
        {state.hourLabels.map((label, index) => (
          <MonoLabel key={index}>{label}</MonoLabel>
        ))}
      </div>
    </>
  );
}

function WeekLink({ to, label, children }: { to: string; label: string; children: ReactNode }) {
  return (
    <Link
      to={to}
      aria-label={label}
      className="flex h-11 items-center font-mono text-xs text-muted uppercase no-underline hover:text-paper"
    >
      {children}
    </Link>
  );
}

type DayStripProps = {
  days: DayTab[];
  onSelectDay: (date: string) => void;
};

function DayStrip({ days, onSelectDay }: DayStripProps) {
  return (
    <div className="grid grid-cols-7 divide-x divide-line border-y border-line">
      {days.map((day) => (
        <button
          key={day.date}
          type="button"
          aria-label={day.label}
          aria-pressed={day.isSelected}
          aria-current={day.isToday ? 'date' : undefined}
          onClick={() => onSelectDay(day.date)}
          className={cn(
            'flex h-14 cursor-pointer flex-col items-center justify-center gap-0.5 transition-colors',
            dayColors(day),
          )}
        >
          <span className="font-mono text-[10px] uppercase">{day.weekday}</span>
          <span className="font-medium">{day.dayOfMonth}</span>
        </button>
      ))}
    </div>
  );
}

function dayColors({ isSelected, isToday }: DayTab): string {
  if (isSelected) {
    return 'bg-paper text-ink';
  }

  return isToday ? 'text-paper' : 'text-muted hover:text-paper';
}

function AreaSection({ title, rows }: { title: string; rows: ScheduleRow[] }) {
  return (
    <Section title={title}>
      {rows.length > 0 ? (
        <ul>
          {rows.map((row) => (
            <ShiftRow key={row.id} row={row} />
          ))}
        </ul>
      ) : (
        <p className="border-b border-line py-3.5 text-muted">Nobody scheduled</p>
      )}
    </Section>
  );
}

function ShiftRow({ row }: { row: ScheduleRow }) {
  return (
    <li className="flex flex-col gap-2.5 border-b border-line py-3.5">
      <div className="flex items-baseline justify-between gap-3">
        <span className="min-w-0 text-lg font-medium">
          {row.name}
          {row.isOpening && <Tag>Opening</Tag>}
          {row.isClosing && <Tag>Closing</Tag>}
        </span>
        <MonoLabel className="shrink-0">{row.time}</MonoLabel>
      </div>
      <div aria-hidden="true" className="relative h-1 bg-raised">
        <div
          className="absolute inset-y-0 bg-paper"
          style={{ left: `${row.bar.left}%`, width: `${row.bar.width}%` }}
        />
      </div>
    </li>
  );
}

function Tag({ children }: { children: string }) {
  return <MonoLabel className="ml-2 font-normal">{children}</MonoLabel>;
}
