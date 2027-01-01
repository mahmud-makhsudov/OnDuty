import { describe, expect, it } from 'vitest';
import { pageAfterSignIn } from './pageAfterSignIn';
import type { CurrentUser } from './types';

const staff: CurrentUser = {
  displayName: 'Alex Rivera',
  role: 'Staff',
  restaurantSlug: 'demo-kitchen',
};
const superAdmin: CurrentUser = {
  displayName: 'Robin Blake',
  role: 'SuperAdmin',
  restaurantSlug: null,
};

describe('pageAfterSignIn', () => {
  it('is the start page when no page was asked for', () => {
    expect(pageAfterSignIn(staff)).toBe('/r/demo-kitchen');
    expect(pageAfterSignIn(superAdmin)).toBe('/restaurants');
  });

  it.each(['/r/demo-kitchen', '/r/demo-kitchen/schedule?week=2027-01-04'])(
    'is the page of their own restaurant that staff asked for (%s)',
    (page) => {
      expect(pageAfterSignIn(staff, page)).toBe(page);
    },
  );

  it.each(['/r/other-kitchen', '/r/demo-kitchen-2/schedule', '/restaurants'])(
    'is their own restaurant when staff asked for a page that is closed to them (%s)',
    (page) => {
      expect(pageAfterSignIn(staff, page)).toBe('/r/demo-kitchen');
    },
  );

  it('is any page that a SuperAdmin asked for', () => {
    expect(pageAfterSignIn(superAdmin, '/r/other-kitchen')).toBe('/r/other-kitchen');
  });
});
