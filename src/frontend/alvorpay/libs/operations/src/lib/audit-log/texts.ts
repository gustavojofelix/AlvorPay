import { defineTranslations } from '@alvorpay/shared/services';

export const AUDIT_LOG_TEXTS = defineTranslations({
  pt: {
    title: 'Registo de auditoria',
    description: 'O que a equipa da Alvor fez. Ninguém pode alterar nem apagar este registo.',
    refresh: 'Atualizar',
    date: 'Data',
    action: 'Ação',
    merchant: 'Comerciante',
    noMerchant: 'Nenhum',
    actor: 'Quem',
    origin: 'Origem',
    resource: 'Objeto',
    oneMerchant: 'Só um comerciante',
    clear: 'Ver todos',
    none: 'Ainda não há registos',
  },
  en: {
    title: 'Audit log',
    description: 'What Alvor staff did. Nobody can change or delete this record.',
    refresh: 'Refresh',
    date: 'Date',
    action: 'Action',
    merchant: 'Merchant',
    noMerchant: 'None',
    actor: 'Who',
    origin: 'Origin',
    resource: 'Object',
    oneMerchant: 'One merchant only',
    clear: 'See all',
    none: 'Nothing recorded yet',
  },
});
