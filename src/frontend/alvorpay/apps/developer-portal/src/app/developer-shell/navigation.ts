import { PortalItem } from '@alvorpay/navigation';
import { defineTranslations } from '@alvorpay/shared/services';

export const NAVIGATION_TEXTS = defineTranslations({
  pt: {
    documentation: 'Documentação',
    overview: 'Visão geral',
    quickstart: 'Primeiros passos',
    authentication: 'Autenticação',
    payments: 'Pagamentos',
    webhookGuide: 'Receber webhooks',
    apiReference: 'Referência da API',
    testing: 'Testes',
    sandbox: 'Ambiente de testes',
    sandboxTransactions: 'Transações de teste',
    logs: 'Registo de pedidos',
    configuration: 'Configuração',
    apiKeys: 'Chaves de API',
    webhooks: 'Webhooks',
  },
  en: {
    documentation: 'Documentation',
    overview: 'Overview',
    quickstart: 'Quickstart',
    authentication: 'Authentication',
    payments: 'Payments',
    webhookGuide: 'Receiving webhooks',
    apiReference: 'API reference',
    testing: 'Testing',
    sandbox: 'Sandbox',
    sandboxTransactions: 'Test transactions',
    logs: 'Request log',
    configuration: 'Configuration',
    apiKeys: 'API keys',
    webhooks: 'Webhooks',
  },
});

type TextKey = keyof (typeof NAVIGATION_TEXTS)['pt'];

interface Section {
  readonly heading: TextKey;
  readonly items: readonly (Omit<PortalItem, 'label'> & { readonly text: TextKey })[];
}

export const NAVIGATION: readonly Section[] = [
  {
    heading: 'documentation',
    items: [
      { text: 'overview', icon: 'documentation', link: '/docs', exact: true },
      { text: 'quickstart', icon: 'quickstart', link: '/docs/quickstart' },
      { text: 'authentication', icon: 'authentication', link: '/docs/authentication' },
      { text: 'payments', icon: 'payments', link: '/docs/payments' },
      { text: 'webhookGuide', icon: 'webhooks', link: '/docs/webhooks' },
      { text: 'apiReference', icon: 'apiReference', link: '/api-reference' },
    ],
  },
  {
    heading: 'testing',
    items: [
      {
        text: 'sandbox',
        icon: 'sandbox',
        link: '/sandbox',
        exact: true,
        permission: 'payments:write',
      },
      {
        text: 'sandboxTransactions',
        icon: 'transactions',
        link: '/sandbox/transactions',
        permission: 'payments:read',
      },
      { text: 'logs', icon: 'logs', link: '/logs' },
    ],
  },
  {
    heading: 'configuration',
    items: [
      { text: 'apiKeys', icon: 'apiKey', link: '/api-keys', permission: 'credentials:read' },
      { text: 'webhooks', icon: 'webhooks', link: '/webhooks', permission: 'webhooks:read' },
    ],
  },
];
