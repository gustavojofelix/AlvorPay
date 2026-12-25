import { Observable } from 'rxjs';
import { CursorPage } from '@alvorpay/shared/models';
import { Payment } from './payment';

export interface PaymentQuery {
  readonly merchantId: string;
  readonly limit: number;
  readonly cursor?: string;
  readonly merchantReference?: string;
}

/**
 * Reads the payments of one merchant, newest first.
 *
 * There is no HTTP version yet. `GET /api/v1/payments` accepts only the API key of an application,
 * and such a key must never reach a browser. See docs/frontend/backend-dependencies.md.
 */
export abstract class PaymentsGateway {
  abstract list(query: PaymentQuery): Observable<CursorPage<Payment>>;
}
