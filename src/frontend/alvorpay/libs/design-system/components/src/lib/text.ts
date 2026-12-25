import { defineTranslations } from '@alvorpay/shared/services';

/** Words that belong to the components themselves. Everything else comes from the caller. */
export const COMPONENTS_TEXT = defineTranslations({
  pt: {
    breadcrumbs: 'Localização',
    cancel: 'Cancelar',
    clearSearch: 'Limpar pesquisa',
    close: 'Fechar',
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
    hidePassword: 'Hide password',
    loading: 'Loading',
    nextPage: 'Next page',
    notifications: 'Notifications',
    pagination: 'Pagination',
    previousPage: 'Previous page',
    showPassword: 'Show password',
  },
});
