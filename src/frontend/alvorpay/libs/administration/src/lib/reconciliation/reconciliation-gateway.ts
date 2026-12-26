import { Observable } from 'rxjs';
import { CursorPage, DateRange } from '@alvorpay/shared/models';
import { PageRequest } from '@alvorpay/shared/services';
import {
  BatchDetails,
  BatchStatus,
  Finding,
  ReconciliationBatch,
  ReconciliationItem,
  ReconciliationReport,
} from './reconciliation';

export interface BatchQuery extends PageRequest {
  /** The code of a provider. */
  readonly provider?: string;
  readonly status?: BatchStatus;
}

export interface ItemQuery extends PageRequest {
  readonly batch?: string;
  readonly finding?: Finding;
  /** Only discrepancies that nobody resolved, of the current comparison of each day. */
  readonly openOnly: boolean;
}

/** Compares payments with the statements of providers. It never changes a payment. */
export abstract class ReconciliationGateway {
  /** Newest first. */
  abstract batches(query: BatchQuery): Observable<CursorPage<ReconciliationBatch>>;
  abstract batch(id: string): Observable<BatchDetails>;
  /** Runs in the background. A new comparison of the same day replaces the earlier one. */
  abstract requestBatch(provider: string, day: string): Observable<ReconciliationBatch>;
  abstract items(query: ItemQuery): Observable<CursorPage<ReconciliationItem>>;
  abstract resolveItem(id: string, resolution: string): Observable<void>;
  abstract report(range: DateRange, provider?: string): Observable<ReconciliationReport>;
}
