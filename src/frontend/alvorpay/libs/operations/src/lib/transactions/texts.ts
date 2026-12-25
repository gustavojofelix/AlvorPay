import { defineTranslations } from '@alvorpay/shared/services';

export const TRANSACTIONS_TEXTS = defineTranslations({
  pt: {
    title: 'Transações',
    description: 'Os pagamentos de todos os comerciantes, do mais recente para o mais antigo.',
    refresh: 'Atualizar',
    reference: 'Referência completa',
    search: 'Pesquisar',
    status: 'Estado',
    all: 'Todos os estados',
    oneMerchant: 'Só um comerciante',
    clear: 'Limpar filtros',
    noneYet: 'Ainda não há pagamentos',
    notFound: 'Nenhum pagamento com estes filtros',
    notFoundDescription: 'A pesquisa só encontra a referência completa.',
  },
  en: {
    title: 'Transactions',
    description: 'The payments of every merchant, newest first.',
    refresh: 'Refresh',
    reference: 'Full reference',
    search: 'Search',
    status: 'Status',
    all: 'Every status',
    oneMerchant: 'One merchant only',
    clear: 'Clear filters',
    noneYet: 'There are no payments yet',
    notFound: 'No payment matches these filters',
    notFoundDescription: 'The search finds only the full reference.',
  },
});
