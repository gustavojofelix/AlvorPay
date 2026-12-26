import { defineTranslations } from '@alvorpay/shared/services';

export const REPORTS_TEXTS = defineTranslations({
  pt: {
    title: 'Relatórios',
    description: 'Os totais de um período, contados em dias de Maputo.',
    application: 'Aplicação',
    allApplications: 'Todas',
    collected: 'Cobrado',
    refunded: 'Reembolsado',
    payments: 'Pagamentos',
    successRate: 'Taxa de sucesso',
    methods: 'Por método',
    method: 'Método',
    paid: 'Pagos',
    statuses: 'Por estado',
    note: 'O valor cobrado é o que os operadores confirmaram. Não significa que o dinheiro já chegou à sua conta. O reembolsado conta os reembolsos concluídos no período, mesmo de pagamentos anteriores.',
  },
  en: {
    title: 'Reports',
    description: 'The totals of a period, counted in Maputo days.',
    application: 'Application',
    allApplications: 'All',
    collected: 'Collected',
    refunded: 'Refunded',
    payments: 'Payments',
    successRate: 'Success rate',
    methods: 'By method',
    method: 'Method',
    paid: 'Paid',
    statuses: 'By status',
    note: 'The amount collected is what the providers confirmed. It does not mean that the money has reached your account. The amount refunded counts refunds that finished in the period, also of earlier payments.',
  },
});
