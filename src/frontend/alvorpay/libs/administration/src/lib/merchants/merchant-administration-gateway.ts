import { Observable } from 'rxjs';
import { PaymentMethod } from '@alvorpay/payments';
import { CursorPage } from '@alvorpay/shared/models';
import { PageRequest } from '@alvorpay/shared/services';
import {
  Merchant,
  MerchantApplication,
  MerchantApplicationStatus,
  MerchantMember,
  MerchantStatus,
  PaymentLimits,
  VerificationStatus,
} from './merchant';

export interface MerchantQuery extends PageRequest {
  /** Part of a name. */
  readonly name?: string;
  readonly status?: MerchantStatus;
  readonly verification?: VerificationStatus;
}

export interface ApplicationQuery extends PageRequest {
  /** The ID of a merchant. */
  readonly merchant?: string;
}

/** What Alvor staff can do with merchants. The server records every change in the audit log. */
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
  /** Affects new payments only. Every limit is replaced. */
  abstract changeLimits(id: string, limits: PaymentLimits): Observable<void>;
  /** Refused unless the merchant asked for it. A rejection needs a note, which the merchant reads. */
  abstract decideVerification(id: string, accepted: boolean, note: string | null): Observable<void>;
  /** Sends an email. Owners invite everyone else. */
  abstract inviteOwner(id: string, person: { name: string; email: string }): Observable<void>;
  abstract members(id: string): Observable<readonly MerchantMember[]>;
  /** Newest first. */
  abstract applications(query: ApplicationQuery): Observable<CursorPage<MerchantApplication>>;
  /** Refused for a suspended merchant. */
  abstract registerApplication(merchantId: string, name: string): Observable<string>;
  /** The keys of a disabled application stop working until it is active again. */
  abstract changeApplicationStatus(id: string, status: MerchantApplicationStatus): Observable<void>;
}
