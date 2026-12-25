import { defineTranslations } from '@alvorpay/shared/services';

export const PAYMENT_PAGE_TEXTS = defineTranslations({
  pt: {
    title: 'Detalhes da transação',
    transactions: 'Transações',
    refresh: 'Atualizar',
    merchant: 'Ver comerciante',
    information: 'Informação do pagamento',
    unresolved: 'Ainda não há resultado final. O cliente pode já ter pago.',
    failure: (code: string) => `Motivo registado: ${code}`,
    noReviews: 'Este pagamento não tem revisões.',
    all: 'Ver todas as transações',
  },
  en: {
    title: 'Transaction details',
    transactions: 'Transactions',
    refresh: 'Refresh',
    merchant: 'See merchant',
    information: 'Payment information',
    unresolved: 'There is no final result yet. The customer may already have paid.',
    failure: (code) => `Recorded reason: ${code}`,
    noReviews: 'This payment has no reviews.',
    all: 'See all transactions',
  },
});
