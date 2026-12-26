import { Payment, PaymentDetails, PaymentEvent, Refund } from '@alvorpay/payments';
import { PaymentReview } from './payment-review';

/** A payment as staff see it, with the merchant it belongs to. */
export interface MonitoredPayment extends Payment {
  readonly merchantId: string;
  readonly merchantName: string;
}

export interface MonitoredPaymentDetails extends PaymentDetails {
  readonly merchantId: string;
  readonly merchantName: string;
  /** The code of the provider that handles it. */
  readonly provider: string;
  /** Oldest first. Usually none. */
  readonly reviews: readonly PaymentReview[];
  /** Oldest first. */
  readonly events: readonly PaymentEvent[];
  readonly refunds: readonly Refund[];
}

export interface OpenReview extends PaymentReview {
  readonly payment: MonitoredPayment;
}
