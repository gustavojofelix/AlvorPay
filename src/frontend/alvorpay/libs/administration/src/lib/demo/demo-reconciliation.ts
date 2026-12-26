import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiError, CursorPage, DateRange } from '@alvorpay/shared/models';
import { addDays } from '@alvorpay/shared/utilities';
import { MonitoredPayment } from '../monitoring/monitored-payment';
import { MAX_RESOLUTION_LENGTH } from '../monitoring/payment-review';
import { MOCK_PROVIDER } from '../providers/payment-provider';
import {
  BatchDetails,
  FINDINGS,
  FindingTotal,
  ReconciliationBatch,
  ReconciliationItem,
  ReconciliationReport,
} from '../reconciliation/reconciliation';
import {
  BatchQuery,
  ItemQuery,
  ReconciliationGateway,
} from '../reconciliation/reconciliation-gateway';
import { DemoAdministration } from './demo-administration';
import { metical, sumOf } from './demo-money';
import { newestFirst } from './demo-pages';

const DAYS = 5;

/** Compares the invented payments with an invented statement, which differs in a few lines. */
@Injectable()
export class DemoReconciliation implements ReconciliationGateway {
  private readonly administration = inject(DemoAdministration);
  // Oldest first.
  private allBatches: readonly ReconciliationBatch[] = [];
  private allItems: readonly ReconciliationItem[] = [];

  constructor() {
    const today = this.administration.today();
    for (let age = DAYS; age > 0; age--) {
      const day = addDays(today, -age);
      this.compare(day, `${addDays(day, 1)}T01:00:00Z`);
    }
  }

  batches({ provider, status, ...page }: BatchQuery): Observable<CursorPage<ReconciliationBatch>> {
    return this.administration.answer(() =>
      newestFirst(
        this.allBatches.filter(
          (batch) =>
            (!provider || batch.provider === provider) && (!status || batch.status === status),
        ),
        page,
      ),
    );
  }

  batch(id: string): Observable<BatchDetails> {
    return this.administration.answer(() => {
      const batch = this.allBatches.find((candidate) => candidate.id === id);
      if (!batch) {
        throw new ApiError('not-found', 'BATCH_NOT_FOUND');
      }
      return { batch, totals: totalsOf(this.allItems.filter(({ batchId }) => batchId === id)) };
    });
  }

  requestBatch(provider: string, day: string): Observable<ReconciliationBatch> {
    return this.administration.answer(() => {
      if (provider !== MOCK_PROVIDER) {
        throw new ApiError('invalid', 'PROVIDER_STATEMENTS_NOT_AVAILABLE');
      }
      const batch = this.compare(day, this.administration.now());
      this.administration.record(
        'reconciliation.requested',
        'reconciliation-batch',
        batch.id,
        null,
      );
      return batch;
    });
  }

  items({
    batch,
    finding,
    openOnly,
    ...page
  }: ItemQuery): Observable<CursorPage<ReconciliationItem>> {
    return this.administration.answer(() => {
      const current = new Set(
        this.allBatches.filter(({ status }) => status !== 'SUPERSEDED').map(({ id }) => id),
      );
      return newestFirst(
        this.allItems.filter(
          (item) =>
            (!batch || item.batchId === batch) &&
            (!finding || item.finding === finding) &&
            (!openOnly || (item.isOpen && current.has(item.batchId))),
        ),
        page,
      );
    });
  }

  resolveItem(id: string, resolution: string): Observable<void> {
    return this.administration.answer(() => {
      const item = this.allItems.find((candidate) => candidate.id === id);
      if (!item) {
        throw new ApiError('not-found', 'ITEM_NOT_FOUND');
      }
      if (!item.isOpen) {
        throw new ApiError('conflict', 'ITEM_NOT_OPEN');
      }
      const text = resolution.trim();
      if (text.length === 0 || text.length > MAX_RESOLUTION_LENGTH) {
        throw new ApiError('invalid', 'INVALID_RESOLUTION');
      }
      const resolved = {
        ...item,
        isOpen: false,
        resolvedAt: this.administration.now(),
        resolvedBy: 'DEMO-utilizador',
        resolution: text,
      };
      this.allItems = this.allItems.map((candidate) =>
        candidate.id === id ? resolved : candidate,
      );
      this.administration.record('reconciliation.resolved', 'reconciliation-item', id, null);
    });
  }

  report({ from, to }: DateRange, provider?: string): Observable<ReconciliationReport> {
    return this.administration.answer(() => {
      const batches = this.allBatches.filter(
        (batch) =>
          batch.status !== 'SUPERSEDED' &&
          batch.day >= from &&
          batch.day <= to &&
          (!provider || batch.provider === provider),
      );
      const ids = new Set(batches.map(({ id }) => id));
      return {
        containsSimulatedMoney: batches.some(({ isSimulated }) => isSimulated),
        batches,
        totals: totalsOf(this.allItems.filter(({ batchId }) => ids.has(batchId))),
      };
    });
  }

  private compare(day: string, now: string): ReconciliationBatch {
    const id = `batch-${String(this.allBatches.length + 1).padStart(4, '0')}`;
    const paid = this.administration
      .recentPayments(DAYS + 2)
      .filter(({ status, createdAt }) => status === 'SUCCEEDED' && createdAt.startsWith(day));
    const items = paid.map((payment, index) => itemOf(id, payment, index));
    const discrepancies = items.filter(({ isOpen }) => isOpen).length;
    const batch: ReconciliationBatch = {
      id,
      provider: MOCK_PROVIDER,
      day,
      isSimulated: true,
      status: 'COMPLETED',
      failureReason: null,
      entries: items.length,
      matched: items.length - discrepancies,
      discrepancies,
      createdAt: now,
      finishedAt: now,
    };
    this.allBatches = [
      ...this.allBatches.map((earlier) =>
        earlier.day === day ? { ...earlier, status: 'SUPERSEDED' as const } : earlier,
      ),
      batch,
    ];
    this.allItems = [...this.allItems, ...items];
    return batch;
  }
}

function itemOf(batchId: string, payment: MonitoredPayment, index: number): ReconciliationItem {
  const finding = index === 3 ? 'AMOUNT_MISMATCH' : index === 8 ? 'MISSING_AT_PROVIDER' : 'MATCHED';
  return {
    id: `${batchId}-item-${String(index + 1).padStart(4, '0')}`,
    batchId,
    kind: 'COLLECTION',
    finding,
    reference: payment.providerReference ?? payment.merchantReference,
    merchantId: payment.merchantId,
    paymentId: payment.id,
    refundId: null,
    expected: payment.amount,
    expectedStatus: payment.status,
    reported:
      finding === 'MISSING_AT_PROVIDER'
        ? null
        : finding === 'MATCHED'
          ? payment.amount
          : metical(payment.amount.amount - 500),
    isOpen: finding !== 'MATCHED',
    resolvedAt: null,
    resolvedBy: null,
    resolution: null,
  };
}

function totalsOf(items: readonly ReconciliationItem[]): FindingTotal[] {
  return FINDINGS.map((finding) => ({
    finding,
    own: items.filter((item) => item.finding === finding),
  }))
    .filter(({ own }) => own.length > 0)
    .map(({ finding, own }) => ({
      kind: 'COLLECTION',
      finding,
      count: own.length,
      open: own.filter(({ isOpen }) => isOpen).length,
      expected: sumOf(own.flatMap(({ expected }) => expected ?? [])),
      reported: sumOf(own.flatMap(({ reported }) => reported ?? [])),
    }));
}
