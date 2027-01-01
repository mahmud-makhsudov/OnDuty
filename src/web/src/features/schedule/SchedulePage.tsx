import { useState } from 'react';
import { useNavigate } from 'react-router';
import { NotFoundPage } from '../../NotFoundPage';
import { NotFoundError } from '../../lib/NotFoundError';
import { addDays, formatDate, formatWeek, formatWeekday } from '../../lib/dates';
import { homePath, schedulePath } from '../../lib/paths';
import { useSwipe } from '../../lib/useSwipe';
import type { AccountMenuProps } from '../auth/AccountMenu';
import { formatTime } from '../duty/formatTime';
import type { Area } from '../duty/types';
import { ScheduleScreen, type ScheduleRow, type ScheduleScreenState } from './ScheduleScreen';
import { firstHourOf, hourLabels, toShiftBar } from './shiftBar';
import type { ScheduledShift, WeekSchedule } from './types';
import { useWeekSchedule } from './useWeekSchedule';

type SchedulePageProps = {
  slug: string;
  week?: string;
  account?: AccountMenuProps;
};

export function SchedulePage({ slug, week, account }: SchedulePageProps) {
  const { data, error, refetch } = useWeekSchedule(slug, week);
  const [chosenDate, setChosenDate] = useState<string>();
  const navigate = useNavigate();

  const requestedWeek = week ?? data?.weekStart;
  const previousWeekPath = requestedWeek && schedulePath(slug, addDays(requestedWeek, -7));
  const nextWeekPath = requestedWeek && schedulePath(slug, addDays(requestedWeek, 7));

  useSwipe((direction) => {
    const path = direction === 'left' ? nextWeekPath : previousWeekPath;

    if (data && path) {
      void navigate(path);
    }
  });

  if (error instanceof NotFoundError) {
    return <NotFoundPage />;
  }

  let state: ScheduleScreenState = { status: 'loading' };

  if (data && previousWeekPath && nextWeekPath) {
    const dates = datesOf(data.weekStart);
    const selectedDate = pickDate(data, dates, chosenDate);

    state = {
      status: 'ready',
      title: titleOf(dates, data.today),
      weekLabel: formatWeek(data.weekStart),
      previousWeekPath,
      nextWeekPath,
      days: dates.map((date) => ({
        date,
        label: formatDate(date),
        weekday: formatWeekday(date),
        dayOfMonth: Number(date.slice(-2)),
        isToday: date === data.today,
        isSelected: date === selectedDate,
      })),
      onSelectDay: setChosenDate,
      ...shiftsOf(selectedDate, data),
    };
  } else if (error) {
    state = { status: 'error', onRetry: () => void refetch() };
  }

  return (
    <ScheduleScreen
      account={account}
      restaurantName={data?.restaurantName ?? 'OnDuty'}
      homePath={homePath(slug)}
      schedulePath={schedulePath(slug)}
      state={state}
    />
  );
}

function datesOf(weekStart: string): string[] {
  return [0, 1, 2, 3, 4, 5, 6].map((day) => addDays(weekStart, day));
}

function pickDate(schedule: WeekSchedule, dates: string[], chosenDate?: string): string {
  if (chosenDate && dates.includes(chosenDate)) {
    return chosenDate;
  }

  return dates.includes(schedule.today) ? schedule.today : schedule.weekStart;
}

function titleOf(dates: string[], today: string): string {
  if (dates.includes(today)) {
    return 'This week';
  }

  if (dates.includes(addDays(today, 7))) {
    return 'Next week';
  }

  return dates.includes(addDays(today, -7)) ? 'Last week' : 'Schedule';
}

function shiftsOf(date: string, { shifts }: WeekSchedule) {
  const firstHour = firstHourOf(shifts);
  const rowsOf = (area: Area) =>
    shifts
      .filter((shift) => shift.date === date && shift.area === area)
      .map((shift) => toRow(shift, firstHour));

  return {
    frontOfHouse: rowsOf('FrontOfHouse'),
    backOfHouse: rowsOf('BackOfHouse'),
    hourLabels: hourLabels(firstHour),
  };
}

function toRow(shift: ScheduledShift, firstHour: number): ScheduleRow {
  return {
    id: `${shift.managerName}-${shift.start}`,
    name: shift.managerName,
    time: `${formatTime(shift.start)} – ${formatTime(shift.end)}`,
    bar: toShiftBar(shift.start, shift.end, firstHour),
    isOpening: shift.isOpening,
    isClosing: shift.isClosing,
  };
}
