import { Session } from '@alvorpay/authentication';
import { merchantAccount } from '@alvorpay/authentication/testing';
import { Payment, PaymentDetails, Refund } from '@alvorpay/payments';

// Only tests import this file.

export const PAYMENT: Payment = {
  id: 'p1',
  merchantReference: 'FT-1042',
  amount: { amount: 125_050, currency: 'MZN' },
  method: 'MPESA',
  status: 'SUCCEEDED',
  failureReason: null,
  providerReference: 'REF-1',
  customerPhoneNumber: '*********567',
  createdAt: '2026-03-18T09:30:00Z',
  updatedAt: '2026-03-18T09:31:00Z',
};

export const DETAILS: PaymentDetails = {
  ...PAYMENT,
  description: null,
  customerName: null,
  customerEmail: null,
  expiresAt: null,
  settlementStatus: 'AWAITING',
  refunded: { amount: 0, currency: 'MZN' },
  cancelRequestedAt: null,
};

export const REFUND: Refund = {
  id: 'r1',
  paymentId: 'p1',
  amount: { amount: 25_050, currency: 'MZN' },
  reason: 'Artigo esgotado',
  status: 'SUCCEEDED',
  failureReason: null,
  providerReference: null,
  createdAt: '2026-03-18T10:00:00Z',
  updatedAt: '2026-03-18T10:01:00Z',
};

export const SESSION: Session = {
  user: { id: 'u', name: 'Ana', email: 'a@b.mz', isEmailVerified: true },
  staff: null,
  merchants: [merchantAccount({ id: 'a', name: 'A' }), merchantAccount({ id: 'b', name: 'B' })],
};
