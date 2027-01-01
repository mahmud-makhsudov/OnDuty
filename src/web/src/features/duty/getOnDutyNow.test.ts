import { afterEach, describe, expect, it, vi } from 'vitest';
import { NotFoundError } from '../../lib/NotFoundError';
import { getOnDutyNow } from './getOnDutyNow';
import type { OnDutyNow } from './types';

const answer: OnDutyNow = {
  restaurantName: 'Demo Kitchen',
  today: '2026-12-25',
  onDuty: [
    {
      managerName: 'Maya Chen',
      area: 'FrontOfHouse',
      date: '2026-12-25',
      start: '09:00:00',
      end: '17:00:00',
      phoneNumber: '+14165550101',
      handover: null,
    },
  ],
  nextUp: [],
};

describe('getOnDutyNow', () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('asks the API for the given restaurant', async () => {
    const fetchSpy = vi.spyOn(globalThis, 'fetch').mockResolvedValue(Response.json(answer));

    await getOnDutyNow('demo-kitchen');

    expect(fetchSpy.mock.calls[0]?.[0]).toBe('/api/restaurants/demo-kitchen/on-duty');
  });

  it('returns who is on duty and who is next', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(Response.json(answer));

    await expect(getOnDutyNow('demo-kitchen')).resolves.toEqual(answer);
  });

  it('fails when the server has a problem', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(Response.json({}, { status: 500 }));

    await expect(getOnDutyNow('demo-kitchen')).rejects.toThrow('500');
  });

  it('reports a restaurant that does not exist', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(
      Response.json({ status: 404, detail: 'The restaurant was not found.' }, { status: 404 }),
    );

    await expect(getOnDutyNow('nowhere')).rejects.toThrow(NotFoundError);
  });
});
