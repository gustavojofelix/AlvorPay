import { defineTranslations } from '@alvorpay/shared/services';

export const MERCHANT_APPLICATIONS_TEXTS = defineTranslations({
  pt: {
    title: 'Aplicações',
    description: 'As mais recentes. Cada uma é um sistema do comerciante que usa a API.',
    all: 'Ver todas',
    register: 'Registar aplicação',
    name: 'Nome da aplicação',
    registered: 'Aplicação registada.',
    suspended: 'Um comerciante suspenso não pode ter novas aplicações.',
    none: 'Este comerciante ainda não tem aplicações',
  },
  en: {
    title: 'Applications',
    description: 'The latest ones. Each is a system of the merchant that uses the API.',
    all: 'See all',
    register: 'Register application',
    name: 'Application name',
    registered: 'Application registered.',
    suspended: 'A suspended merchant cannot have new applications.',
    none: 'This merchant has no applications yet',
  },
});
