export type UserRole = 'Staff' | 'Admin' | 'SuperAdmin';

export type Credentials = {
  email: string;
  password: string;
};

export type SignInState = {
  requestedPage: string;
};

export type CurrentUser = {
  displayName: string;
  role: UserRole;
  restaurantSlug: string | null;
};
