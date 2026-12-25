import { PaymentMethod } from './payment';

/** Brand names, which are the same in every language. */
export const PAYMENT_METHOD_NAMES: Readonly<Record<PaymentMethod, string>> = {
  MPESA: 'M-Pesa',
  EMOLA: 'e-Mola',
  VISA: 'Visa',
  MASTERCARD: 'Mastercard',
};
