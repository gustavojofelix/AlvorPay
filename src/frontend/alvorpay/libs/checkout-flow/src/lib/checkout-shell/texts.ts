import { defineTranslations } from '@alvorpay/shared/services';

export const SHELL_TEXTS = defineTranslations({
  pt: {
    titles: {
      pay: 'Pagamento',
      pending: 'Pagamento em curso',
      success: 'Pagamento concluído',
      failed: 'Pagamento não concluído',
    },
    order: 'Resumo da compra',
    reference: 'Referência',
    deadline: 'Pague até',
    loading: 'A carregar o pagamento',
    closed: 'Este pagamento já não está disponível',
    closedDescription: 'O prazo pode ter terminado. Peça uma nova ligação ao comerciante.',
    back: (merchant: string) => `Voltar a ${merchant}`,
  },
  en: {
    titles: {
      pay: 'Payment',
      pending: 'Payment in progress',
      success: 'Payment complete',
      failed: 'Payment not completed',
    },
    order: 'Order summary',
    reference: 'Reference',
    deadline: 'Pay by',
    loading: 'Loading the payment',
    closed: 'This payment is no longer available',
    closedDescription: 'It may have expired. Ask the merchant for a new link.',
    back: (merchant) => `Return to ${merchant}`,
  },
});
