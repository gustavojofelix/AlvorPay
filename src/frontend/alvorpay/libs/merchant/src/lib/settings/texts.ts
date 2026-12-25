import { defineTranslations } from '@alvorpay/shared/services';

export const SETTINGS_TEXTS = defineTranslations({
  pt: {
    title: 'Definições',
    preferences: 'Preferências',
    preferencesDescription: 'Aplicam-se de imediato e ficam guardadas só neste navegador.',
    merchant: 'Empresa',
    account: 'A sua conta',
    readOnly: 'Ainda não é possível alterar estes dados no portal.',
    name: 'Nome',
    email: 'Email',
    status: 'Estado',
    merchantId: 'ID da empresa',
    statuses: { ACTIVE: 'Ativa', SUSPENDED: 'Suspensa' },
    suspended:
      'Esta empresa está suspensa e não pode iniciar novos pagamentos. Os existentes continuam visíveis e podem ainda ser concluídos.',
  },
  en: {
    title: 'Settings',
    preferences: 'Preferences',
    preferencesDescription: 'They apply at once and are kept only in this browser.',
    merchant: 'Business',
    account: 'Your account',
    readOnly: 'These details cannot be changed in the portal yet.',
    name: 'Name',
    email: 'Email',
    status: 'Status',
    merchantId: 'Business ID',
    statuses: { ACTIVE: 'Active', SUSPENDED: 'Suspended' },
    suspended:
      'This business is suspended and cannot start new payments. Existing ones stay visible and may still complete.',
  },
});
