export type Area = 'FrontOfHouse' | 'BackOfHouse';

/** One published shift as anonymous visitors see it: names and schedules only. */
export type PublicShift = {
  managerName: string;
  area: Area;
  /** The restaurant's local date, e.g. "2026-12-25". */
  date: string;
  /** Local time, e.g. "09:00:00". */
  start: string;
  end: string;
};

export type OnDutyNow = {
  onDuty: PublicShift[];
  nextUp: PublicShift[];
};
