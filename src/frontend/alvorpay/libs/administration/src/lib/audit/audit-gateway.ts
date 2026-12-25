import { Observable } from 'rxjs';
import { CursorPage } from '@alvorpay/shared/models';
import { PageRequest } from '@alvorpay/shared/services';
import { AuditEntry } from './audit-entry';

export interface AuditQuery extends PageRequest {
  /** The ID of a merchant. */
  readonly merchant?: string;
}

/** The audit log is recorded, but nothing reads it yet. See docs/frontend/backend-dependencies.md. */
export abstract class AuditGateway {
  /** Newest first. */
  abstract entries(query: AuditQuery): Observable<CursorPage<AuditEntry>>;
}
