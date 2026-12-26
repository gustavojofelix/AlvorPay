/** The value of a secret is never here. It is shown once, when it is created. */
export interface WebhookSecret {
  readonly id: string;
  readonly createdAt: string;
}

export const WEBHOOK_STATUSES = ['ACTIVE', 'PAUSED'] as const;
export type WebhookStatus = (typeof WEBHOOK_STATUSES)[number];

/** What an application can be told about. */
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

/** Where an application receives its webhooks. It has at most one. */
export interface WebhookEndpoint {
  readonly id: string;
  readonly url: string;
  /** Events wait while it is paused, and are sent when it is active again. */
  readonly status: WebhookStatus;
  readonly events: readonly string[];
  readonly createdAt: string;
  /** The active ones: one, or two while a secret is being replaced. */
  readonly secrets: readonly WebhookSecret[];
}

export const MAX_ACTIVE_SECRETS = 2;

export const DELIVERY_STATUSES = ['PENDING', 'DELIVERED', 'DEAD', 'CANCELLED'] as const;
export type DeliveryStatus = (typeof DELIVERY_STATUSES)[number];

/** One event for one address, sent until the merchant accepts it or the attempts run out. */
export interface WebhookDelivery {
  readonly id: string;
  /** Such as `payment.succeeded`. The API can add types. */
  readonly eventType: string;
  readonly paymentId: string;
  readonly status: DeliveryStatus;
  /** Since the delivery was created, or last sent again by a person. */
  readonly attemptCount: number;
  readonly createdAt: string;
  readonly nextAttemptAt: string | null;
}

export interface WebhookAttempt {
  readonly id: string;
  readonly startedAt: string;
  /** Null when AlvorPay stopped before it saw the result. */
  readonly durationMilliseconds: number | null;
  readonly responseStatus: number | null;
  /** The first 500 bytes of an unsuccessful answer. */
  readonly responseBody: string | null;
  /** Why no answer arrived, such as `TIMEOUT`. */
  readonly error: string | null;
}

export interface WebhookDeliveryDetails extends WebhookDelivery {
  readonly eventId: string;
  readonly url: string;
  /** The exact text that is signed and sent. */
  readonly payload: string;
  /** Oldest first. */
  readonly attempts: readonly WebhookAttempt[];
}
