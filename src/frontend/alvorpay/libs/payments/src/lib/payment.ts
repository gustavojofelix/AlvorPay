import { Money } from '@alvorpay/shared/models';

/** See docs/architecture/payment-lifecycle.md for the meaning of each status. */
export const PAYMENT_STATUSES = [
  'CREATED',
  'PENDING',
  'PROCESSING',
  'SUCCEEDED',
  'FAILED',
  'EXPIRED',
  'CANCELLED',
] as const;
export type PaymentStatus = (typeof PAYMENT_STATUSES)[number];

export const PAYMENT_METHODS = ['MPESA', 'EMOLA', 'VISA', 'MASTERCARD'] as const;
export type PaymentMethod = (typeof PAYMENT_METHODS)[number];

/** Statuses that can still change. The customer may already have been charged. */
export const OPEN_STATUSES: readonly PaymentStatus[] = ['CREATED', 'PENDING', 'PROCESSING'];

export interface Payment {
  readonly id: string;
  readonly merchantReference: string;
  readonly amount: Money;
  readonly method: PaymentMethod;
  readonly status: PaymentStatus;
  readonly failureReason: string | null;
  readonly providerReference: string | null;
  /** The API masks all but the last three digits. */
  readonly customerPhoneNumber: string;
  readonly createdAt: string;
  readonly updatedAt: string;
}
