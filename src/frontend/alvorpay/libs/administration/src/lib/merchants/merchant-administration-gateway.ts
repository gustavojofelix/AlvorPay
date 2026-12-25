import { Observable } from 'rxjs';
import { PaymentMethod } from '@alvorpay/payments';
import { CursorPage } from '@alvorpay/shared/models';
import { PageRequest } from '@alvorpay/shared/services';
import { Merchant, MerchantApplication, MerchantStatus } from './merchant';

export interface MerchantQuery extends PageRequest {
  /** Part of a name. */
  readonly name?: string;
  readonly status?: MerchantStatus;
}

export interface ApplicationQuery extends PageRequest {
  /** The ID of a merchant. */
  readonly merchant?: string;
}

/**
 * What Alvor staff can do with merchants. The changes are those of the commands in `AlvorPay.Admin`,
 * and there is no HTTP version. The lists are what the pages need. The server must record every
 * change in the audit log. See docs/frontend/backend-dependencies.md.
 */
export abstract class MerchantAdministrationGateway {
  /** Newest first. */
  abstract merchants(query: MerchantQuery): Observable<CursorPage<Merchant>>;
  abstract merchant(id: string): Observable<Merchant>;
  /** Answers with the new ID. The merchant starts active, without payment methods. */
  abstract register(name: string): Observable<string>;
  abstract changeStatus(id: string, status: MerchantStatus): Observable<void>;
  /** Affects new payments only. Existing ones continue. */
  abstract changePaymentMethod(
    id: string,
    method: PaymentMethod,
    enabled: boolean,
  ): Observable<void>;
  /** Newest first. */
  abstract applications(query: ApplicationQuery): Observable<CursorPage<MerchantApplication>>;
  /** Refused for a suspended merchant. */
  abstract registerApplication(merchantId: string, name: string): Observable<string>;
}
