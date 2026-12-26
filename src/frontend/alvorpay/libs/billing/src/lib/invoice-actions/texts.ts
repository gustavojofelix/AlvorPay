import { defineTranslations } from '@alvorpay/shared/services';

export const INVOICE_ACTIONS_TEXTS = defineTranslations({
  pt: {
    issue: 'Emitir',
    issueTitle: 'Emitir esta fatura?',
    issueWarning: (total: string) =>
      `O total é ${total}. A fatura recebe um número e as linhas deixam de poder mudar.`,
    dueOn: 'Data de vencimento',
    dueOnError: 'Escolha um dia a partir de hoje.',
    issued: 'Fatura emitida.',
    pay: 'Marcar como paga',
    payTitle: 'Marcar esta fatura como paga?',
    payWarning: (total: string) =>
      `Confirme primeiro que a Alvor recebeu ${total}. O AlvorPay não verifica nem cobra este dinheiro.`,
    payNote: 'Como foi paga',
    payNoteHint: 'Por exemplo a referência da transferência.',
    paid: 'Fatura marcada como paga.',
    cancel: 'Anular fatura',
    cancelTitle: 'Anular esta fatura?',
    cancelWarning: 'Não pode ser desfeito. A fatura fica no histórico, com o número que tiver.',
    cancelNote: 'Motivo',
    cancelled: 'Fatura anulada.',
  },
  en: {
    issue: 'Issue',
    issueTitle: 'Issue this invoice?',
    issueWarning: (total) =>
      `The total is ${total}. The invoice gets a number and its lines can no longer change.`,
    dueOn: 'Due date',
    dueOnError: 'Choose a day from today on.',
    issued: 'Invoice issued.',
    pay: 'Mark as paid',
    payTitle: 'Mark this invoice as paid?',
    payWarning: (total) =>
      `Check first that Alvor received ${total}. AlvorPay neither verifies nor collects this money.`,
    payNote: 'How it was paid',
    payNoteHint: 'Such as the reference of the transfer.',
    paid: 'Invoice marked as paid.',
    cancel: 'Cancel invoice',
    cancelTitle: 'Cancel this invoice?',
    cancelWarning: 'This cannot be undone. The invoice stays on record, with any number it has.',
    cancelNote: 'Reason',
    cancelled: 'Invoice cancelled.',
  },
});
