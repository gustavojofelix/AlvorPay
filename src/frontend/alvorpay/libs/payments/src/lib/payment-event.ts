import { PaymentStatus } from './payment';

/** One change of the status of a payment. */
export interface PaymentEvent {
  readonly status: PaymentStatus;
  /** What caused it, such as `CALLBACK`. The API can add causes. */
  readonly source: string;
  readonly reason: string | null;
  readonly occurredAt: string;
}
