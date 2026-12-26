import { defineTranslations } from '@alvorpay/shared/services';

export const REVIEW_TEXTS = defineTranslations({
  pt: {
    open: 'Aberta',
    closed: 'Fechada',
    evidence: 'O que o sistema registou',
    openedAt: 'Aberta em',
    closedAt: 'Fechada em',
    resolution: 'Conclusão',
    resolutionHint: 'Diga o que apurou e o que fez. Fica guardado com o pagamento.',
    resolutionError: (length: number) => `Escreva entre 1 e ${length} caracteres.`,
    close: 'Fechar revisão',
    done: 'Revisão fechada.',
    notAllowed: 'A sua função não permite fechar revisões.',
    notFinished:
      'Só pode fechar esta revisão quando o pagamento tiver um estado final. Até lá não se sabe onde está o dinheiro. Ainda não é possível definir o estado final à mão.',
  },
  en: {
    open: 'Open',
    closed: 'Closed',
    evidence: 'What the system recorded',
    openedAt: 'Opened on',
    closedAt: 'Closed on',
    resolution: 'Conclusion',
    resolutionHint: 'Say what you found and what you did. It is kept with the payment.',
    resolutionError: (length) => `Write between 1 and ${length} characters.`,
    close: 'Close review',
    done: 'Review closed.',
    notAllowed: 'Your role cannot close reviews.',
    notFinished:
      'You can close this review only when the payment has a final status. Until then nobody knows where the money is. A final status cannot be set by hand yet.',
  },
});
