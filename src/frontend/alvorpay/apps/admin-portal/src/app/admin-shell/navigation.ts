import { PortalItem } from '@alvorpay/navigation';
import { defineTranslations } from '@alvorpay/shared/services';

export const NAVIGATION_TEXTS = defineTranslations({
  pt: {
    area: 'Administração',
    dashboard: 'Painel',
    transactions: 'Transações',
    reviews: 'Revisões',
    providers: 'Operadores',
    reconciliation: 'Reconciliação',
    webhookDeliveries: 'Entregas de webhooks',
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
    webhookDeliveries: 'Webhook deliveries',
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
  readonly items: readonly (Omit<PortalItem, 'label'> & { readonly text: TextKey })[];
}

export const NAVIGATION: readonly Section[] = [
  {
    items: [
      {
        text: 'dashboard',
        icon: 'dashboard',
        link: '/dashboard',
        permission: 'platform:dashboard:read',
      },
      {
        text: 'transactions',
        icon: 'transactions',
        link: '/transactions',
        permission: 'platform:payments:read',
      },
      { text: 'reviews', icon: 'reviews', link: '/reviews', permission: 'platform:payments:read' },
      {
        text: 'providers',
        icon: 'providers',
        link: '/providers',
        permission: 'platform:providers:read',
      },
      {
        text: 'reconciliation',
        icon: 'reconciliation',
        link: '/reconciliation',
        permission: 'platform:reconciliation:read',
      },
      {
        text: 'webhookDeliveries',
        icon: 'webhooks',
        link: '/webhook-deliveries',
        permission: 'platform:webhooks:read',
      },
    ],
  },
  {
    heading: 'business',
    items: [
      {
        text: 'merchants',
        icon: 'merchants',
        link: '/merchants',
        permission: 'platform:merchants:read',
      },
      {
        text: 'applications',
        icon: 'applications',
        link: '/applications',
        permission: 'platform:merchants:read',
      },
      { text: 'billing', icon: 'billing', link: '/billing', permission: 'platform:billing:read' },
    ],
  },
  {
    heading: 'platform',
    items: [
      { text: 'users', icon: 'team', link: '/users', permission: 'platform:users:read' },
      { text: 'auditLogs', icon: 'audit', link: '/audit-logs', permission: 'platform:audit:read' },
      { text: 'settings', icon: 'settings', link: '/settings' },
    ],
  },
];
