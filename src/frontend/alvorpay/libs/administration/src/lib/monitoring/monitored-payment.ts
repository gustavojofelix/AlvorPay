import { Payment } from '@alvorpay/payments';
import { PaymentReview } from './payment-review';

/** A payment as staff see it, with the merchant it belongs to. */
export interface MonitoredPayment extends Payment {
  readonly merchantId: string;
  readonly merchantName: string;
}

export interface MonitoredPaymentDetails extends MonitoredPayment {
  /** Oldest first. Usually none. */
  readonly reviews: readonly PaymentReview[];
}

export interface OpenReview extends PaymentReview {
  readonly payment: MonitoredPayment;
}
