import { PortalItem } from '@alvorpay/navigation';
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
    billing: 'Faturação',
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
    billing: 'Billing',
    settings: 'Settings',
  },
});

type TextKey = keyof (typeof NAVIGATION_TEXTS)['pt'];

interface Section {
  readonly heading?: TextKey;
  readonly items: readonly (Omit<PortalItem, 'label'> & { readonly text: TextKey })[];
}

export const NAVIGATION: readonly Section[] = [
  {
    items: [
      { text: 'dashboard', icon: 'dashboard', link: '/dashboard', permission: 'reports:read' },
      {
        text: 'transactions',
        icon: 'transactions',
        link: '/transactions',
        permission: 'payments:read',
      },
      { text: 'refunds', icon: 'refunds', link: '/refunds', permission: 'refunds:read' },
      { text: 'reports', icon: 'reports', link: '/reports', permission: 'reports:read' },
    ],
  },
  {
    heading: 'integration',
    items: [
      {
        text: 'applications',
        icon: 'applications',
        link: '/applications',
        permission: 'applications:read',
      },
      { text: 'apiKeys', icon: 'apiKey', link: '/api-keys', permission: 'credentials:read' },
      { text: 'webhooks', icon: 'webhooks', link: '/webhooks', permission: 'webhooks:read' },
    ],
  },
  {
    heading: 'business',
    items: [
      { text: 'team', icon: 'team', link: '/team', permission: 'members:read' },
      { text: 'billing', icon: 'billing', link: '/billing', permission: 'billing:read' },
      { text: 'settings', icon: 'settings', link: '/settings' },
    ],
  },
];
