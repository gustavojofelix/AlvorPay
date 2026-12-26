import { Observable } from 'rxjs';
import { Business, BusinessProfile } from './business';

export type BusinessChange = BusinessProfile & { readonly name: string };

/** The details of one merchant, and its verification by Alvor. */
export abstract class BusinessGateway {
  abstract get(merchantId: string): Observable<Business>;
  /** Replaces every detail. */
  abstract update(merchantId: string, change: BusinessChange): Observable<void>;
  abstract requestVerification(merchantId: string): Observable<void>;
}
