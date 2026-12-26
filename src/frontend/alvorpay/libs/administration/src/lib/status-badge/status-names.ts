import { defineTranslations } from '@alvorpay/shared/services';

/** The names of every status that is shown with a badge, by what has the status. */
export const STATUS_NAMES = defineTranslations({
  pt: {
    verification: {
      NOT_SUBMITTED: 'Por pedir',
      SUBMITTED: 'À espera de decisão',
      VERIFIED: 'Verificado',
      REJECTED: 'Rejeitado',
    },
    application: { ACTIVE: 'Ativa', DISABLED: 'Desativada' },
    user: { INVITED: 'Convidado', ACTIVE: 'Ativo', DISABLED: 'Desativado' },
    delivery: {
      PENDING: 'A tentar',
      DELIVERED: 'Entregue',
      DEAD: 'Não entregue',
      CANCELLED: 'Cancelada',
    },
    batch: {
      PENDING: 'Em curso',
      COMPLETED: 'Concluída',
      FAILED: 'Falhada',
      SUPERSEDED: 'Substituída',
    },
    subscription: { ACTIVE: 'Ativa', CANCELLED: 'Cancelada' },
    invoice: { DRAFT: 'Rascunho', ISSUED: 'Emitida', PAID: 'Paga', VOID: 'Anulada' },
    health: {
      HEALTHY: 'A responder',
      DEGRADED: 'Com falhas',
      DOWN: 'Sem resposta',
      UNKNOWN: 'Sem dados',
    },
  },
  en: {
    verification: {
      NOT_SUBMITTED: 'Not requested',
      SUBMITTED: 'Awaiting a decision',
      VERIFIED: 'Verified',
      REJECTED: 'Rejected',
    },
    application: { ACTIVE: 'Active', DISABLED: 'Disabled' },
    user: { INVITED: 'Invited', ACTIVE: 'Active', DISABLED: 'Disabled' },
    delivery: {
      PENDING: 'Trying',
      DELIVERED: 'Delivered',
      DEAD: 'Not delivered',
      CANCELLED: 'Cancelled',
    },
    batch: {
      PENDING: 'Running',
      COMPLETED: 'Completed',
      FAILED: 'Failed',
      SUPERSEDED: 'Replaced',
    },
    subscription: { ACTIVE: 'Active', CANCELLED: 'Cancelled' },
    invoice: { DRAFT: 'Draft', ISSUED: 'Issued', PAID: 'Paid', VOID: 'Cancelled' },
    health: {
      HEALTHY: 'Answering',
      DEGRADED: 'With failures',
      DOWN: 'Not answering',
      UNKNOWN: 'No data',
    },
  },
});

export type StatusKind = keyof (typeof STATUS_NAMES)['pt'];
