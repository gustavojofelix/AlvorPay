import {
  formatDateTime,
  formatDay,
  formatMoney,
  formatMoneyCompact,
  formatNumber,
  formatPercent,
} from './formatting';

/** Intl uses several kinds of no-break space, which vary with the ICU version. */
const plain = (text: string) => text.replace(/\s/g, ' ');

describe('formatting', () => {
  it('writes meticais the Mozambican way', () => {
    expect(plain(formatMoney({ amount: 123456750, currency: 'MZN' }, 'pt-MZ'))).toBe(
      '1 234 567,50 MZN',
    );
  });

  it('writes meticais in English', () => {
    expect(plain(formatMoney({ amount: 123456750, currency: 'MZN' }, 'en-GB'))).toBe(
      'MZN 1,234,567.50',
    );
  });

  it('keeps every centavo of a very large amount', () => {
    expect(plain(formatMoney({ amount: Number.MAX_SAFE_INTEGER, currency: 'MZN' }, 'en-GB'))).toBe(
      'MZN 90,071,992,547,409.91',
    );
  });

  it('respects currencies without decimals', () => {
    expect(plain(formatMoney({ amount: 1500, currency: 'JPY' }, 'en-GB'))).toBe('JPY 1,500');
  });

  it('shortens amounts for axes', () => {
    expect(plain(formatMoneyCompact({ amount: 120000000, currency: 'MZN' }, 'en-GB'))).toBe('1.2m');
  });

  it('formats numbers and percentages', () => {
    expect(plain(formatNumber(1284, 'pt-MZ'))).toBe('1 284');
    expect(plain(formatPercent(0.923, 'pt-MZ'))).toBe('92,3%');
  });

  it('shows instants in the requested time zone', () => {
    const text = formatDateTime('2026-01-15T22:30:00Z', 'en-GB', 'Africa/Maputo');
    expect(text).toContain('16');
    expect(text).toContain('00:30');
  });

  it('never moves a calendar day to another date', () => {
    expect(formatDay('2026-03-01', 'en-GB')).toMatch(/1/);
    expect(formatDay('2026-03-01', 'en-GB', 'long')).toMatch(/Sunday.*1 March 2026/);
  });
});
