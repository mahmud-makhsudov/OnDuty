import { HomeScreen, type HomeRow, type HomeScreenState, type NextUpRow } from './HomeScreen';
import { NotFoundPage } from '../../NotFoundPage';
import { NotFoundError } from '../../lib/NotFoundError';
import { formatDate } from '../../lib/dates';
import { homePath, schedulePath } from '../../lib/paths';
import type { AccountMenuProps } from '../auth/AccountMenu';
import { formatDay } from './formatDay';
import { formatTime } from './formatTime';
import type { OnDutyManager, OnDutyNow, Shift } from './types';
import { useOnDutyNow } from './useOnDutyNow';

type HomePageProps = {
  slug: string;
  account?: AccountMenuProps;
};

export function HomePage({ slug, account }: HomePageProps) {
  const { data, dataUpdatedAt, error, refetch } = useOnDutyNow(slug);

  if (error instanceof NotFoundError) {
    return <NotFoundPage />;
  }

  let state: HomeScreenState = { status: 'loading' };

  if (data) {
    state = readyState(data, dataUpdatedAt);
  } else if (error) {
    state = { status: 'error', onRetry: () => void refetch() };
  }

  return (
    <HomeScreen
      account={account}
      restaurantName={data?.restaurantName ?? 'OnDuty'}
      homePath={homePath(slug)}
      schedulePath={schedulePath(slug)}
      state={state}
    />
  );
}

function readyState({ today, onDuty, nextUp }: OnDutyNow, loadedAt: number): HomeScreenState {
  return {
    status: 'ready',
    frontOfHouse: onDuty.filter((shift) => shift.area === 'FrontOfHouse').map(toOnDutyRow),
    backOfHouse: onDuty.filter((shift) => shift.area === 'BackOfHouse').map(toOnDutyRow),
    nextUp: nextUp.map((shift) => toNextUpRow(shift, today)),
    today: formatDate(today),
    updatedAt: new Date(loadedAt).toLocaleTimeString('en-US', {
      hour: 'numeric',
      minute: '2-digit',
    }),
  };
}

function toOnDutyRow(manager: OnDutyManager): HomeRow {
  const row = {
    id: rowId(manager),
    name: manager.managerName,
    phone: manager.phoneNumber ?? undefined,
  };
  const endTime = formatTime(manager.end);

  if (manager.handover === null) {
    return { ...row, detail: `Until ${endTime}` };
  }

  const { takingOver } = manager.handover;
  const successors = takingOver.length > 0 ? ` → ${takingOver.join(', ')}` : '';

  return { ...row, detail: `Leaves ${endTime}${successors}`, detailTone: 'warn' };
}

function toNextUpRow(shift: Shift, today: string): NextUpRow {
  return {
    id: rowId(shift),
    name: shift.managerName,
    area: shift.area === 'FrontOfHouse' ? 'Front of house' : 'Back of house',
    day: formatDay(shift.date, today),
    time: formatTime(shift.start),
  };
}

function rowId({ managerName, date, start }: Shift): string {
  return `${managerName}-${date}-${start}`;
}
