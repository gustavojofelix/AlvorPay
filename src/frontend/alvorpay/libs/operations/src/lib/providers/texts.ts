import { defineTranslations } from '@alvorpay/shared/services';

export const PROVIDERS_TEXTS = defineTranslations({
  pt: {
    title: 'Operadores',
    description: 'Para onde vão os pagamentos de cada método, e o que lhes aconteceu.',
    refresh: 'Atualizar',
    noneRealTitle: 'Nenhum operador real está ligado',
    noneReal:
      'O AlvorPay só tem um operador simulado, para testes, que não movimenta dinheiro. As ligações à M-Pesa, à e-Mola e aos cartões dependem de contratos e de documentação técnica.',
    routes: (days: number) => `Últimos ${days} dias`,
    noHealth:
      'Os resultados são dos pagamentos criados nestes dias. O AlvorPay ainda não mede se um operador está em baixo.',
    method: 'Método',
    provider: 'Operador',
    mock: 'Simulado',
    noProvider: 'Sem operador',
    statusQuery: 'Consulta de estado',
    yes: 'Sim',
    no: 'Não',
    succeeded: 'Pagos',
    failed: 'Sem cobrança',
    open: 'Em curso',
  },
  en: {
    title: 'Providers',
    description: 'Where the payments of each method go, and what became of them.',
    refresh: 'Refresh',
    noneRealTitle: 'No real provider is connected',
    noneReal:
      'AlvorPay has only a simulated provider, for tests, which moves no money. Connecting M-Pesa, e-Mola and cards depends on contracts and technical documentation.',
    routes: (days) => `Last ${days} days`,
    noHealth:
      'The results are those of payments created in these days. AlvorPay does not measure yet whether a provider is down.',
    method: 'Method',
    provider: 'Provider',
    mock: 'Simulated',
    noProvider: 'No provider',
    statusQuery: 'Status query',
    yes: 'Yes',
    no: 'No',
    succeeded: 'Paid',
    failed: 'Not charged',
    open: 'In progress',
  },
});
