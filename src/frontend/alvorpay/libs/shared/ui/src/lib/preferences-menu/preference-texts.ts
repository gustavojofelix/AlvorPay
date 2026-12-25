import { Language } from '@alvorpay/shared/constants';
import { defineTranslations } from '@alvorpay/shared/services';

export const PREFERENCE_TEXTS = defineTranslations({
  pt: {
    theme: 'Tema',
    language: 'Idioma',
    themes: { light: 'Claro', dark: 'Escuro', system: 'Igual ao sistema' },
  },
  en: {
    theme: 'Theme',
    language: 'Language',
    themes: { light: 'Light', dark: 'Dark', system: 'Same as system' },
  },
});

/** Each language is named in itself, so that anyone can find their own. */
export const LANGUAGE_NAMES: Readonly<Record<Language, string>> = {
  pt: 'Português',
  en: 'English',
};
