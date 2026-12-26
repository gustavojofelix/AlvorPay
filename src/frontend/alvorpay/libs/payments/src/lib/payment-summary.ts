import { DateRange, Money } from '@alvorpay/shared/models';
import { PaymentMethod, PaymentStatus } from './payment';

export interface DailyVolume {
  /** A day in the merchant's time zone, as `YYYY-MM-DD`. */
  readonly day: string;
  readonly collected: Money;
  readonly succeeded: number;
}

export interface MethodVolume {
  readonly method: PaymentMethod;
  readonly collected: Money;
  readonly succeeded: number;
}

/** The figures of one merchant over a range of days. "Collected" counts SUCCEEDED payments only. */
export interface PaymentSummary {
  readonly merchantId: string;
  readonly range: DateRange;
  readonly collected: Money;
  /** The same figure for the range just before, to compare with. */
  readonly previouslyCollected: Money;
  /** Given back during the range, whenever the payment was made. */
  readonly refunded: Money;
  readonly counts: Readonly<Record<PaymentStatus, number>>;
  readonly daily: readonly DailyVolume[];
  readonly methods: readonly MethodVolume[];
}

/** Enough of a summary to count payments. */
export type PaymentCounts = Pick<PaymentSummary, 'counts'>;

export function countPayments(
  summary: PaymentCounts,
  statuses: readonly PaymentStatus[] = Object.keys(summary.counts) as PaymentStatus[],
): number {
  return statuses.reduce((total, status) => total + summary.counts[status], 0);
}

/**
 * The share of finished payments that succeeded, or null if none has finished.
 * Payments still in progress are left out, because their outcome is unknown.
 */
export function successRate(summary: PaymentCounts): number | null {
  const finished = countPayments(summary, ['SUCCEEDED', 'FAILED', 'EXPIRED', 'CANCELLED']);
  return finished === 0 ? null : summary.counts.SUCCEEDED / finished;
}
