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

/**
 * Reads an amount that a person typed, such as "1 250,50" or "1250.50", as minor units.
 * Null when it is not one, or has more decimal places than the currency. Nothing is ever rounded.
 */
export function parseAmount(text: string, currency: string): number | null {
  const decimals = currencyDecimals(currency);
  const match = /^(\d{1,3}(?:[ \u00a0]\d{3})+|\d+)(?:[.,](\d+))?$/.exec(text.trim());
  const fraction = match?.[2] ?? '';
  if (!match || fraction.length > decimals) {
    return null;
  }
  const amount = Number(match[1].replace(/\D/g, '') + fraction.padEnd(decimals, '0'));
  return Number.isSafeInteger(amount) ? amount : null;
}
