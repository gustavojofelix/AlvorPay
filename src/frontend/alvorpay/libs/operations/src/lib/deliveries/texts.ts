import { defineTranslations } from '@alvorpay/shared/services';

export const DELIVERIES_TEXTS = defineTranslations({
  pt: {
    title: 'Entregas de webhooks',
    description:
      'O que foi enviado aos servidores dos comerciantes, do mais recente para o mais antigo.',
    refresh: 'Atualizar',
    status: 'Estado',
    allStatuses: 'Todos os estados',
    event: 'Evento',
    allEvents: 'Todos os eventos',
    paymentId: 'ID do pagamento',
    search: 'Pesquisar',
    clear: 'Limpar filtros',
    merchant: 'Comerciante',
    attempts: 'Tentativas',
    createdAt: 'Data',
    none: 'Ainda não há entregas',
    notFound: 'Nenhuma entrega com estes filtros',
  },
  en: {
    title: 'Webhook deliveries',
    description: 'What was sent to the servers of merchants, newest first.',
    refresh: 'Refresh',
    status: 'Status',
    allStatuses: 'Every status',
    event: 'Event',
    allEvents: 'Every event',
    paymentId: 'Payment ID',
    search: 'Search',
    clear: 'Clear filters',
    merchant: 'Merchant',
    attempts: 'Attempts',
    createdAt: 'Date',
    none: 'There are no deliveries yet',
    notFound: 'No delivery matches these filters',
  },
});
