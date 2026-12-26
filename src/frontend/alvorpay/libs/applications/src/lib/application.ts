import { PaymentMethod } from '@alvorpay/payments';

export const APPLICATION_STATUSES = ['ACTIVE', 'DISABLED'] as const;
export type ApplicationStatus = (typeof APPLICATION_STATUSES)[number];

/** A system of a merchant that uses the API. It has its own keys, payments and webhook. */
export interface Application {
  readonly id: string;
  readonly merchantId: string;
  readonly name: string;
  readonly description: string | null;
  readonly status: ApplicationStatus;
  /** The only methods it may use. Empty allows every method of the merchant. */
  readonly paymentMethods: readonly PaymentMethod[];
  readonly activeKeys: number;
  readonly createdAt: string;
}
