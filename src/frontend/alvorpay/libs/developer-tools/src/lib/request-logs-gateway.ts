import { Observable } from 'rxjs';
import { CursorPage } from '@alvorpay/shared/models';
import { ApiExchange } from './api-exchange';

export interface RequestLogQuery {
  readonly applicationId: string;
  readonly limit: number;
  readonly cursor?: string;
  /** Only answers with a status of 400 or higher. */
  readonly errorsOnly: boolean;
}

/**
 * The API requests of one application. The backend keeps no such log yet. It would have to leave out
 * keys and mask personal data before storing anything. See docs/frontend/backend-dependencies.md.
 */
export abstract class RequestLogsGateway {
  /** Newest first. */
  abstract list(query: RequestLogQuery): Observable<CursorPage<ApiExchange>>;
  abstract get(applicationId: string, id: string): Observable<ApiExchange>;
}
