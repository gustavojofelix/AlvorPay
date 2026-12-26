import { MerchantSummary } from '../merchants/merchant';

/** What a merchant can be told about. */
export const WEBHOOK_EVENTS = [
  'payment.created',
  'payment.pending',
  'payment.processing',
  'payment.succeeded',
  'payment.failed',
  'payment.expired',
  'payment.cancelled',
  'refund.created',
  'refund.processing',
  'refund.succeeded',
  'refund.failed',
] as const;

export const DELIVERY_STATUSES = ['PENDING', 'DELIVERED', 'DEAD', 'CANCELLED'] as const;
export type DeliveryStatus = (typeof DELIVERY_STATUSES)[number];

/** One event for one address, sent until the merchant accepts it or the attempts run out. */
export interface MonitoredDelivery {
  readonly id: string;
  readonly merchant: MerchantSummary;
  readonly webhookId: string;
  readonly eventId: string;
  /** Such as `payment.succeeded`. The API can add types. */
  readonly eventType: string;
  readonly paymentId: string;
  readonly refundId: string | null;
  readonly status: DeliveryStatus;
  /** Since the delivery was created, or last sent again by a person. */
  readonly attemptCount: number;
  readonly createdAt: string;
  readonly nextAttemptAt: string | null;
  readonly finishedAt: string | null;
}

export interface DeliveryAttempt {
  readonly id: string;
  readonly startedAt: string;
  /** Null when AlvorPay stopped before it saw the result. */
  readonly durationMilliseconds: number | null;
  readonly responseStatus: number | null;
  /** The beginning of an unsuccessful answer. */
  readonly responseBody: string | null;
  /** Why no answer arrived, such as `TIMEOUT`. */
  readonly error: string | null;
}

export interface MonitoredDeliveryDetails extends MonitoredDelivery {
  readonly url: string;
  /** The exact text that is signed and sent. */
  readonly payload: string;
  /** Oldest first. */
  readonly attempts: readonly DeliveryAttempt[];
}
