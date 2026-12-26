import type { PublicShift } from '../duty/types';

export type ScheduledShift = PublicShift & {
  isOpening: boolean;
  isClosing: boolean;
};

export type WeekSchedule = {
  restaurantName: string;
  today: string;
  weekStart: string;
  shifts: ScheduledShift[];
};
