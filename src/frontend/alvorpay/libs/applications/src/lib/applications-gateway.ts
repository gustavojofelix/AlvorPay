import { Observable } from 'rxjs';
import { Application } from './application';

/**
 * The applications of one merchant. Only admin commands manage them today, so there is no HTTP
 * version. See docs/frontend/backend-dependencies.md.
 */
export abstract class ApplicationsGateway {
  abstract list(merchantId: string): Observable<readonly Application[]>;
}
