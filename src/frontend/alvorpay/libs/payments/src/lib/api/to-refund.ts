import { RefundView } from '@alvorpay/shared/api-contract';
import { knownValue } from '@alvorpay/shared/utilities';
import { REFUND_STATUSES, Refund } from '../refund';

export function toRefund({ amount, currency, status, ...rest }: RefundView): Refund {
  return {
    ...rest,
    amount: { amount, currency },
    status: knownValue(REFUND_STATUSES, status),
  };
}
