import { defineTranslations } from '@alvorpay/shared/services';

export const PENDING_TEXTS = defineTranslations({
  pt: {
    sending: 'A enviar o seu pedido',
    processing: 'À espera da confirmação',
    confirm: (method: string) =>
      `Se receber um pedido ${method} no telemóvel, confirme-o lá. Nunca escreva o PIN nesta página.`,
    automatic: 'O resultado aparece aqui assim que o soubermos. Entretanto, não pague outra vez.',
    slow: 'Está a demorar mais do que o habitual',
    slowDescription:
      'O valor pode já ter sido cobrado, por isso não pague outra vez. Pode fechar esta página e voltar a este endereço mais tarde para ver o resultado.',
    disconnected: 'Não conseguimos saber o estado do pagamento. Continuamos a tentar.',
  },
  en: {
    sending: 'Sending your request',
    processing: 'Waiting for confirmation',
    confirm: (method) =>
      `If you receive a ${method} request on your phone, confirm it there. Never enter your PIN on this page.`,
    automatic: 'The result appears here as soon as we know it. Do not pay again in the meantime.',
    slow: 'This is taking longer than usual',
    slowDescription:
      'You may already have been charged, so do not pay again. You can close this page and return to this address later to see the result.',
    disconnected: 'We could not check the payment. We are still trying.',
  },
});
