export type Area = 'FrontOfHouse' | 'BackOfHouse';

export type Shift = {
  managerName: string;
  area: Area;
  date: string;
  start: string;
  end: string;
};

export type OnDutyManager = Shift & {
  phoneNumber: string | null;
  handover: { takingOver: string[] } | null;
};

export type OnDutyNow = {
  restaurantName: string;
  today: string;
  onDuty: OnDutyManager[];
  nextUp: Shift[];
};
