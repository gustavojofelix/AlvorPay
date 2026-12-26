import { Observable } from 'rxjs';
import { CursorPage } from '@alvorpay/shared/models';
import { PageRequest } from '@alvorpay/shared/services';
import { AuditEntry } from './audit-entry';

/** Every filter must match the whole value. */
export interface AuditQuery extends PageRequest {
  /** The ID of a merchant. */
  readonly merchant?: string;
  readonly action?: string;
  readonly actor?: string;
  readonly resourceType?: string;
  readonly resourceId?: string;
  /** The first and last day in Mozambique, as `YYYY-MM-DD`. Both count. */
  readonly from?: string;
  readonly to?: string;
}

export abstract class AuditGateway {
  /** Newest first. */
  abstract entries(query: AuditQuery): Observable<CursorPage<AuditEntry>>;
}
