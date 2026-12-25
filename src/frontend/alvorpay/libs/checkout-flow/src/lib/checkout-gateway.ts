import { Observable } from 'rxjs';
import { PaymentMethod } from '@alvorpay/payments';
import { CheckoutSession } from './checkout-session';

export interface PaymentRequest {
  readonly method: PaymentMethod;
  /** With the country code and no plus sign, as the payments API expects it. */
  readonly customerPhoneNumber: string;
}

/**
 * The backend has no checkout sessions yet. docs/frontend/backend-dependencies.md lists what they
 * must guarantee. The payments API cannot be used here, because its key must not reach a browser.
 */
export abstract class CheckoutGateway {
  abstract session(sessionId: string): Observable<CheckoutSession>;

  /** Answers when the payment is recorded, which says nothing about its result. */
  abstract pay(
    sessionId: string,
    request: PaymentRequest,
    idempotencyKey: string,
  ): Observable<CheckoutSession>;
}
