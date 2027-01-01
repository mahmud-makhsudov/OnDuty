import type { ReactNode } from 'react';
import {
  AppShell,
  Button,
  ButtonRouteLink,
  ManagerRow,
  MonoLabel,
  PageHeader,
  Section,
  TopBar,
} from '../../components/ui';
import { AccountMenu, type AccountMenuProps } from '../auth/AccountMenu';

export type HomeRow = {
  id: string;
  name: string;
  detail: string;
  detailTone?: 'normal' | 'warn';
  phone?: string;
};

export type NextUpRow = {
  id: string;
  name: string;
  area: string;
  day: string;
  time: string;
};

export type HomeScreenState =
  | { status: 'loading' }
  | { status: 'error'; onRetry: () => void }
  | {
      status: 'ready';
      frontOfHouse: HomeRow[];
      backOfHouse: HomeRow[];
      nextUp: NextUpRow[];
      today: string;
      updatedAt: string;
    };

type HomeScreenProps = {
  account?: AccountMenuProps;
  restaurantName: string;
  homePath: string;
  schedulePath: string;
  state: HomeScreenState;
};

export function HomeScreen({
  account,
  restaurantName,
  homePath,
  schedulePath,
  state,
}: HomeScreenProps) {
  return (
    <AppShell
      topBar={
        <TopBar
          title={restaurantName}
          nav={[
            { label: 'Now', href: homePath, active: true },
            { label: 'Schedule', href: schedulePath },
          ]}
          action={account && <AccountMenu {...account} />}
        />
      }
    >
      <HomeContent schedulePath={schedulePath} state={state} />
    </AppShell>
  );
}

type HomeContentProps = Pick<HomeScreenProps, 'schedulePath' | 'state'>;

function HomeContent({ schedulePath, state }: HomeContentProps) {
  if (state.status === 'loading') {
    return (
      <>
        <PageHeader title="On duty" />
        <p role="status">
          <MonoLabel>Loading…</MonoLabel>
        </p>
      </>
    );
  }

  if (state.status === 'error') {
    return (
      <>
        <PageHeader title="On duty" />
        <div role="alert" className="flex flex-col items-start gap-4 border-t border-line pt-4">
          <p>We couldn’t load who is on duty. Check your connection and try again.</p>
          <Button variant="primary" onClick={state.onRetry}>
            Try again
          </Button>
        </div>
      </>
    );
  }

  const { frontOfHouse, backOfHouse, nextUp, today, updatedAt } = state;
  const nobodyOnDuty = frontOfHouse.length === 0 && backOfHouse.length === 0;

  return (
    <>
      <PageHeader title={nobodyOnDuty ? 'Off duty' : 'On duty'} dimmed={nobodyOnDuty}>
        <MonoLabel>{today}</MonoLabel>
        <MonoLabel>Updated {updatedAt}</MonoLabel>
      </PageHeader>
      {nobodyOnDuty ? (
        <OffDuty nextUp={nextUp} schedulePath={schedulePath} />
      ) : (
        <div className="flex flex-col gap-6">
          <AreaSection title="Front of house" rows={frontOfHouse} />
          <AreaSection title="Back of house" rows={backOfHouse} />
        </div>
      )}
    </>
  );
}

function OffDuty({ nextUp, schedulePath }: { nextUp: NextUpRow[]; schedulePath: string }) {
  return (
    <>
      <p className="mb-8 text-lg text-muted">No managers are working right now.</p>
      {nextUp.length > 0 && (
        <Section title="Next on duty">
          <ul>
            {nextUp.map((row) => (
              <li
                key={row.id}
                className="flex items-end justify-between gap-3 border-b border-line py-3.5"
              >
                <span className="flex min-w-0 flex-col gap-1">
                  <span className="truncate text-[22px] leading-tight font-medium tracking-tight">
                    {row.name}
                  </span>
                  <MonoLabel>{row.area}</MonoLabel>
                </span>
                <span className="flex shrink-0 flex-col items-end gap-1.5">
                  <span className="font-mono text-sm font-medium">{row.time}</span>
                  <MonoLabel>{row.day}</MonoLabel>
                </span>
              </li>
            ))}
          </ul>
        </Section>
      )}
      <div className="mt-auto flex flex-col pt-8">
        <ButtonRouteLink to={schedulePath}>See this week’s schedule</ButtonRouteLink>
      </div>
    </>
  );
}

function AreaSection({ title, rows }: { title: string; rows: HomeRow[] }) {
  return (
    <Section title={title} count={rows.length}>
      {rows.length > 0 ? <Rows rows={rows} /> : <EmptyRow>Nobody right now</EmptyRow>}
    </Section>
  );
}

function Rows({ rows }: { rows: HomeRow[] }) {
  return rows.map((row) => (
    <ManagerRow
      key={row.id}
      name={row.name}
      detail={row.detail}
      detailTone={row.detailTone}
      phone={row.phone}
    />
  ));
}

function EmptyRow({ children }: { children: ReactNode }) {
  return <p className="border-b border-line py-3.5 text-muted">{children}</p>;
}
