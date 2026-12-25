import { ApiError } from '@alvorpay/shared/models';
import { PAYMENT_METHODS, PAYMENT_STATUSES, Payment } from '../payment';
import { PaymentDto } from './payment-dto';

/** Refuses values it does not know. Guessing the status of a payment could mislead a merchant. */
export function toPayment(dto: PaymentDto): Payment {
  const { amount, currency, method, status, ...rest } = dto;
  return {
    ...rest,
    amount: { amount, currency },
    method: known(PAYMENT_METHODS, method),
    status: known(PAYMENT_STATUSES, status),
  };
}

function known<T extends string>(values: readonly T[], value: string): T {
  const match = values.find((candidate) => candidate === value);
  if (match === undefined) {
    throw new ApiError('unexpected');
  }
  return match;
}
