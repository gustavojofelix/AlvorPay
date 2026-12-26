import { defineTranslations } from '@alvorpay/shared/services';

export const REPORT_TEXTS = defineTranslations({
  pt: {
    title: 'Relatório de reconciliação',
    description: (days: number) => `Os totais de um período de até ${days} dias.`,
    from: 'Desde',
    to: 'Até',
    provider: 'Operador',
    allProviders: 'Todos os operadores',
    invalidRange: (days: number) => `Escolha um período válido, de até ${days} dias.`,
    totals: 'Totais',
    days: 'Dias comparados',
    none: 'Nenhum dia deste período foi comparado',
    noTotals: 'Não houve nada para comparar',
  },
  en: {
    title: 'Reconciliation report',
    description: (days) => `The totals of a period of up to ${days} days.`,
    from: 'From',
    to: 'To',
    provider: 'Provider',
    allProviders: 'Every provider',
    invalidRange: (days) => `Choose a valid period of up to ${days} days.`,
    totals: 'Totals',
    days: 'Days compared',
    none: 'No day of this period was compared',
    noTotals: 'There was nothing to compare',
  },
});
