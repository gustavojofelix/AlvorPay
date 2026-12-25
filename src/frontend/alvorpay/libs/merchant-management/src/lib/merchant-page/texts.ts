import { defineTranslations } from '@alvorpay/shared/services';

export const MERCHANT_PAGE_TEXTS = defineTranslations({
  pt: {
    title: 'Comerciante',
    merchants: 'Comerciantes',
    information: 'Informação',
    status: 'Estado',
    id: 'ID do comerciante',
    createdAt: 'Registado em',
    updatedAt: 'Última alteração',
    transactions: 'Ver transações',
    audit: 'Ver registo de auditoria',
    suspended:
      'Este comerciante não pode iniciar novos pagamentos. Os existentes continuam visíveis e podem ainda ser concluídos.',
    suspend: 'Suspender',
    suspendTitle: (name: string) => `Suspender ${name}?`,
    suspendWarning:
      'O comerciante deixa logo de poder iniciar pagamentos. Os que já existem podem ainda ser concluídos, e as chaves de API continuam a poder consultá-los.',
    wasSuspended: 'Comerciante suspenso.',
    activate: 'Reativar',
    activateTitle: (name: string) => `Reativar ${name}?`,
    activateWarning: 'O comerciante volta a poder iniciar pagamentos com os métodos ativos.',
    wasActivated: 'Comerciante reativado.',
    all: 'Ver todos os comerciantes',
  },
  en: {
    title: 'Merchant',
    merchants: 'Merchants',
    information: 'Information',
    status: 'Status',
    id: 'Merchant ID',
    createdAt: 'Registered on',
    updatedAt: 'Last changed',
    transactions: 'See transactions',
    audit: 'See audit log',
    suspended:
      'This merchant cannot start new payments. Existing ones stay visible and may still complete.',
    suspend: 'Suspend',
    suspendTitle: (name) => `Suspend ${name}?`,
    suspendWarning:
      'The merchant can no longer start payments, from this moment. Those that exist may still complete, and API keys can still read them.',
    wasSuspended: 'Merchant suspended.',
    activate: 'Reactivate',
    activateTitle: (name) => `Reactivate ${name}?`,
    activateWarning: 'The merchant can start payments again with the enabled methods.',
    wasActivated: 'Merchant reactivated.',
    all: 'See all merchants',
  },
});
