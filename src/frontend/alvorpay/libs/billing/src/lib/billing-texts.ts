import { defineTranslations } from '@alvorpay/shared/services';

/** The words that several pages about billing use. */
export const BILLING_TEXTS = defineTranslations({
  pt: {
    billing: 'Faturação',
    invoices: 'Faturas',
    subscriptions: 'Subscrições',
    plans: 'Planos',
    refresh: 'Atualizar',
    clear: 'Limpar filtros',
    merchant: 'Comerciante',
    status: 'Estado',
    amountHint: 'Em meticais, por exemplo 1 250,50.',
    amountError: 'Escreva um valor exato, com duas casas decimais no máximo.',
    intervals: { MONTHLY: 'Mensal', YEARLY: 'Anual' },
    notice: 'Registo interno',
    noticeText:
      'O AlvorPay não cobra este dinheiro nem o movimenta. As faturas são um registo interno, e não documentos fiscais certificados.',
  },
  en: {
    billing: 'Billing',
    invoices: 'Invoices',
    subscriptions: 'Subscriptions',
    plans: 'Plans',
    refresh: 'Refresh',
    clear: 'Clear filters',
    merchant: 'Merchant',
    status: 'Status',
    amountHint: 'In meticais, such as 1 250.50.',
    amountError: 'Write an exact amount, with at most two decimal places.',
    intervals: { MONTHLY: 'Monthly', YEARLY: 'Yearly' },
    notice: 'Internal record',
    noticeText:
      'AlvorPay neither collects nor moves this money. Invoices are an internal record, not certified tax documents.',
  },
});
