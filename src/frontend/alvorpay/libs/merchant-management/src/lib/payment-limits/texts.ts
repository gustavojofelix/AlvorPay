import { defineTranslations } from '@alvorpay/shared/services';

export const PAYMENT_LIMITS_TEXTS = defineTranslations({
  pt: {
    title: 'Limites',
    description: 'Contam só para pagamentos novos.',
    edit: 'Alterar limites',
    minAmount: 'Mínimo por pagamento',
    maxAmount: 'Máximo por pagamento',
    dailyAmount: 'Máximo por dia',
    none: 'Sem limite',
    explanation: 'Em meticais, por exemplo 1 250,50. Deixe vazio para não haver limite.',
    amountError: 'Escreva um valor exato acima de zero, com duas casas decimais no máximo.',
    order: 'O mínimo não pode passar o máximo, e nenhum dos dois pode passar o máximo por dia.',
    save: 'Guardar limites',
    saved: 'Limites alterados.',
  },
  en: {
    title: 'Limits',
    description: 'They count for new payments only.',
    edit: 'Change limits',
    minAmount: 'Lowest per payment',
    maxAmount: 'Highest per payment',
    dailyAmount: 'Highest per day',
    none: 'No limit',
    explanation: 'In meticais, such as 1 250.50. Leave it empty for no limit.',
    amountError: 'Write an exact amount above zero, with at most two decimal places.',
    order: 'The lowest cannot be above the highest, and neither can be above the highest per day.',
    save: 'Save limits',
    saved: 'Limits changed.',
  },
});
