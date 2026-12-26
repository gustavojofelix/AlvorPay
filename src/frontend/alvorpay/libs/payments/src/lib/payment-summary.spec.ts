import { PaymentSummary, countPayments, successRate } from './payment-summary';

const NOTHING = { amount: 0, currency: 'MZN' };

function summaryWith(counts: Partial<PaymentSummary['counts']>): PaymentSummary {
  return {
    merchantId: 'm',
    range: { from: '2026-01-01', to: '2026-01-01' },
    collected: NOTHING,
    previouslyCollected: NOTHING,
    refunded: NOTHING,
    counts: {
      CREATED: 0,
      PENDING: 0,
      PROCESSING: 0,
      SUCCEEDED: 0,
      FAILED: 0,
      EXPIRED: 0,
      CANCELLED: 0,
      ...counts,
    },
    daily: [],
    methods: [],
  };
}

describe('successRate', () => {
  it('leaves out payments whose outcome is unknown', () => {
    const summary = summaryWith({ SUCCEEDED: 8, FAILED: 1, EXPIRED: 1, PROCESSING: 90 });
    expect(successRate(summary)).toBe(0.8);
    expect(countPayments(summary)).toBe(100);
  });

  it('is unknown when no payment has finished', () => {
    expect(successRate(summaryWith({ PENDING: 3 }))).toBeNull();
  });
});
