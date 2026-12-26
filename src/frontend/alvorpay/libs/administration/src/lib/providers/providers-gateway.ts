import { Observable } from 'rxjs';
import { PaymentProvider } from './payment-provider';

export abstract class ProvidersGateway {
  /** The working and the planned ones. */
  abstract providers(): Observable<readonly PaymentProvider[]>;
  /** Affects new payments only. Turning a provider off needs a note. */
  abstract changeAvailability(
    code: string,
    enabled: boolean,
    note: string | null,
  ): Observable<void>;
}
