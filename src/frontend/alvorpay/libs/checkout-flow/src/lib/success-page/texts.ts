import { defineTranslations } from '@alvorpay/shared/services';

export const SUCCESS_TEXTS = defineTranslations({
  pt: {
    heading: 'Pagamento concluído',
    description: (amount: string, merchant: string) =>
      `O pagamento de ${amount} a ${merchant} foi confirmado.`,
    method: 'Meio de pagamento',
    date: 'Data',
    id: 'ID do pagamento',
  },
  en: {
    heading: 'Payment complete',
    description: (amount, merchant) => `The payment of ${amount} to ${merchant} is confirmed.`,
    method: 'Payment method',
    date: 'Date',
    id: 'Payment ID',
  },
});
