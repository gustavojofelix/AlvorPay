import { defineTranslations } from '@alvorpay/shared/services';

export const MAX_RESOLUTION_LENGTH = 1000;

/** A payment that a person must look at. See docs/architecture/payment-lifecycle.md. */
export interface PaymentReview {
  readonly id: string;
  /** Such as `OutcomeUnknown`. The backend can add reasons. */
  readonly reason: string;
  /** The evidence, in the words of the backend. */
  readonly details: string;
  readonly openedAt: string;
  readonly closedAt: string | null;
  readonly resolution: string | null;
}

export const REVIEW_REASON_NAMES = defineTranslations({
  pt: {
    OutcomeUnknown: 'Resultado desconhecido',
    AmountMismatch: 'Valor diferente',
    ReferenceMismatch: 'Referência diferente',
    ContradictsFinalStatus: 'Contradiz o estado final',
  },
  en: {
    OutcomeUnknown: 'Unknown outcome',
    AmountMismatch: 'Different amount',
    ReferenceMismatch: 'Different reference',
    ContradictsFinalStatus: 'Contradicts the final status',
  },
});

export function describeReviewReason(
  reason: string,
  names: Readonly<Record<string, string>>,
): string {
  return Object.hasOwn(names, reason) ? names[reason] : reason;
}
