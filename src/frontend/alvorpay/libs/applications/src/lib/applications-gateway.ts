import { Observable } from 'rxjs';
import { PaymentMethod } from '@alvorpay/payments';
import { Application, ApplicationStatus } from './application';

export interface ApplicationChange {
  readonly name: string;
  readonly description: string | null;
  readonly paymentMethods: readonly PaymentMethod[];
}

/** The applications of one merchant. */
export abstract class ApplicationsGateway {
  abstract list(merchantId: string): Observable<readonly Application[]>;
  /** Answers with the ID of the new application. */
  abstract create(merchantId: string, name: string): Observable<string>;
  abstract update(merchantId: string, id: string, change: ApplicationChange): Observable<void>;
  /** The keys of a disabled application stop working at once. */
  abstract changeStatus(
    merchantId: string,
    id: string,
    status: ApplicationStatus,
  ): Observable<void>;
}
