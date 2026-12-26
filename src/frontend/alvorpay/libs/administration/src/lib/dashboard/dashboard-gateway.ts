import { Observable } from 'rxjs';
import {
  BillingFigures,
  MerchantFigures,
  PaymentFigures,
  ReconciliationFigures,
  WebhookFigures,
} from './dashboard-figures';

/** The figures of the dashboard. The server calculates them, and each part can fail alone. */
export abstract class DashboardGateway {
  abstract paymentFigures(): Observable<PaymentFigures>;
  abstract merchantFigures(): Observable<MerchantFigures>;
  abstract reconciliationFigures(): Observable<ReconciliationFigures>;
  abstract webhookFigures(): Observable<WebhookFigures>;
  /** Needs the billing permission, unlike the others. */
  abstract billingFigures(): Observable<BillingFigures>;
}
