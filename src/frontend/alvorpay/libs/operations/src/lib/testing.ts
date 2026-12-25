import { MonitoredPayment, OpenReview } from '@alvorpay/administration';

// Only tests import this file.

export const PAYMENT: MonitoredPayment = {
  id: 'p1',
  merchantReference: 'FT-1042',
  amount: { amount: 125_050, currency: 'MZN' },
  method: 'MPESA',
  status: 'EXPIRED',
  failureReason: null,
  providerReference: null,
  customerPhoneNumber: '*********567',
  createdAt: '2026-03-18T09:30:00Z',
  updatedAt: '2026-03-18T09:31:00Z',
  merchantId: 'm1',
  merchantName: 'Loja A',
};

export const REVIEW: OpenReview = {
  id: 'r1',
  reason: 'ContradictsFinalStatus',
  details: 'The payment is Expired, but the provider reported Succeeded.',
  openedAt: '2026-03-18T10:30:00Z',
  closedAt: null,
  resolution: null,
  payment: PAYMENT,
};
