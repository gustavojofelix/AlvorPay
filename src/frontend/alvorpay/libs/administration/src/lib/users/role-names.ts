import { defineTranslations } from '@alvorpay/shared/services';

/** Roles of Alvor staff and of the people of a merchant. */
export const ROLE_NAMES = defineTranslations({
  pt: {
    STAFF: {
      ADMINISTRATOR: 'Administrador',
      OPERATIONS: 'Operações',
      FINANCE: 'Finanças',
      SUPPORT: 'Apoio',
    },
    MERCHANT: {
      OWNER: 'Proprietário',
      ADMINISTRATOR: 'Administrador',
      DEVELOPER: 'Programador',
      FINANCE: 'Finanças',
      VIEWER: 'Consulta',
    },
  },
  en: {
    STAFF: {
      ADMINISTRATOR: 'Administrator',
      OPERATIONS: 'Operations',
      FINANCE: 'Finance',
      SUPPORT: 'Support',
    },
    MERCHANT: {
      OWNER: 'Owner',
      ADMINISTRATOR: 'Administrator',
      DEVELOPER: 'Developer',
      FINANCE: 'Finance',
      VIEWER: 'Viewer',
    },
  },
});
