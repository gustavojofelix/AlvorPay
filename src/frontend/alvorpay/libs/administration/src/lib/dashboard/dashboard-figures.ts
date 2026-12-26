import { PaymentMethod, PaymentStatus } from '@alvorpay/payments';
import { Money } from '@alvorpay/shared/models';

/** Where the payments of one method go, and what became of the recent ones. */
export interface MethodRoute {
  readonly method: PaymentMethod;
  /** Null when no provider handles the method, so payments with it are refused. */
  readonly provider: string | null;
  /** Whether AlvorPay can ask the provider for the result of a payment. */
  readonly statusQuery: boolean;
  readonly succeeded: number;
  readonly failed: number;
  /** No final result yet. */
  readonly open: number;
}

export interface PaymentFigures {
  /** How many days the figures cover, today included. */
  readonly days: number;
  readonly counts: Readonly<Record<PaymentStatus, number>>;
  /** The payments of these days that succeeded, before refunds. */
  readonly collected: Money;
  readonly refunded: Money;
  /** All of them, whatever their age. */
  readonly openReviews: number;
  readonly openRefunds: number;
  /** One for every payment method. */
  readonly methods: readonly MethodRoute[];
}

export interface MerchantFigures {
  readonly active: number;
  readonly suspended: number;
  readonly awaitingVerification: number;
}

export interface ReconciliationFigures {
  readonly openDiscrepancies: number;
  /** Days whose latest reconciliation failed. */
  readonly failedDays: number;
  readonly lastCompletedAt: string | null;
}

export interface WebhookFigures {
  readonly activeWebhooks: number;
  readonly pendingDeliveries: number;
  readonly deadDeliveries: number;
  /** How late the oldest attempt is. Above zero for long means that sending has stopped. */
  readonly mostOverdueSeconds: number;
}

export interface BillingFigures {
  readonly activeSubscriptions: number;
  readonly drafts: number;
  readonly unpaid: number;
  readonly overdue: number;
  readonly unpaidTotal: Money;
}
