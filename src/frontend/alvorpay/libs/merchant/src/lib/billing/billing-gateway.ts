import { Observable } from 'rxjs';
import { CursorPage } from '@alvorpay/shared/models';
import { PageRequest } from '@alvorpay/shared/services';
import { Invoice, InvoiceDetails, Subscription } from './invoice';

/** What AlvorPay charges one merchant. Only Alvor staff can change it. */
export abstract class BillingGateway {
  /** Null for a merchant that never had one. */
  abstract subscription(merchantId: string): Observable<Subscription | null>;
  /** Newest first. */
  abstract invoices(merchantId: string, page: PageRequest): Observable<CursorPage<Invoice>>;
  abstract invoice(merchantId: string, id: string): Observable<InvoiceDetails>;
}
