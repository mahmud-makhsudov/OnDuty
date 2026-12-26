export type Area = 'FrontOfHouse' | 'BackOfHouse';

export type PublicShift = {
  managerName: string;
  area: Area;
  date: string;
  start: string;
  end: string;
};

export type OnDutyNow = {
  restaurantName: string;
  today: string;
  onDuty: PublicShift[];
  nextUp: PublicShift[];
};
