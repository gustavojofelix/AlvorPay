import { IconName } from '@alvorpay/design-system/icons';
import { defineTranslations } from '@alvorpay/shared/services';

export const NAVIGATION_TEXTS = defineTranslations({
  pt: {
    area: 'Administração',
    dashboard: 'Painel',
    transactions: 'Transações',
    reviews: 'Revisões',
    providers: 'Operadores',
    reconciliation: 'Reconciliação',
    business: 'Clientes',
    merchants: 'Comerciantes',
    applications: 'Aplicações',
    billing: 'Faturação',
    platform: 'Plataforma',
    users: 'Utilizadores',
    auditLogs: 'Registo de auditoria',
    settings: 'Definições',
  },
  en: {
    area: 'Administration',
    dashboard: 'Dashboard',
    transactions: 'Transactions',
    reviews: 'Reviews',
    providers: 'Providers',
    reconciliation: 'Reconciliation',
    business: 'Customers',
    merchants: 'Merchants',
    applications: 'Applications',
    billing: 'Billing',
    platform: 'Platform',
    users: 'Users',
    auditLogs: 'Audit log',
    settings: 'Settings',
  },
});

type TextKey = keyof (typeof NAVIGATION_TEXTS)['pt'];

interface Section {
  readonly heading?: TextKey;
  readonly items: readonly {
    readonly text: TextKey;
    readonly icon: IconName;
    readonly link: string;
  }[];
}

export const NAVIGATION: readonly Section[] = [
  {
    items: [
      { text: 'dashboard', icon: 'dashboard', link: '/dashboard' },
      { text: 'transactions', icon: 'transactions', link: '/transactions' },
      { text: 'reviews', icon: 'reviews', link: '/reviews' },
      { text: 'providers', icon: 'providers', link: '/providers' },
      { text: 'reconciliation', icon: 'reconciliation', link: '/reconciliation' },
    ],
  },
  {
    heading: 'business',
    items: [
      { text: 'merchants', icon: 'merchants', link: '/merchants' },
      { text: 'applications', icon: 'applications', link: '/applications' },
      { text: 'billing', icon: 'billing', link: '/billing' },
    ],
  },
  {
    heading: 'platform',
    items: [
      { text: 'users', icon: 'team', link: '/users' },
      { text: 'auditLogs', icon: 'audit', link: '/audit-logs' },
      { text: 'settings', icon: 'settings', link: '/settings' },
    ],
  },
];
