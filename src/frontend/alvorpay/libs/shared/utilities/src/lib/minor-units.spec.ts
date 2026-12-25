import { toDecimalString } from './minor-units';

describe('toDecimalString', () => {
  it.each([
    [0, '0.00'],
    [5, '0.05'],
    [15000, '150.00'],
    [-1250, '-12.50'],
  ])('writes %i centavos as %s', (amount, expected) => {
    expect(toDecimalString({ amount, currency: 'MZN' })).toBe(expected);
  });

  it.each([0.5, Number.NaN, Number.MAX_SAFE_INTEGER + 1])('refuses %d', (amount) => {
    expect(() => toDecimalString({ amount, currency: 'MZN' })).toThrow(RangeError);
  });
});
