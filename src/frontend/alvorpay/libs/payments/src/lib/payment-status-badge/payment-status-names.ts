import { defineTranslations } from '@alvorpay/shared/services';

export const PAYMENT_STATUS_NAMES = defineTranslations({
  pt: {
    CREATED: 'Criado',
    PENDING: 'Pendente',
    PROCESSING: 'Em processamento',
    SUCCEEDED: 'Pago',
    FAILED: 'Falhado',
    EXPIRED: 'Expirado',
    CANCELLED: 'Cancelado',
  },
  en: {
    CREATED: 'Created',
    PENDING: 'Pending',
    PROCESSING: 'Processing',
    SUCCEEDED: 'Paid',
    FAILED: 'Failed',
    EXPIRED: 'Expired',
    CANCELLED: 'Cancelled',
  },
});
