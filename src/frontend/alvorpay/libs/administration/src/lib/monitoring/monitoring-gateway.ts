import { Observable } from 'rxjs';
import { PaymentMethod, PaymentStatus } from '@alvorpay/payments';
import { CursorPage } from '@alvorpay/shared/models';
import { PageRequest } from '@alvorpay/shared/services';
import { MonitoredPayment, MonitoredPaymentDetails, OpenReview } from './monitored-payment';

export interface MonitoringQuery extends PageRequest {
  /** The whole reference. Different merchants can use the same one. */
  readonly reference?: string;
  readonly status?: PaymentStatus;
  readonly method?: PaymentMethod;
  /** The ID of a merchant. */
  readonly merchant?: string;
  /** The first and last day in Mozambique, as `YYYY-MM-DD`. Both count. */
  readonly from?: string;
  readonly to?: string;
}

/** Payments of every merchant, for Alvor staff. */
export abstract class MonitoringGateway {
  /** Newest first. */
  abstract payments(query: MonitoringQuery): Observable<CursorPage<MonitoredPayment>>;
  abstract payment(id: string): Observable<MonitoredPaymentDetails>;
  /** Oldest first, because the longest wait matters most. */
  abstract openReviews(query: PageRequest): Observable<CursorPage<OpenReview>>;
  /** Refused until the payment has a final status. */
  abstract closeReview(reviewId: string, resolution: string): Observable<void>;
}
