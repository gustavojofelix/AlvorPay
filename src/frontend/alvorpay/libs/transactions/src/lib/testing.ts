import { Session } from '@alvorpay/authentication';
import { Payment } from '@alvorpay/payments';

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

export const SESSION: Session = {
  user: { id: 'u', name: 'Ana', email: 'a@b.mz' },
  merchants: [
    { id: 'a', name: 'A', status: 'ACTIVE' },
    { id: 'b', name: 'B', status: 'ACTIVE' },
  ],
};
