import { defineTranslations } from '@alvorpay/shared/services';

export const PAYMENT_FIELD_NAMES = defineTranslations({
  pt: {
    id: 'ID do pagamento',
    merchant: 'Comerciante',
    reference: 'Referência',
    amount: 'Valor',
    method: 'Método',
    customer: 'Cliente',
    status: 'Estado',
    providerReference: 'Referência do operador',
    createdAt: 'Data',
    updatedAt: 'Última atualização',
  },
  en: {
    id: 'Payment ID',
    merchant: 'Merchant',
    reference: 'Reference',
    amount: 'Amount',
    method: 'Method',
    customer: 'Customer',
    status: 'Status',
    providerReference: 'Provider reference',
    createdAt: 'Date',
    updatedAt: 'Last updated',
  },
});
