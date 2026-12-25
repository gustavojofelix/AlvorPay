import { Observable } from 'rxjs';
import { CursorPage } from '@alvorpay/shared/models';
import { Payment } from './payment';

export interface PaymentQuery {
  readonly merchantId: string;
  readonly limit: number;
  readonly cursor?: string;
  /** The whole reference. The API has no partial search. */
  readonly merchantReference?: string;
}

/**
 * Reads the payments of one merchant. Lists start with the newest.
 *
 * There is no HTTP version yet. The endpoints under `/api/v1/payments` accept only the API key of an
 * application, and such a key must never reach a browser. See docs/frontend/backend-dependencies.md.
 */
export abstract class PaymentsGateway {
  /** Fails with `not-found` for a payment of another merchant too. */
  abstract get(merchantId: string, id: string): Observable<Payment>;
  abstract list(query: PaymentQuery): Observable<CursorPage<Payment>>;
}
