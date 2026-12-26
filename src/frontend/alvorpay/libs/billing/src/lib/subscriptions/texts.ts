import { defineTranslations } from '@alvorpay/shared/services';

export const SUBSCRIPTIONS_TEXTS = defineTranslations({
  pt: {
    description: 'Cada subscrição cria um rascunho de fatura por período. Uma pessoa emite-o.',
    show: 'Mostrar',
    everything: 'Todas',
    onlyActive: 'Só as ativas',
    plan: 'Plano',
    since: 'Desde',
    next: 'Próxima fatura',
    endsOn: (day: string) => `Termina em ${day}`,
    actions: 'Ações',
    cancel: 'Cancelar subscrição',
    cancelOf: (name: string) => `Cancelar subscrição de ${name}`,
    cancelTitle: (name: string) => `Cancelar a subscrição de ${name}?`,
    cancelWarning:
      'Termina no fim do último período já faturado, e não cria mais faturas. As que existem não mudam. Não pode ser desfeito.',
    cancelled: 'Subscrição cancelada.',
    none: 'Ainda não há subscrições',
    notFound: 'Nenhuma subscrição com estes filtros',
  },
  en: {
    description: 'Each subscription drafts one invoice per period. A person issues it.',
    show: 'Show',
    everything: 'All',
    onlyActive: 'Only active ones',
    plan: 'Plan',
    since: 'Since',
    next: 'Next invoice',
    endsOn: (day) => `Ends on ${day}`,
    actions: 'Actions',
    cancel: 'Cancel subscription',
    cancelOf: (name) => `Cancel subscription of ${name}`,
    cancelTitle: (name) => `Cancel the subscription of ${name}?`,
    cancelWarning:
      'It ends with the last period that was invoiced, and drafts no more invoices. Existing ones stay as they are. This cannot be undone.',
    cancelled: 'Subscription cancelled.',
    none: 'There are no subscriptions yet',
    notFound: 'No subscription matches these filters',
  },
});
