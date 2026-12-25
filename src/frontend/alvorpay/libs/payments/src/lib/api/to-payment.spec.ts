import { ApiError } from '@alvorpay/shared/models';
import { PaymentDto } from './payment-dto';
import { toPayment } from './to-payment';

const DTO: PaymentDto = {
  id: '0197f3a1-2b8f-7c11-8d42-6e9a1f4c5d30',
  merchantReference: 'ORDER-1042',
  amount: 15000,
  currency: 'MZN',
  method: 'MPESA',
  status: 'SUCCEEDED',
  failureReason: null,
  providerReference: 'REF-1',
  customerPhoneNumber: '*********567',
  createdAt: '2026-01-15T09:30:00Z',
  updatedAt: '2026-01-15T09:30:05Z',
};

describe('toPayment', () => {
  it('joins the amount and its currency', () => {
    const payment = toPayment(DTO);
    expect(payment.amount).toEqual({ amount: 15000, currency: 'MZN' });
    expect(payment.status).toBe('SUCCEEDED');
    expect(payment).not.toHaveProperty('currency');
  });

  it.each([{ status: 'REFUNDED' }, { method: 'CASH' }])('refuses the unknown %o', (change) => {
    expect(() => toPayment({ ...DTO, ...change })).toThrow(ApiError);
  });
});
