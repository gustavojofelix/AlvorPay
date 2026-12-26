import { defineTranslations } from '@alvorpay/shared/services';

export const PORTAL_SHELL_TEXTS = defineTranslations({
  pt: {
    skip: 'Ir para o conteúdo',
    openMenu: 'Abrir menu',
    closeMenu: 'Fechar menu',
    navigation: 'Menu principal',
    merchant: (name: string) => `Comerciante: ${name}. Mudar`,
    /** The initials are what the button shows, so people who use voice control may say them. */
    account: (name: string, letters: string) => `Conta de ${name}, ${letters}`,
    staffOnly: {
      heading: 'Só para a equipa da Alvor',
      description: 'Esta conta não tem acesso à administração.',
    },
    merchantsOnly: {
      heading: 'Sem empresa associada',
      description: 'Esta conta não pertence a nenhuma empresa. Peça um convite a quem a gere.',
    },
    signIn: 'Iniciar sessão',
    signOut: 'Terminar sessão',
    signOutFailed: 'Não foi possível terminar a sessão. Continua com a sessão iniciada.',
    notifications: 'Notificações',
    noNotifications: 'Ainda não há notificações',
    notificationsPlanned: 'Os avisos sobre pagamentos e webhooks chegam numa próxima fase.',
  },
  en: {
    skip: 'Go to the content',
    openMenu: 'Open menu',
    closeMenu: 'Close menu',
    navigation: 'Main menu',
    merchant: (name) => `Merchant: ${name}. Change`,
    account: (name, letters) => `Account of ${name}, ${letters}`,
    staffOnly: {
      heading: 'For Alvor staff only',
      description: 'This account has no access to the administration.',
    },
    merchantsOnly: {
      heading: 'No business linked',
      description: 'This account belongs to no business. Ask its manager for an invitation.',
    },
    signIn: 'Sign in',
    signOut: 'Sign out',
    signOutFailed: 'Signing out failed. You are still signed in.',
    notifications: 'Notifications',
    noNotifications: 'No notifications yet',
    notificationsPlanned: 'Alerts about payments and webhooks arrive in a later phase.',
  },
});
