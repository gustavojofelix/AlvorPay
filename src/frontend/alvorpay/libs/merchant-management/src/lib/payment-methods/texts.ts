import { defineTranslations } from '@alvorpay/shared/services';

export const PAYMENT_METHODS_TEXTS = defineTranslations({
  pt: {
    title: 'Métodos de pagamento',
    description:
      'Ativar um método só dá autorização ao comerciante. Também é preciso um operador ligado.',
    providers: 'Ver operadores',
    enabled: 'Ativo',
    disabled: 'Inativo',
    enable: 'Ativar',
    disable: 'Desativar',
    enableMethod: (method: string) => `Ativar ${method}`,
    disableMethod: (method: string) => `Desativar ${method}`,
    disableTitle: (method: string) => `Desativar ${method}?`,
    disableWarning:
      'Os novos pagamentos com este método passam a ser recusados. Os que já existem continuam.',
    wasEnabled: (method: string) => `${method} ativo.`,
    wasDisabled: (method: string) => `${method} inativo.`,
  },
  en: {
    title: 'Payment methods',
    description:
      'Enabling a method only authorises the merchant. A connected provider is needed too.',
    providers: 'See providers',
    enabled: 'Enabled',
    disabled: 'Disabled',
    enable: 'Enable',
    disable: 'Disable',
    enableMethod: (method) => `Enable ${method}`,
    disableMethod: (method) => `Disable ${method}`,
    disableTitle: (method) => `Disable ${method}?`,
    disableWarning:
      'New payments with this method will be refused. Payments that already exist continue.',
    wasEnabled: (method) => `${method} enabled.`,
    wasDisabled: (method) => `${method} disabled.`,
  },
});
