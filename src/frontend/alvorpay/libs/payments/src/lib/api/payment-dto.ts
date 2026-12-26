import { PaymentView } from '@alvorpay/shared/api-contract';

/** A payment as every endpoint sends it. The details have more. */
export type PaymentDto = Pick<
  PaymentView,
  | 'id'
  | 'merchantReference'
  | 'amount'
  | 'currency'
  | 'method'
  | 'status'
  | 'failureReason'
  | 'providerReference'
  | 'customerPhoneNumber'
  | 'createdAt'
  | 'updatedAt'
>;
