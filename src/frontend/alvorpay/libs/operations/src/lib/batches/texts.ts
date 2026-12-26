import { defineTranslations } from '@alvorpay/shared/services';

export const BATCHES_TEXTS = defineTranslations({
  pt: {
    title: 'Reconciliação',
    description: 'A comparação dos pagamentos de cada dia com os extratos dos operadores.',
    refresh: 'Atualizar',
    discrepancies: 'Ver discrepâncias',
    report: 'Ver relatório',
    days: 'Dias comparados',
    provider: 'Operador',
    allProviders: 'Todos os operadores',
    status: 'Estado',
    allStatuses: 'Todos os estados',
    clear: 'Limpar filtros',
    none: 'Ainda não foi comparado nenhum dia',
    notFound: 'Nenhuma comparação com estes filtros',
  },
  en: {
    title: 'Reconciliation',
    description: 'The payments of each day compared with the statements of the providers.',
    refresh: 'Refresh',
    discrepancies: 'See discrepancies',
    report: 'See report',
    days: 'Days compared',
    provider: 'Provider',
    allProviders: 'Every provider',
    status: 'Status',
    allStatuses: 'Every status',
    clear: 'Clear filters',
    none: 'No day has been compared yet',
    notFound: 'No comparison matches these filters',
  },
});
