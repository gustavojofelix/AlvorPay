import { defineTranslations } from '@alvorpay/shared/services';

export const DELIVERIES_TEXTS = defineTranslations({
  pt: {
    title: 'Histórico de eventos',
    description: 'Cada evento e o que o seu servidor respondeu.',
    refresh: 'Atualizar',
    filter: 'Estado',
    all: 'Todos',
    event: 'Evento',
    payment: 'Pagamento',
    status: 'Estado',
    attempts: 'Tentativas',
    createdAt: 'Data',
    none: 'Nenhum evento',
    noneDescription: 'Os eventos aparecem aqui quando um pagamento termina.',
    noneFiltered: 'Nenhum evento com este estado',
    page: (page: number, count: number) =>
      `Página ${page} · ${count} ${count === 1 ? 'evento' : 'eventos'}`,
  },
  en: {
    title: 'Event history',
    description: 'Every event, and what your server answered.',
    refresh: 'Refresh',
    filter: 'Status',
    all: 'All',
    event: 'Event',
    payment: 'Payment',
    status: 'Status',
    attempts: 'Attempts',
    createdAt: 'Date',
    none: 'No events',
    noneDescription: 'Events appear here when a payment finishes.',
    noneFiltered: 'No events with this status',
    page: (page, count) => `Page ${page} · ${count} ${count === 1 ? 'event' : 'events'}`,
  },
});
