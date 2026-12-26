import { defineTranslations } from '@alvorpay/shared/services';

export const INVOICES_TEXTS = defineTranslations({
  pt: {
    description: 'O que os comerciantes devem à Alvor pelo uso do AlvorPay.',
    number: 'Número',
    draft: 'Rascunho',
    due: 'Vence em',
    total: 'Total',
    allStatuses: 'Todos os estados',
    none: 'Ainda não há faturas',
    notFound: 'Nenhuma fatura com estes filtros',
  },
  en: {
    description: 'What merchants owe Alvor for using AlvorPay.',
    number: 'Number',
    draft: 'Draft',
    due: 'Due on',
    total: 'Total',
    allStatuses: 'Every status',
    none: 'There are no invoices yet',
    notFound: 'No invoice matches these filters',
  },
});
