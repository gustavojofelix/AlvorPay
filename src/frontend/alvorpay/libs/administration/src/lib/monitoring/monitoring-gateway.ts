import { Observable } from 'rxjs';
import { PaymentStatus } from '@alvorpay/payments';
import { CursorPage } from '@alvorpay/shared/models';
import { PageRequest } from '@alvorpay/shared/services';
import { MonitoredPayment, MonitoredPaymentDetails, OpenReview } from './monitored-payment';
import { OperationsOverview } from './operations-overview';
import { ProviderRoute } from './provider-route';

export interface MonitoringQuery extends PageRequest {
  /** The whole reference. Different merchants can use the same one. */
  readonly reference?: string;
  readonly status?: PaymentStatus;
  /** The ID of a merchant. */
  readonly merchant?: string;
}

/**
 * Payments of every merchant, for Alvor staff. Admin commands list and close reviews today, and
 * nothing reads the rest. The server must check that the person is staff every time.
 * See docs/frontend/backend-dependencies.md.
 */
export abstract class MonitoringGateway {
  abstract overview(): Observable<OperationsOverview>;
  /** Newest first. */
  abstract payments(query: MonitoringQuery): Observable<CursorPage<MonitoredPayment>>;
  abstract payment(id: string): Observable<MonitoredPaymentDetails>;
  /** Oldest first, because the longest wait matters most. */
  abstract openReviews(query: PageRequest): Observable<CursorPage<OpenReview>>;
  /** Refused until the payment has a final status. */
  abstract closeReview(reviewId: string, resolution: string): Observable<void>;
  /** One for every payment method. */
  abstract providers(): Observable<readonly ProviderRoute[]>;
}
