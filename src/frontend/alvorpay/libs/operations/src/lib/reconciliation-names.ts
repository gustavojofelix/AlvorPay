import { defineTranslations } from '@alvorpay/shared/services';

/** The words that every page about reconciliation uses. */
export const RECONCILIATION_NAMES = defineTranslations({
  pt: {
    reconciliation: 'Reconciliação',
    simulated: 'Simulado',
    simulatedWarning:
      'Os extratos vêm do operador simulado. Nenhum dinheiro real foi comparado aqui.',
    kinds: { COLLECTION: 'Cobrança', REFUND: 'Reembolso' },
    findings: {
      MATCHED: 'Confere',
      MISSING_AT_PROVIDER: 'Falta no operador',
      UNEXPECTED: 'Desconhecido no AlvorPay',
      DUPLICATE: 'Repetido no extrato',
      AMOUNT_MISMATCH: 'Valor diferente',
      STATUS_MISMATCH: 'Estado diferente',
      REFERENCE_MISMATCH: 'Referência diferente',
    },
    expected: 'No AlvorPay',
    reported: 'No operador',
  },
  en: {
    reconciliation: 'Reconciliation',
    simulated: 'Simulated',
    simulatedWarning:
      'The statements come from the simulated provider. No real money was compared here.',
    kinds: { COLLECTION: 'Collection', REFUND: 'Refund' },
    findings: {
      MATCHED: 'Matches',
      MISSING_AT_PROVIDER: 'Missing at the provider',
      UNEXPECTED: 'Unknown to AlvorPay',
      DUPLICATE: 'Repeated in the statement',
      AMOUNT_MISMATCH: 'Different amount',
      STATUS_MISMATCH: 'Different status',
      REFERENCE_MISMATCH: 'Different reference',
    },
    expected: 'At AlvorPay',
    reported: 'At the provider',
  },
});
