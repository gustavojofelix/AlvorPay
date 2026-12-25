import { addDays, countDays, dayInZone, daysIn, lastDays, previousRange } from './dates';

describe('dates', () => {
  it('uses the calendar day of the time zone', () => {
    const instant = new Date('2026-01-15T22:30:00Z');
    expect(dayInZone(instant, 'Africa/Maputo')).toBe('2026-01-16');
    expect(dayInZone(instant, 'UTC')).toBe('2026-01-15');
  });

  it('crosses months and years', () => {
    expect(addDays('2026-12-31', 1)).toBe('2027-01-01');
    expect(addDays('2028-03-01', -1)).toBe('2028-02-29');
  });

  it('counts both ends of a range', () => {
    const week = lastDays(7, '2026-01-07');
    expect(week).toEqual({ from: '2026-01-01', to: '2026-01-07' });
    expect(countDays(week)).toBe(7);
    expect(daysIn(week)).toHaveLength(7);
  });

  it('finds the range just before', () => {
    expect(previousRange({ from: '2026-01-08', to: '2026-01-14' })).toEqual({
      from: '2026-01-01',
      to: '2026-01-07',
    });
  });
});
