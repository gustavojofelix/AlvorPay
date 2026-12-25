import { Observable } from 'rxjs';
import { Payment } from '@alvorpay/payments';
import { CursorPage } from '@alvorpay/shared/models';
import { ApiExchange } from './api-exchange';

/** The values as typed, valid or not, because seeing an error is part of testing. */
export interface PaymentDraft {
  readonly merchantReference: string;
  /** In minor units. */
  readonly amount: number;
  readonly currency: string;
  readonly method: string;
  readonly customerPhoneNumber: string;
}

export interface SandboxPaymentQuery {
  readonly applicationId: string;
  readonly limit: number;
  readonly cursor?: string;
}

/**
 * Sends test requests for an application of the signed-in user.
 *
 * It cannot call `/api/v1/payments` itself, because that needs an API key, and a key must never
 * reach a browser. The backend has to offer this, in the sandbox environment only.
 * See docs/frontend/backend-dependencies.md.
 */
export abstract class SandboxGateway {
  /** An answer such as 400 is a result here, not an error. */
  abstract createPayment(
    applicationId: string,
    draft: PaymentDraft,
    idempotencyKey: string,
  ): Observable<ApiExchange>;
  abstract readPayment(applicationId: string, paymentId: string): Observable<ApiExchange>;
  /** Newest first. */
  abstract payments(query: SandboxPaymentQuery): Observable<CursorPage<Payment>>;
}
