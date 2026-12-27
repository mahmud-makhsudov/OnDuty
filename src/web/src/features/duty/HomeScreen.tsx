import type { ReactNode } from 'react';
import {
  AppShell,
  Button,
  DisplayHeading,
  ManagerRow,
  MonoLabel,
  Section,
  TopBar,
} from '../../components/ui';

export type HomeRow = {
  id: string;
  name: string;
  detail: string;
  detailTone?: 'normal' | 'warn';
};

export type HomeScreenState =
  | { status: 'loading' }
  | { status: 'error'; onRetry: () => void }
  | {
      status: 'ready';
      frontOfHouse: HomeRow[];
      backOfHouse: HomeRow[];
      nextUp: HomeRow[];
      updatedAt: string;
    };

type HomeScreenProps = {
  restaurantName: string;
  homePath: string;
  schedulePath: string;
  state: HomeScreenState;
};

export function HomeScreen({ restaurantName, homePath, schedulePath, state }: HomeScreenProps) {
  return (
    <AppShell
      topBar={
        <TopBar
          title={restaurantName}
          nav={[
            { label: 'Now', href: homePath, active: true },
            { label: 'Schedule', href: schedulePath },
          ]}
        />
      }
    >
      <DisplayHeading className="mt-2 mb-6">On duty</DisplayHeading>
      <HomeContent state={state} />
    </AppShell>
  );
}

function HomeContent({ state }: { state: HomeScreenState }) {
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
        <p>We couldn’t load who is on duty. Check your connection and try again.</p>
        <Button variant="primary" onClick={state.onRetry}>
          Try again
        </Button>
      </div>
    );
  }

  const { frontOfHouse, backOfHouse, nextUp, updatedAt } = state;
  const nobodyOnDuty = frontOfHouse.length === 0 && backOfHouse.length === 0;

  return (
    <div className="flex flex-1 flex-col gap-6">
      {nobodyOnDuty ? (
        <>
          <p className="text-lg">Nobody is on duty right now.</p>
          {nextUp.length > 0 && (
            <Section title="Next on duty">
              <Rows rows={nextUp} onDuty={false} />
            </Section>
          )}
        </>
      ) : (
        <>
          <AreaSection title="Front of house" rows={frontOfHouse} />
          <AreaSection title="Back of house" rows={backOfHouse} />
        </>
      )}
      <p className="mt-auto pt-4">
        <MonoLabel>Updated {updatedAt}</MonoLabel>
      </p>
    </div>
  );
}

function AreaSection({ title, rows }: { title: string; rows: HomeRow[] }) {
  return (
    <Section title={title} count={rows.length}>
      {rows.length > 0 ? <Rows rows={rows} onDuty /> : <EmptyRow>Nobody right now</EmptyRow>}
    </Section>
  );
}

function Rows({ rows, onDuty }: { rows: HomeRow[]; onDuty: boolean }) {
  return rows.map((row) => (
    <ManagerRow
      key={row.id}
      name={row.name}
      detail={row.detail}
      detailTone={row.detailTone}
      onDuty={onDuty}
    />
  ));
}

function EmptyRow({ children }: { children: ReactNode }) {
  return <p className="border-b border-line py-3.5 text-muted">{children}</p>;
}
