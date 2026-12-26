import { HomeScreen, type HomeRow, type HomeScreenState } from './HomeScreen';
import { formatTime } from './formatTime';
import type { OnDutyNow, PublicShift } from './types';
import { useOnDutyNow } from './useOnDutyNow';

type HomePageProps = {
  slug: string;
  restaurantName: string;
};

export function HomePage({ slug, restaurantName }: HomePageProps) {
  const { data, dataUpdatedAt, isError, refetch } = useOnDutyNow(slug);

  let state: HomeScreenState = { status: 'loading' };

  if (data) {
    state = readyState(data, dataUpdatedAt);
  } else if (isError) {
    state = { status: 'error', onRetry: () => void refetch() };
  }

  return <HomeScreen restaurantName={restaurantName} state={state} />;
}

function readyState({ onDuty, nextUp }: OnDutyNow, loadedAt: number): HomeScreenState {
  return {
    status: 'ready',
    frontOfHouse: onDuty.filter((shift) => shift.area === 'FrontOfHouse').map(toOnDutyRow),
    backOfHouse: onDuty.filter((shift) => shift.area === 'BackOfHouse').map(toOnDutyRow),
    nextUp: nextUp.map(toNextUpRow),
    updatedAt: new Date(loadedAt).toLocaleTimeString('en-US', {
      hour: 'numeric',
      minute: '2-digit',
    }),
  };
}

function toOnDutyRow(shift: PublicShift): HomeRow {
  return { id: rowId(shift), name: shift.managerName, detail: `Until ${formatTime(shift.end)}` };
}

function toNextUpRow(shift: PublicShift): HomeRow {
  return { id: rowId(shift), name: shift.managerName, detail: `From ${formatTime(shift.start)}` };
}

function rowId({ managerName, date, start }: PublicShift): string {
  return `${managerName}-${date}-${start}`;
}
