import { Money } from '@alvorpay/shared/models';
import { toDecimalString } from './minor-units';

/** Shows the ISO code instead of a symbol, because "MT" and "MTn" are both in use for the metical. */
export function formatMoney(money: Money, locale: string): string {
  return new Intl.NumberFormat(locale, {
    style: 'currency',
    currency: money.currency,
    currencyDisplay: 'code',
    useGrouping: 'always',
  }).format(toDecimalString(money));
}

/** A rounded amount for chart axes only, such as "120 mil". Never use it for a balance or a total. */
export function formatMoneyCompact(money: Money, locale: string): string {
  return new Intl.NumberFormat(locale, { notation: 'compact', maximumFractionDigits: 1 }).format(
    toDecimalString(money),
  );
}

export function formatNumber(value: number, locale: string): string {
  return new Intl.NumberFormat(locale, { useGrouping: 'always' }).format(value);
}

/** @param ratio 0.923 for 92.3%. */
export function formatPercent(ratio: number, locale: string): string {
  return new Intl.NumberFormat(locale, { style: 'percent', maximumFractionDigits: 1 }).format(
    ratio,
  );
}

export function formatDateTime(instant: string, locale: string, timeZone: string): string {
  return new Intl.DateTimeFormat(locale, {
    day: '2-digit',
    month: 'short',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
    timeZone,
  }).format(new Date(instant));
}

/** @param day A calendar day as `YYYY-MM-DD`. It belongs to no time zone. */
export function formatDay(day: string, locale: string, style: 'short' | 'long' = 'short'): string {
  return new Intl.DateTimeFormat(locale, {
    day: 'numeric',
    month: style === 'short' ? 'short' : 'long',
    ...(style === 'long' ? { year: 'numeric', weekday: 'long' } : {}),
    timeZone: 'UTC',
  }).format(new Date(`${day}T00:00:00Z`));
}
