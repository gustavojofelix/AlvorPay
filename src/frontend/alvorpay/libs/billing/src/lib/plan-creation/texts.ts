import { defineTranslations } from '@alvorpay/shared/services';

export const PLAN_CREATION_TEXTS = defineTranslations({
  pt: {
    start: 'Criar plano',
    explanation: 'Confirme bem os valores: não podem ser alterados depois.',
    code: 'Código',
    codeHint: 'Letras maiúsculas sem acentos, números, _ e -.',
    codeError: (length: number) =>
      `Use só letras maiúsculas sem acentos, números, _ e -, até ${length} caracteres.`,
    name: 'Nome',
    nameError: (length: number) => `Escreva entre 1 e ${length} caracteres.`,
    description: 'Descrição (opcional)',
    descriptionError: (length: number) => `Escreva no máximo ${length} caracteres.`,
    interval: 'Período',
    price: 'Preço de um período, sem imposto',
    tax: 'Imposto de um período',
    taxHint: 'O valor em meticais, não uma percentagem. Escreva 0 se não houver.',
    send: 'Criar',
    done: 'Plano criado.',
  },
  en: {
    start: 'Create plan',
    explanation: 'Check the amounts well: they cannot be changed afterwards.',
    code: 'Code',
    codeHint: 'Capital letters without accents, digits, _ and -.',
    codeError: (length) =>
      `Use only capital letters without accents, digits, _ and -, up to ${length} characters.`,
    name: 'Name',
    nameError: (length) => `Write between 1 and ${length} characters.`,
    description: 'Description (optional)',
    descriptionError: (length) => `Write at most ${length} characters.`,
    interval: 'Period',
    price: 'Price of one period, without tax',
    tax: 'Tax of one period',
    taxHint: 'The amount in meticais, not a percentage. Write 0 if there is none.',
    send: 'Create',
    done: 'Plan created.',
  },
});
