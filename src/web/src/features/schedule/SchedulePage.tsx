import { NotFoundPage } from '../../NotFoundPage';
import { NotFoundError } from '../../lib/NotFoundError';
import { addDays, formatDate, formatWeek } from '../../lib/dates';
import { homePath, schedulePath } from '../../lib/paths';
import { formatTime } from '../duty/formatTime';
import type { Area } from '../duty/types';
import {
  ScheduleScreen,
  type ScheduleDay,
  type ScheduleRow,
  type ScheduleScreenState,
} from './ScheduleScreen';
import type { ScheduledShift, WeekSchedule } from './types';
import { useWeekSchedule } from './useWeekSchedule';

type SchedulePageProps = {
  slug: string;
  week?: string;
};

export function SchedulePage({ slug, week }: SchedulePageProps) {
  const { data, error, refetch } = useWeekSchedule(slug, week);

  if (error instanceof NotFoundError) {
    return <NotFoundPage />;
  }

  let state: ScheduleScreenState = { status: 'loading' };

  if (data) {
    state = readyState(data, slug);
  } else if (error) {
    state = { status: 'error', onRetry: () => void refetch() };
  }

  return (
    <ScheduleScreen
      restaurantName={data?.restaurantName ?? 'OnDuty'}
      homePath={homePath(slug)}
      schedulePath={schedulePath(slug)}
      state={state}
    />
  );
}

function readyState(schedule: WeekSchedule, slug: string): ScheduleScreenState {
  const { weekStart } = schedule;
  const dates = [0, 1, 2, 3, 4, 5, 6].map((day) => addDays(weekStart, day));

  return {
    status: 'ready',
    weekLabel: formatWeek(weekStart),
    previousWeekPath: schedulePath(slug, addDays(weekStart, -7)),
    nextWeekPath: schedulePath(slug, addDays(weekStart, 7)),
    days: dates.map((date) => toDay(date, schedule)),
  };
}

function toDay(date: string, { today, shifts }: WeekSchedule): ScheduleDay {
  const rowsOf = (area: Area) =>
    shifts.filter((shift) => shift.date === date && shift.area === area).map(toRow);

  return {
    id: date,
    label: formatDate(date),
    isToday: date === today,
    frontOfHouse: rowsOf('FrontOfHouse'),
    backOfHouse: rowsOf('BackOfHouse'),
  };
}

function toRow({ managerName, start, end, isOpening, isClosing }: ScheduledShift): ScheduleRow {
  return {
    id: `${managerName}-${start}`,
    name: managerName,
    time: `${formatTime(start)} – ${formatTime(end)}`,
    isOpening,
    isClosing,
  };
}
