import { defineTranslations } from '@alvorpay/shared/services';

/** The reasons are those of the payments API, plus the statuses that end without success. */
export const FAILED_TEXTS = defineTranslations({
  pt: {
    heading: 'O pagamento não foi concluído',
    reasons: {
      DECLINED: 'O pagamento foi recusado.',
      INSUFFICIENT_FUNDS: 'O saldo não é suficiente para este valor.',
      INVALID_CUSTOMER: 'O número indicado não pode fazer este pagamento. Verifique-o.',
      PROVIDER_REJECTED: 'O operador não aceitou o pedido.',
      EXPIRED: 'O pedido não foi confirmado a tempo.',
      CANCELLED: 'O pagamento foi cancelado.',
    },
    otherReason: 'O operador não indicou o motivo.',
    retry: 'Tentar novamente',
    newLink: 'Para voltar a tentar, peça uma nova ligação ao comerciante.',
  },
  en: {
    heading: 'The payment was not completed',
    reasons: {
      DECLINED: 'The payment was declined.',
      INSUFFICIENT_FUNDS: 'The balance is too low for this amount.',
      INVALID_CUSTOMER: 'This number cannot make the payment. Check it.',
      PROVIDER_REJECTED: 'The provider did not accept the request.',
      EXPIRED: 'The request was not confirmed in time.',
      CANCELLED: 'The payment was cancelled.',
    },
    otherReason: 'The provider gave no reason.',
    retry: 'Try again',
    newLink: 'To try again, ask the merchant for a new link.',
  },
});
