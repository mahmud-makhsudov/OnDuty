import type { Shift } from '../duty/types';

export type ScheduledShift = Shift & {
  isOpening: boolean;
  isClosing: boolean;
};

export type WeekSchedule = {
  restaurantName: string;
  today: string;
  weekStart: string;
  shifts: ScheduledShift[];
};
