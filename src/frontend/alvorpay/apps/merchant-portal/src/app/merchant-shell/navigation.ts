import { IconName } from '@alvorpay/design-system/icons';
import { defineTranslations } from '@alvorpay/shared/services';

export const NAVIGATION_TEXTS = defineTranslations({
  pt: {
    dashboard: 'Painel',
    transactions: 'Transações',
    refunds: 'Reembolsos',
    reports: 'Relatórios',
    integration: 'Integração',
    applications: 'Aplicações',
    apiKeys: 'Chaves de API',
    webhooks: 'Webhooks',
    business: 'Empresa',
    team: 'Equipa',
    settings: 'Definições',
  },
  en: {
    dashboard: 'Dashboard',
    transactions: 'Transactions',
    refunds: 'Refunds',
    reports: 'Reports',
    integration: 'Integration',
    applications: 'Applications',
    apiKeys: 'API keys',
    webhooks: 'Webhooks',
    business: 'Business',
    team: 'Team',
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
      { text: 'refunds', icon: 'refunds', link: '/refunds' },
      { text: 'reports', icon: 'reports', link: '/reports' },
    ],
  },
  {
    heading: 'integration',
    items: [
      { text: 'applications', icon: 'applications', link: '/applications' },
      { text: 'apiKeys', icon: 'apiKey', link: '/api-keys' },
      { text: 'webhooks', icon: 'webhooks', link: '/webhooks' },
    ],
  },
  {
    heading: 'business',
    items: [
      { text: 'team', icon: 'team', link: '/team' },
      { text: 'settings', icon: 'settings', link: '/settings' },
    ],
  },
];
