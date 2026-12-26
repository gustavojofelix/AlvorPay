import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import {
  BatchResponse,
  CursorPageOfBatchResponse,
  CursorPageOfItemResponse,
  BatchDetails as DetailsDto,
  ItemResponse,
  ReconciliationReportResponse,
  FindingTotal as TotalDto,
} from '@alvorpay/shared/api-contract';
import { CursorPage, DateRange, Money } from '@alvorpay/shared/models';
import { Api } from '@alvorpay/shared/services';
import { knownValue } from '@alvorpay/shared/utilities';
import { toPage } from '../common/to-page';
import {
  BATCH_STATUSES,
  BatchDetails,
  FINDINGS,
  FindingTotal,
  RECONCILIATION_KINDS,
  ReconciliationBatch,
  ReconciliationItem,
  ReconciliationReport,
} from './reconciliation';
import { BatchQuery, ItemQuery, ReconciliationGateway } from './reconciliation-gateway';

const BATCHES = '/admin/reconciliation/batches';
const ITEMS = '/admin/reconciliation/items';

@Injectable()
export class HttpReconciliation implements ReconciliationGateway {
  private readonly api = inject(Api);

  batches(query: BatchQuery): Observable<CursorPage<ReconciliationBatch>> {
    return this.api.get<CursorPageOfBatchResponse>(BATCHES, query).pipe(map(toPage(toBatch)));
  }

  batch(id: string): Observable<BatchDetails> {
    return this.api
      .get<DetailsDto>(`${BATCHES}/${encodeURIComponent(id)}`)
      .pipe(map(({ batch, totals }) => ({ batch: toBatch(batch), totals: totals.map(toTotal) })));
  }

  requestBatch(provider: string, day: string): Observable<ReconciliationBatch> {
    return this.api.post<BatchResponse>(BATCHES, { provider, day }).pipe(map(toBatch));
  }

  items({ batch, ...query }: ItemQuery): Observable<CursorPage<ReconciliationItem>> {
    return this.api
      .get<CursorPageOfItemResponse>(ITEMS, { batchId: batch, ...query })
      .pipe(map(toPage(toItem)));
  }

  resolveItem(id: string, resolution: string): Observable<void> {
    return this.api.post(`${ITEMS}/${encodeURIComponent(id)}/resolution`, { resolution });
  }

  report(range: DateRange, provider?: string): Observable<ReconciliationReport> {
    return this.api
      .get<ReconciliationReportResponse>('/admin/reports/reconciliation', { ...range, provider })
      .pipe(
        map(({ containsSimulatedMoney, batches, totals }) => ({
          containsSimulatedMoney,
          batches: batches.map(toBatch),
          totals: totals.map(toTotal),
        })),
      );
  }
}

function toBatch(dto: BatchResponse): ReconciliationBatch {
  return { ...dto, status: knownValue(BATCH_STATUSES, dto.status) };
}

function toTotal({
  currency,
  expectedMinorUnits,
  reportedMinorUnits,
  ...dto
}: TotalDto): FindingTotal {
  return {
    ...dto,
    kind: knownValue(RECONCILIATION_KINDS, dto.kind),
    finding: knownValue(FINDINGS, dto.finding),
    expected: { amount: expectedMinorUnits, currency },
    reported: { amount: reportedMinorUnits, currency },
  };
}

function toItem({
  expectedMinorUnits,
  expectedCurrency,
  reportedMinorUnits,
  reportedCurrency,
  ...dto
}: ItemResponse): ReconciliationItem {
  return {
    ...dto,
    kind: knownValue(RECONCILIATION_KINDS, dto.kind),
    finding: knownValue(FINDINGS, dto.finding),
    expected: toMoney(expectedMinorUnits, expectedCurrency),
    reported: toMoney(reportedMinorUnits, reportedCurrency),
  };
}

function toMoney(amount: number | null, currency: string | null): Money | null {
  return amount === null || currency === null ? null : { amount, currency };
}
