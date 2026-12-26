import { Money } from '@alvorpay/shared/models';

export const BATCH_STATUSES = ['PENDING', 'COMPLETED', 'FAILED', 'SUPERSEDED'] as const;
export type BatchStatus = (typeof BATCH_STATUSES)[number];

export const RECONCILIATION_KINDS = ['COLLECTION', 'REFUND'] as const;
export type ReconciliationKind = (typeof RECONCILIATION_KINDS)[number];

export const FINDINGS = [
  'MATCHED',
  'MISSING_AT_PROVIDER',
  'UNEXPECTED',
  'DUPLICATE',
  'AMOUNT_MISMATCH',
  'STATUS_MISMATCH',
  'REFERENCE_MISMATCH',
] as const;
export type Finding = (typeof FINDINGS)[number];

/** The longest range that the server reports on. */
export const MAX_REPORT_DAYS = 92;
/** The first day that the server accepts. */
export const FIRST_RECONCILIATION_DAY = '2020-01-01';

/** One comparison of a day with the statement of a provider. */
export interface ReconciliationBatch {
  readonly id: string;
  readonly provider: string;
  readonly day: string;
  /** The statement came from the mock provider, so no real money was compared. */
  readonly isSimulated: boolean;
  readonly status: BatchStatus;
  /** Such as `STATEMENT_UNAVAILABLE`. */
  readonly failureReason: string | null;
  /** Lines in the statement. */
  readonly entries: number;
  readonly matched: number;
  readonly discrepancies: number;
  readonly createdAt: string;
  readonly finishedAt: string | null;
}

export interface FindingTotal {
  readonly kind: ReconciliationKind;
  readonly finding: Finding;
  readonly count: number;
  /** Not resolved yet. */
  readonly open: number;
  /** What AlvorPay recorded. */
  readonly expected: Money;
  /** What the provider reported. */
  readonly reported: Money;
}

export interface BatchDetails {
  readonly batch: ReconciliationBatch;
  readonly totals: readonly FindingTotal[];
}

export interface ReconciliationItem {
  readonly id: string;
  readonly batchId: string;
  readonly kind: ReconciliationKind;
  readonly finding: Finding;
  readonly reference: string;
  readonly merchantId: string | null;
  readonly paymentId: string | null;
  readonly refundId: string | null;
  /** Null when AlvorPay knows nothing about it. */
  readonly expected: Money | null;
  readonly expectedStatus: string | null;
  /** Null when the provider did not report it. */
  readonly reported: Money | null;
  readonly isOpen: boolean;
  readonly resolvedAt: string | null;
  readonly resolvedBy: string | null;
  readonly resolution: string | null;
}

export interface ReconciliationReport {
  readonly containsSimulatedMoney: boolean;
  readonly batches: readonly ReconciliationBatch[];
  readonly totals: readonly FindingTotal[];
}
