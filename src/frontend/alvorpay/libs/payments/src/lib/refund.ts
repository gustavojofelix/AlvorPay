import { Money } from '@alvorpay/shared/models';

/** A refund has its own life, apart from the payment that it gives back. */
export const REFUND_STATUSES = ['PENDING', 'PROCESSING', 'SUCCEEDED', 'FAILED'] as const;
export type RefundStatus = (typeof REFUND_STATUSES)[number];

export interface Refund {
  readonly id: string;
  readonly paymentId: string;
  readonly amount: Money;
  readonly reason: string;
  readonly status: RefundStatus;
  readonly failureReason: string | null;
  readonly providerReference: string | null;
  readonly createdAt: string;
  readonly updatedAt: string;
}
