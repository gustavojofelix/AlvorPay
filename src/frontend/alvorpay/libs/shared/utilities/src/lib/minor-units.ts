import { Money } from '@alvorpay/shared/models';

/** Decimal places of a currency. MZN has two. */
export function currencyDecimals(currency: string): number {
  return (
    new Intl.NumberFormat('en', { style: 'currency', currency }).resolvedOptions()
      .maximumFractionDigits ?? 2
  );
}

/**
 * Writes minor units as an exact decimal, such as 15005 as "150.05".
 * It works on digits, because dividing would bring in floating-point amounts.
 */
export function toDecimalString({ amount, currency }: Money): `${number}` {
  if (!Number.isSafeInteger(amount)) {
    throw new RangeError('An amount must be a whole number of minor units.');
  }
  const decimals = currencyDecimals(currency);
  const digits = Math.abs(amount)
    .toString()
    .padStart(decimals + 1, '0');
  const whole = digits.slice(0, digits.length - decimals);
  const fraction = decimals > 0 ? `.${digits.slice(-decimals)}` : '';
  return `${amount < 0 ? '-' : ''}${whole}${fraction}` as `${number}`;
}
