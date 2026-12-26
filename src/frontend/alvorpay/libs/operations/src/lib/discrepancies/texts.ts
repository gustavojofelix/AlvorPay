import { defineTranslations } from '@alvorpay/shared/services';

export const DISCREPANCIES_TEXTS = defineTranslations({
  pt: {
    title: 'Discrepâncias',
    allTitle: 'Linhas comparadas',
    description:
      'Diferenças entre o AlvorPay e os extratos dos operadores, que uma pessoa tem de explicar.',
    refresh: 'Atualizar',
    finding: 'Resultado',
    allFindings: 'Todos os resultados',
    show: 'Mostrar',
    onlyOpen: 'Só por resolver',
    everything: 'Todas as linhas',
    oneBatch: 'Só uma comparação.',
    clear: 'Limpar filtros',
    none: 'Nenhuma discrepância por resolver',
    notFound: 'Nenhuma linha com estes filtros',
  },
  en: {
    title: 'Discrepancies',
    allTitle: 'Compared lines',
    description:
      'Differences between AlvorPay and the statements of providers, which a person must explain.',
    refresh: 'Refresh',
    finding: 'Result',
    allFindings: 'Every result',
    show: 'Show',
    onlyOpen: 'Only to resolve',
    everything: 'Every line',
    oneBatch: 'One comparison only.',
    clear: 'Clear filters',
    none: 'No discrepancy to resolve',
    notFound: 'No line matches these filters',
  },
});
