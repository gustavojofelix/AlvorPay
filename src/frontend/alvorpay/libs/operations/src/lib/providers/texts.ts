import { defineTranslations } from '@alvorpay/shared/services';

export const PROVIDERS_TEXTS = defineTranslations({
  pt: {
    title: 'Operadores',
    description: 'Quem processa os pagamentos, o que está ligado e o que falta.',
    refresh: 'Atualizar',
    noneRealTitle: 'Nenhum operador real está ligado',
    noneReal:
      'O AlvorPay só tem um operador simulado, para testes, que não movimenta dinheiro. As ligações à M-Pesa, à e-Mola e aos cartões dependem de contratos e de documentação técnica.',
    routes: (days: number) => `Últimos ${days} dias`,
    routesDescription:
      'Para onde vai cada método agora, e o que aconteceu aos pagamentos criados nestes dias.',
  },
  en: {
    title: 'Providers',
    description: 'Who processes payments, what is connected, and what is missing.',
    refresh: 'Refresh',
    noneRealTitle: 'No real provider is connected',
    noneReal:
      'AlvorPay has only a simulated provider, for tests, which moves no money. Connecting M-Pesa, e-Mola and cards depends on contracts and technical documentation.',
    routes: (days) => `Last ${days} days`,
    routesDescription:
      'Where each method goes now, and what became of the payments created in these days.',
  },
});
