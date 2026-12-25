import { defineTranslations } from '@alvorpay/shared/services';

/** One text per kind of ApiError. The texts of the server are never shown. */
export const ERROR_TEXTS = defineTranslations({
  pt: {
    heading: 'Não foi possível carregar esta informação',
    retry: 'Tentar novamente',
    traceId: (id: string) => `Referência para o suporte: ${id}`,
    kinds: {
      unauthorized: 'A sua sessão terminou. Inicie sessão novamente.',
      forbidden: 'Não tem permissão para esta operação.',
      'not-found': 'Não encontrámos o que procura.',
      invalid: 'Alguns dados não são válidos. Verifique e tente novamente.',
      conflict: 'Os dados foram alterados entretanto. Atualize a página e tente novamente.',
      'rate-limited': 'Demasiados pedidos em pouco tempo. Aguarde um momento.',
      offline: 'Sem ligação ao servidor. Verifique a sua internet.',
      unavailable: 'O serviço está temporariamente indisponível. Tente dentro de momentos.',
      'not-integrated': 'Esta funcionalidade ainda não está ligada ao serviço AlvorPay.',
      unexpected: 'Ocorreu um erro inesperado. Tente novamente.',
    },
  },
  en: {
    heading: 'This information could not be loaded',
    retry: 'Try again',
    traceId: (id) => `Support reference: ${id}`,
    kinds: {
      unauthorized: 'Your session has ended. Sign in again.',
      forbidden: 'You do not have permission for this operation.',
      'not-found': 'We could not find what you are looking for.',
      invalid: 'Some of the data is not valid. Check it and try again.',
      conflict: 'The data has changed in the meantime. Refresh the page and try again.',
      'rate-limited': 'Too many requests in a short time. Wait a moment.',
      offline: 'The server cannot be reached. Check your internet connection.',
      unavailable: 'The service is temporarily unavailable. Try again shortly.',
      'not-integrated': 'This feature is not connected to the AlvorPay service yet.',
      unexpected: 'Something unexpected went wrong. Try again.',
    },
  },
});
