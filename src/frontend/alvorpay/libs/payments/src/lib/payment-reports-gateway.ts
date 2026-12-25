import { Observable } from 'rxjs';
import { DateRange } from '@alvorpay/shared/models';
import { PaymentSummary } from './payment-summary';

/**
 * Totals for dashboards. The server must calculate them, because a browser would need every payment.
 * No such endpoint exists yet. See docs/frontend/backend-dependencies.md.
 */
export abstract class PaymentReportsGateway {
  abstract summarise(merchantId: string, range: DateRange): Observable<PaymentSummary>;
}
