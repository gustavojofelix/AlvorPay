import { defineTranslations } from '@alvorpay/shared/services';

export const TRANSACTIONS_TEXTS = defineTranslations({
  pt: {
    title: 'Transações',
    description: 'Todos os pagamentos, do mais recente para o mais antigo.',
    refresh: 'Atualizar',
    searchLabel: 'Referência completa',
    searchHint: 'Escreva a referência tal como a enviou, incluindo maiúsculas e minúsculas.',
    search: 'Pesquisar',
    results: (reference: string) => `Pagamentos com a referência ${reference}`,
    clear: 'Limpar pesquisa',
    page: (page: number, payments: number) =>
      `Página ${page} · ${payments} ${payments === 1 ? 'pagamento' : 'pagamentos'}`,
    noneYet: 'Ainda não há pagamentos',
    notFound: 'Nenhum pagamento com esta referência',
    notFoundDescription: 'A pesquisa só encontra a referência completa.',
  },
  en: {
    title: 'Transactions',
    description: 'Every payment, newest first.',
    refresh: 'Refresh',
    searchLabel: 'Full reference',
    searchHint: 'Type the reference exactly as you sent it, including capital letters.',
    search: 'Search',
    results: (reference) => `Payments with the reference ${reference}`,
    clear: 'Clear search',
    page: (page, payments) =>
      `Page ${page} · ${payments} ${payments === 1 ? 'payment' : 'payments'}`,
    noneYet: 'There are no payments yet',
    notFound: 'No payment has this reference',
    notFoundDescription: 'The search finds only the full reference.',
  },
});
