import { PaymentView } from '@alvorpay/shared/api-contract';
import { knownValue } from '@alvorpay/shared/utilities';
import { PAYMENT_METHODS, PAYMENT_STATUSES, Payment } from '../payment';
import { PaymentDetails, SETTLEMENT_STATUSES } from '../payment-details';
import { PaymentDto } from './payment-dto';

/** Refuses values it does not know. Guessing the status of a payment could mislead a merchant. */
export function toPayment(dto: PaymentDto): Payment {
  return {
    id: dto.id,
    merchantReference: dto.merchantReference,
    amount: { amount: dto.amount, currency: dto.currency },
    method: knownValue(PAYMENT_METHODS, dto.method),
    status: knownValue(PAYMENT_STATUSES, dto.status),
    failureReason: dto.failureReason,
    providerReference: dto.providerReference,
    customerPhoneNumber: dto.customerPhoneNumber,
    createdAt: dto.createdAt,
    updatedAt: dto.updatedAt,
  };
}

export function toPaymentDetails(dto: PaymentView): PaymentDetails {
  return {
    ...toPayment(dto),
    description: dto.description,
    customerName: dto.customerName,
    customerEmail: dto.customerEmail,
    expiresAt: dto.expiresAt,
    settlementStatus: knownValue(SETTLEMENT_STATUSES, dto.settlementStatus),
    refunded: { amount: dto.refundedAmount, currency: dto.currency },
    cancelRequestedAt: dto.cancelRequestedAt,
  };
}
