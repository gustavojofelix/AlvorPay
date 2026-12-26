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
 * The API requests of one application. The backend keeps no such log: what it may store, for how long,
 * and how personal data is masked are undecided. See docs/frontend/backend-dependencies.md.
 */
export abstract class RequestLogsGateway {
  /** Newest first. */
  abstract list(query: RequestLogQuery): Observable<CursorPage<ApiExchange>>;
  abstract get(applicationId: string, id: string): Observable<ApiExchange>;
}
