import { Money } from '@alvorpay/shared/models';
import { Payment } from './payment';

/** Whether the money of a payment has reached the merchant. It is separate from the payment status. */
export const SETTLEMENT_STATUSES = ['NOT_DUE', 'AWAITING', 'SETTLED'] as const;
export type SettlementStatus = (typeof SETTLEMENT_STATUSES)[number];

export interface PaymentDetails extends Payment {
  readonly description: string | null;
  readonly customerName: string | null;
  readonly customerEmail: string | null;
  readonly expiresAt: string | null;
  readonly settlementStatus: SettlementStatus;
  /** What was given back, or is on its way. */
  readonly refunded: Money;
  /** Someone asked the provider to stop the payment, which it may refuse. */
  readonly cancelRequestedAt: string | null;
}
