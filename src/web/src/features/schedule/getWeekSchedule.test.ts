import { afterEach, describe, expect, it, vi } from 'vitest';
import { NotFoundError } from '../../lib/NotFoundError';
import { getWeekSchedule } from './getWeekSchedule';
import type { WeekSchedule } from './types';

const answer: WeekSchedule = {
  restaurantName: 'Demo Kitchen',
  today: '2026-12-26',
  weekStart: '2026-12-21',
  shifts: [],
};

describe('getWeekSchedule', () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('leaves the week out when none is given', async () => {
    const fetchSpy = vi.spyOn(globalThis, 'fetch').mockResolvedValue(Response.json(answer));

    await expect(getWeekSchedule('demo-kitchen')).resolves.toEqual(answer);

    expect(fetchSpy.mock.calls[0]?.[0]).toBe('/api/restaurants/demo-kitchen/schedule');
  });

  it('asks for the given week', async () => {
    const fetchSpy = vi.spyOn(globalThis, 'fetch').mockResolvedValue(Response.json(answer));

    await getWeekSchedule('demo-kitchen', '2026-12-28');

    expect(fetchSpy.mock.calls[0]?.[0]).toBe(
      '/api/restaurants/demo-kitchen/schedule?week=2026-12-28',
    );
  });

  it('reports a restaurant that does not exist', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(Response.json({}, { status: 404 }));

    await expect(getWeekSchedule('nowhere')).rejects.toThrow(NotFoundError);
  });

  it('fails when the server has a problem', async () => {
    vi.spyOn(globalThis, 'fetch').mockResolvedValue(Response.json({}, { status: 500 }));

    await expect(getWeekSchedule('demo-kitchen')).rejects.toThrow('500');
  });
});
