import { Observable } from 'rxjs';
import { CursorPage } from '@alvorpay/shared/models';
import { Payment, PaymentMethod, PaymentStatus } from './payment';
import { PaymentDetails } from './payment-details';
import { PaymentEvent } from './payment-event';
import { Refund, RefundStatus } from './refund';

export interface PaymentQuery {
  readonly merchantId: string;
  readonly limit: number;
  readonly cursor?: string;
  readonly applicationId?: string;
  /** The whole reference. The API has no partial search. */
  readonly merchantReference?: string;
  readonly status?: PaymentStatus;
  readonly method?: PaymentMethod;
  /** Whole days in the merchant's time zone, both included. */
  readonly from?: string;
  readonly to?: string;
}

export interface RefundQuery {
  readonly merchantId: string;
  readonly limit: number;
  readonly cursor?: string;
  readonly status?: RefundStatus;
}

export interface RefundRequest {
  /** In minor units. Left out for everything that has not been given back yet. */
  readonly amount?: number;
  readonly reason: string;
}

/** The payments and refunds of one merchant. Lists start with the newest. */
export abstract class PaymentsGateway {
  /** Fails with `not-found` for a payment of another merchant too. */
  abstract get(merchantId: string, id: string): Observable<PaymentDetails>;
  abstract list(query: PaymentQuery): Observable<CursorPage<Payment>>;
  /** Oldest first. */
  abstract events(merchantId: string, id: string): Observable<readonly PaymentEvent[]>;
  /** Asks to stop a payment that has not finished. The answer may still show it as open. */
  abstract cancel(merchantId: string, id: string): Observable<PaymentDetails>;
  abstract refundsOf(merchantId: string, paymentId: string): Observable<readonly Refund[]>;
  abstract refunds(query: RefundQuery): Observable<CursorPage<Refund>>;
  /** Answers when the refund is recorded, which says nothing about its result. */
  abstract refund(
    merchantId: string,
    paymentId: string,
    request: RefundRequest,
    idempotencyKey: string,
  ): Observable<Refund>;
}
