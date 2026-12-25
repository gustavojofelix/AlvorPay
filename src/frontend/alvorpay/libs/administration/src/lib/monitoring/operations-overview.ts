import { PaymentStatus } from '@alvorpay/payments';

/** The figures at the top of the dashboard. The server must calculate them. */
export interface OperationsOverview {
  readonly activeMerchants: number;
  readonly suspendedMerchants: number;
  readonly openReviews: number;
  /** Webhooks that were given up after every attempt. */
  readonly deadWebhooks: number;
  /** Payments of every merchant created in the last days, by status. */
  readonly counts: Readonly<Record<PaymentStatus, number>>;
}

export const OVERVIEW_DAYS = 7;
