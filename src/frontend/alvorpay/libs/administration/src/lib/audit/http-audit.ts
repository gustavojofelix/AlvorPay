import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CursorPageOfAuditEntryResponse } from '@alvorpay/shared/api-contract';
import { CursorPage } from '@alvorpay/shared/models';
import { Api } from '@alvorpay/shared/services';
import { addDays } from '@alvorpay/shared/utilities';
import { startOfDay } from '../common/start-of-day';
import { AuditEntry } from './audit-entry';
import { AuditGateway, AuditQuery } from './audit-gateway';

@Injectable()
export class HttpAudit implements AuditGateway {
  private readonly api = inject(Api);

  /** The server compares instants and leaves out the last one, so whole days become instants. */
  entries({ merchant, from, to, ...query }: AuditQuery): Observable<CursorPage<AuditEntry>> {
    return this.api.get<CursorPageOfAuditEntryResponse>('/admin/audit-entries', {
      merchantId: merchant,
      from: from && startOfDay(from),
      to: to && startOfDay(addDays(to, 1)),
      ...query,
    });
  }
}
