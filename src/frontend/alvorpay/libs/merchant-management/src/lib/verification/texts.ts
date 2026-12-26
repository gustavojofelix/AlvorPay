import { defineTranslations } from '@alvorpay/shared/services';

export const VERIFICATION_TEXTS = defineTranslations({
  pt: {
    title: 'Verificação da empresa',
    explanations: {
      NOT_SUBMITTED: 'O comerciante ainda não pediu a verificação.',
      SUBMITTED: 'O comerciante espera uma decisão. Compare os dados abaixo com os documentos.',
      VERIFIED: 'A equipa confirmou quem é a empresa.',
      REJECTED: 'O comerciante pode corrigir os dados e pedir outra vez.',
    },
    note: 'Motivo dado ao comerciante',
    accept: 'Aceitar verificação',
    acceptTitle: (name: string) => `Aceitar a verificação de ${name}?`,
    acceptWarning: 'Aceite só depois de confirmar os dados da empresa. A decisão fica registada.',
    reject: 'Rejeitar verificação',
    rejectTitle: (name: string) => `Rejeitar a verificação de ${name}?`,
    reason: 'Motivo',
    reasonHint: 'O comerciante lê este texto. Diga o que tem de corrigir.',
    accepted: 'Empresa verificada.',
    rejected: 'Verificação rejeitada.',
  },
  en: {
    title: 'Verification of the business',
    explanations: {
      NOT_SUBMITTED: 'The merchant has not asked for verification yet.',
      SUBMITTED: 'The merchant awaits a decision. Compare the details below with the documents.',
      VERIFIED: 'Staff confirmed who the business is.',
      REJECTED: 'The merchant can correct the details and ask again.',
    },
    note: 'Reason given to the merchant',
    accept: 'Accept verification',
    acceptTitle: (name) => `Accept the verification of ${name}?`,
    acceptWarning:
      'Accept only after confirming the details of the business. The decision is recorded.',
    reject: 'Reject verification',
    rejectTitle: (name) => `Reject the verification of ${name}?`,
    reason: 'Reason',
    reasonHint: 'The merchant reads this text. Say what must be corrected.',
    accepted: 'Business verified.',
    rejected: 'Verification rejected.',
  },
});
