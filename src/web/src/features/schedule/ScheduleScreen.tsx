import {
  AppShell,
  Button,
  ButtonRouteLink,
  DisplayHeading,
  MonoLabel,
  TopBar,
} from '../../components/ui';
import { cn } from '../../lib/cn';

export type ScheduleRow = {
  id: string;
  name: string;
  time: string;
  isOpening: boolean;
  isClosing: boolean;
};

export type ScheduleDay = {
  id: string;
  label: string;
  isToday: boolean;
  frontOfHouse: ScheduleRow[];
  backOfHouse: ScheduleRow[];
};

export type ScheduleScreenState =
  | { status: 'loading' }
  | { status: 'error'; onRetry: () => void }
  | {
      status: 'ready';
      weekLabel: string;
      previousWeekPath: string;
      nextWeekPath: string;
      days: ScheduleDay[];
    };

type ScheduleScreenProps = {
  restaurantName: string;
  homePath: string;
  schedulePath: string;
  state: ScheduleScreenState;
};

export function ScheduleScreen({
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
        />
      }
    >
      <DisplayHeading className="mt-2 mb-6">Schedule</DisplayHeading>
      <ScheduleContent state={state} />
    </AppShell>
  );
}

function ScheduleContent({ state }: { state: ScheduleScreenState }) {
  if (state.status === 'loading') {
    return (
      <p role="status">
        <MonoLabel>Loading…</MonoLabel>
      </p>
    );
  }

  if (state.status === 'error') {
    return (
      <div role="alert" className="flex flex-col items-start gap-4 border-t border-line pt-4">
        <p>We couldn’t load the schedule. Check your connection and try again.</p>
        <Button variant="primary" onClick={state.onRetry}>
          Try again
        </Button>
      </div>
    );
  }

  return (
    <>
      <nav aria-label="Week" className="mb-6 flex items-center justify-between gap-3">
        <ButtonRouteLink
          to={state.previousWeekPath}
          aria-label="Previous week"
          className="w-11 px-0"
        >
          ←
        </ButtonRouteLink>
        <span className="text-lg font-medium">{state.weekLabel}</span>
        <ButtonRouteLink to={state.nextWeekPath} aria-label="Next week" className="w-11 px-0">
          →
        </ButtonRouteLink>
      </nav>
      <div className="flex flex-col gap-8">
        {state.days.map((day) => (
          <Day key={day.id} day={day} />
        ))}
      </div>
    </>
  );
}

function Day({ day }: { day: ScheduleDay }) {
  const nobodyScheduled = day.frontOfHouse.length === 0 && day.backOfHouse.length === 0;

  return (
    <section aria-current={day.isToday ? 'date' : undefined}>
      <div
        className={cn(
          'flex items-center justify-between border-b pb-2',
          day.isToday ? 'border-paper' : 'border-line',
        )}
      >
        <h2 className="text-lg font-medium">{day.label}</h2>
        {day.isToday && (
          <span className="rounded bg-paper px-2 py-0.5 font-mono text-xs font-medium text-ink uppercase">
            Today
          </span>
        )}
      </div>
      {nobodyScheduled ? (
        <p className="pt-3 text-muted">Nobody scheduled</p>
      ) : (
        <>
          <AreaRows title="Front of house" rows={day.frontOfHouse} />
          <AreaRows title="Back of house" rows={day.backOfHouse} />
        </>
      )}
    </section>
  );
}

function AreaRows({ title, rows }: { title: string; rows: ScheduleRow[] }) {
  if (rows.length === 0) {
    return null;
  }

  return (
    <div className="pt-3">
      <h3>
        <MonoLabel>{title}</MonoLabel>
      </h3>
      <ul>
        {rows.map((row) => (
          <li key={row.id} className="flex items-baseline justify-between gap-3 py-1.5">
            <span className="min-w-0">
              {row.name}
              {row.isOpening && <Tag>Opening</Tag>}
              {row.isClosing && <Tag>Closing</Tag>}
            </span>
            <span className="shrink-0 font-mono text-xs">{row.time}</span>
          </li>
        ))}
      </ul>
    </div>
  );
}

function Tag({ children }: { children: string }) {
  return <span className="ml-2 font-mono text-xs text-muted uppercase">{children}</span>;
}
