import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { getWeekSchedule } from './getWeekSchedule';

export function useWeekSchedule(slug: string, week?: string) {
  return useQuery({
    queryKey: ['week-schedule', slug, week],
    queryFn: () => getWeekSchedule(slug, week),
    placeholderData: keepPreviousData,
  });
}
