export type Area = 'FrontOfHouse' | 'BackOfHouse';

export type PublicShift = {
  managerName: string;
  area: Area;
  date: string;
  start: string;
  end: string;
};

export type OnDutyNow = {
  onDuty: PublicShift[];
  nextUp: PublicShift[];
};
