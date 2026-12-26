import { defineTranslations } from '@alvorpay/shared/services';

/** The meaning of each status follows docs/architecture/payment-lifecycle.md. */
export const PAYMENT_DETAILS_TEXTS = defineTranslations({
  pt: {
    title: 'Detalhes da transação',
    transactions: 'Transações',
    refresh: 'Atualizar',
    information: 'Informação do pagamento',
    all: 'Ver todas as transações',
    statuses: {
      CREATED: 'O pagamento foi registado, mas ainda não foi enviado ao operador.',
      PENDING: 'O pagamento está à espera de ser enviado ou de o cliente confirmar.',
      PROCESSING:
        'O operador ainda não confirmou o resultado, o que pode levar horas. O cliente pode já ter pago.',
      SUCCEEDED:
        'O operador confirmou que o cliente pagou. Isto não significa que já recebeu o dinheiro na sua conta.',
      FAILED: 'O cliente não foi cobrado.',
      EXPIRED: 'O prazo terminou sem cobrança.',
      CANCELLED: 'O pagamento foi cancelado antes de haver cobrança.',
    },
    doNotChargeAgain: 'Não volte a cobrar antes do resultado final.',
    failures: {
      DECLINED: 'O pagamento foi recusado.',
      INSUFFICIENT_FUNDS: 'O cliente não tinha saldo suficiente.',
      INVALID_CUSTOMER: 'O número do cliente não é válido para este método.',
      PROVIDER_REJECTED: 'O operador rejeitou o pedido.',
    },
    description: 'Descrição',
    customerName: 'Nome do cliente',
    customerEmail: 'Email do cliente',
    settlement: 'Liquidação',
    settlements: {
      NOT_DUE: 'Nada a receber',
      AWAITING: 'Ainda não recebido',
      SETTLED: 'Recebido',
    },
    refunded: 'Reembolsado',
    expiresAt: 'Prazo',
    cancel: 'Cancelar pagamento',
    cancelTitle: 'Cancelar este pagamento?',
    cancelDescription:
      'Se o cliente já tiver confirmado, o pagamento pode ainda ser concluído. Espere pelo resultado final antes de cobrar de novo.',
    cancelConfirm: 'Pedir cancelamento',
    cancelRequested: 'Pedido de cancelamento registado.',
    cancelPending: 'O cancelamento foi pedido. O operador ainda não confirmou o resultado.',
    otherFailure: (code: string) => `Motivo indicado: ${code}.`,
  },
  en: {
    title: 'Transaction details',
    transactions: 'Transactions',
    refresh: 'Refresh',
    information: 'Payment information',
    all: 'See all transactions',
    statuses: {
      CREATED: 'The payment is recorded, but has not been sent to the provider yet.',
      PENDING: 'The payment is waiting to be sent, or for the customer to confirm it.',
      PROCESSING:
        'The provider has not confirmed the result yet, which can take hours. The customer may already have paid.',
      SUCCEEDED:
        'The provider confirmed that the customer paid. This does not mean that the money has reached your account.',
      FAILED: 'The customer was not charged.',
      EXPIRED: 'The time limit passed and nothing was charged.',
      CANCELLED: 'The payment was cancelled before anything was charged.',
    },
    doNotChargeAgain: 'Do not charge again before the final result.',
    failures: {
      DECLINED: 'The payment was declined.',
      INSUFFICIENT_FUNDS: 'The customer did not have enough money.',
      INVALID_CUSTOMER: 'The customer number is not valid for this method.',
      PROVIDER_REJECTED: 'The provider rejected the request.',
    },
    description: 'Description',
    customerName: 'Customer name',
    customerEmail: 'Customer email',
    settlement: 'Settlement',
    settlements: {
      NOT_DUE: 'Nothing to receive',
      AWAITING: 'Not received yet',
      SETTLED: 'Received',
    },
    refunded: 'Refunded',
    expiresAt: 'Time limit',
    cancel: 'Cancel payment',
    cancelTitle: 'Cancel this payment?',
    cancelDescription:
      'If the customer has already confirmed, the payment may still complete. Wait for the final result before charging again.',
    cancelConfirm: 'Request cancellation',
    cancelRequested: 'Cancellation requested.',
    cancelPending: 'Cancellation was requested. The provider has not confirmed the result yet.',
    otherFailure: (code) => `Reason given: ${code}.`,
  },
});
