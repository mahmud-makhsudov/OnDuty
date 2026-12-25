import { afterEach, describe, expect, it, vi } from 'vitest';
import { getOnDutyNow } from './getOnDutyNow';
import type { OnDutyNow } from './types';

const answer: OnDutyNow = {
  onDuty: [
    {
      managerName: 'Maya Chen',
      area: 'FrontOfHouse',
      date: '2026-12-25',
      start: '09:00:00',
      end: '17:00:00',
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

  it('fails when the API answers with an error', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(
      Response.json({ status: 404, detail: 'The restaurant was not found.' }, { status: 404 }),
    );

    await expect(getOnDutyNow('nowhere')).rejects.toThrow();
  });
});
