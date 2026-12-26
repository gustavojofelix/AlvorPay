import { toDecimalString, parseAmount } from './minor-units';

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

describe('parseAmount', () => {
  it.each([
    ['150', 15_000],
    ['150,5', 15_050],
    ['1 250.05', 125_005],
    ['0,01', 1],
    ['90071992547409,91', 9_007_199_254_740_991],
  ])('reads %s', (text, amount) => expect(parseAmount(text, 'MZN')).toBe(amount));

  it.each(['', '-5', '1,005', '1.250,50', '12 50', '1e3', 'abc', '90071992547409,92'])(
    'refuses %s',
    (text) => expect(parseAmount(text, 'MZN')).toBeNull(),
  );
});
