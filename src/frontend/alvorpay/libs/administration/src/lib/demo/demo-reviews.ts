import { MonitoredPayment, OpenReview } from '../monitoring/monitored-payment';

const HOUR = 3_600_000;
/** Ten unclear answers take about this long. */
const TIME_TO_REVIEW = 0.75 * HOUR;
const CONTRADICTIONS = 2;

/** Reviews of some invented payments, oldest first. The payments come newest first. */
export function demoReviews(payments: readonly MonitoredPayment[], now: number): OpenReview[] {
  const age = (payment: MonitoredPayment) => now - Date.parse(payment.createdAt);
  const unresolved = payments
    .filter((payment) => payment.status === 'PROCESSING' && age(payment) > TIME_TO_REVIEW)
    .map((payment, index) =>
      // The first one stays open for another reason, to show both.
      index === 0
        ? review(
            payment,
            'AMOUNT_MISMATCH',
            `Expected ${payment.amount.amount} ${payment.amount.currency}, the provider reported ${payment.amount.amount - 500} ${payment.amount.currency} for DEMO-${payment.id.slice(-4)}.`,
          )
        : review(payment, 'OUTCOME_UNKNOWN', 'No clear answer after 10 checks.'),
    );
  const contradicted = payments
    .filter((payment) => payment.status === 'EXPIRED' && age(payment) > 24 * HOUR)
    .slice(0, CONTRADICTIONS)
    .map((payment) =>
      review(
        payment,
        'CONTRADICTS_FINAL_STATUS',
        'The payment is Expired, but the provider reported Succeeded.',
      ),
    );
  return [...unresolved, ...contradicted].sort((a, b) => a.id.localeCompare(b.id));
}

function review(payment: MonitoredPayment, reason: string, details: string): OpenReview {
  return {
    id: `review-${payment.id}`,
    reason,
    details,
    openedAt: new Date(Date.parse(payment.createdAt) + TIME_TO_REVIEW).toISOString(),
    closedAt: null,
    resolution: null,
    payment,
  };
}
