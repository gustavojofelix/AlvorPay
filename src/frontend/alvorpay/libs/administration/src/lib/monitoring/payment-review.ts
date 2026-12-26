import { defineTranslations } from '@alvorpay/shared/services';

export const MAX_RESOLUTION_LENGTH = 1000;

/** A payment that a person must look at. See docs/architecture/payment-lifecycle.md. */
export interface PaymentReview {
  readonly id: string;
  /** Such as `OUTCOME_UNKNOWN`. The backend can add reasons. */
  readonly reason: string;
  /** The evidence, in the words of the backend. */
  readonly details: string;
  readonly openedAt: string;
  readonly closedAt: string | null;
  readonly resolution: string | null;
}

export const REVIEW_REASON_NAMES = defineTranslations({
  pt: {
    OUTCOME_UNKNOWN: 'Resultado desconhecido',
    AMOUNT_MISMATCH: 'Valor diferente',
    REFERENCE_MISMATCH: 'Referência diferente',
    CONTRADICTS_FINAL_STATUS: 'Contradiz o estado final',
    REFUND_OUTCOME_UNKNOWN: 'Resultado do reembolso desconhecido',
    REFUND_AMOUNT_MISMATCH: 'Valor do reembolso diferente',
  },
  en: {
    OUTCOME_UNKNOWN: 'Unknown outcome',
    AMOUNT_MISMATCH: 'Different amount',
    REFERENCE_MISMATCH: 'Different reference',
    CONTRADICTS_FINAL_STATUS: 'Contradicts the final status',
    REFUND_OUTCOME_UNKNOWN: 'Unknown outcome of a refund',
    REFUND_AMOUNT_MISMATCH: 'Different amount of a refund',
  },
});
