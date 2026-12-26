import { defineTranslations } from '@alvorpay/shared/services';

export const HISTORY_TEXTS = defineTranslations({
  pt: {
    title: 'Histórico',
    sources: {
      API: 'Pedido recebido',
      SUBMISSION: 'Envio ao operador',
      STATUS_CHECK: 'Consulta ao operador',
      CALLBACK: 'Aviso do operador',
      TIME_LIMIT: 'Prazo terminado',
      CANCELLATION: 'Cancelamento',
    },
  },
  en: {
    title: 'History',
    sources: {
      API: 'Request received',
      SUBMISSION: 'Sent to the provider',
      STATUS_CHECK: 'Asked the provider',
      CALLBACK: 'Notice from the provider',
      TIME_LIMIT: 'Time limit reached',
      CANCELLATION: 'Cancellation',
    },
  },
});
