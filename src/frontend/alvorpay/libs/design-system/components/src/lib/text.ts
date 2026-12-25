import { defineTranslations } from '@alvorpay/shared/services';

/** Words that belong to the components themselves. Everything else comes from the caller. */
export const COMPONENTS_TEXT = defineTranslations({
  pt: {
    breadcrumbs: 'Localização',
    cancel: 'Cancelar',
    clearSearch: 'Limpar pesquisa',
    close: 'Fechar',
    copied: 'Copiado',
    copy: (what: string) => `Copiar: ${what}`,
    copyFailed: 'Selecione o texto e copie-o',
    hidePassword: 'Ocultar palavra-passe',
    loading: 'A carregar',
    nextPage: 'Página seguinte',
    notifications: 'Avisos',
    pagination: 'Paginação',
    previousPage: 'Página anterior',
    showPassword: 'Mostrar palavra-passe',
  },
  en: {
    breadcrumbs: 'Breadcrumbs',
    cancel: 'Cancel',
    clearSearch: 'Clear search',
    close: 'Close',
    copied: 'Copied',
    copy: (what) => `Copy: ${what}`,
    copyFailed: 'Select the text and copy it',
    hidePassword: 'Hide password',
    loading: 'Loading',
    nextPage: 'Next page',
    notifications: 'Notifications',
    pagination: 'Pagination',
    previousPage: 'Previous page',
    showPassword: 'Show password',
  },
});
