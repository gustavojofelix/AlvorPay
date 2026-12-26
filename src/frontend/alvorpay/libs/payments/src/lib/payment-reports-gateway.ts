import { Observable } from 'rxjs';
import { DateRange } from '@alvorpay/shared/models';
import { PaymentSummary } from './payment-summary';

/** Totals for dashboards. The server calculates them, because a browser would need every payment. */
export abstract class PaymentReportsGateway {
  abstract summarise(
    merchantId: string,
    range: DateRange,
    /** Left out for every application of the merchant. */
    applicationId?: string,
  ): Observable<PaymentSummary>;
}
