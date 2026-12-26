import { defineTranslations } from '@alvorpay/shared/services';

export const ENDPOINT_TEXTS = defineTranslations({
  pt: {
    title: 'Endereço',
    noneDescription: 'Esta aplicação ainda não recebe webhooks. Indique onde os quer receber.',
    address: 'Endereço do seu servidor',
    addressHint:
      'Tem de usar https e um nome de domínio público, como https://loja.example/webhooks.',
    addressError:
      'Use um endereço https com um nome de domínio público, sem nome de utilizador nem #, até 500 caracteres.',
    register: 'Registar endereço',
    createdAt: 'Registado em',
    status: 'Estado',
    statuses: { ACTIVE: 'Ativo', PAUSED: 'Em pausa' },
    events: 'Eventos',
    eventsError: 'Escolha pelo menos um evento.',
    edit: 'Alterar endereço e eventos',
    save: 'Guardar alterações',
    saved: 'Alterações guardadas.',
    pause: 'Pausar',
    resume: 'Retomar',
    paused: 'Em pausa. Os eventos ficam à espera.',
    resumed: 'Os eventos voltam a ser enviados.',
    noneReadOnly: 'Esta aplicação ainda não recebe webhooks.',
    secrets: 'Segredos de assinatura',
    secretsDescription:
      'Servem para confirmar que um pedido veio do AlvorPay. O valor só aparece quando é criado.',
    secret: (number: number) => `Segredo ${number}`,
    secretCreatedAt: (date: string) => `Criado em ${date}`,
    addSecret: 'Criar segundo segredo',
    replacing:
      'Os dois segredos assinam todos os pedidos. Mude a sua aplicação para o novo e depois revogue o antigo.',
    revoke: (number: number) => `Revogar segredo ${number}`,
    revokeTitle: 'Revogar este segredo?',
    revokeWarning:
      'O AlvorPay deixa de assinar com ele. Confirme primeiro que a sua aplicação já aceita o outro.',
    revokeConfirm: 'Revogar segredo',
    revoked: 'Segredo revogado.',
    remove: 'Remover endereço',
    removeTitle: 'Remover este endereço?',
    removeWarning:
      'A aplicação deixa de receber webhooks, e as entregas por terminar são canceladas. Isto não se pode anular.',
    removed: 'Endereço removido.',
    newSecretTitle: 'Novo segredo de assinatura',
    secretLabel: 'Segredo de assinatura',
    guide: 'Como confirmar a assinatura',
  },
  en: {
    title: 'Address',
    noneDescription: 'This application receives no webhooks yet. Say where you want them.',
    address: 'Address of your server',
    addressHint:
      'It must use https and a public domain name, such as https://shop.example/webhooks.',
    addressError:
      'Use an https address with a public domain name, no user name and no #, up to 500 characters.',
    register: 'Register address',
    createdAt: 'Registered on',
    status: 'Status',
    statuses: { ACTIVE: 'Active', PAUSED: 'Paused' },
    events: 'Events',
    eventsError: 'Choose at least one event.',
    edit: 'Change address and events',
    save: 'Save changes',
    saved: 'Changes saved.',
    pause: 'Pause',
    resume: 'Resume',
    paused: 'Paused. Events are kept waiting.',
    resumed: 'Events are sent again.',
    noneReadOnly: 'This application receives no webhooks yet.',
    secrets: 'Signing secrets',
    secretsDescription:
      'They let you check that a request came from AlvorPay. The value appears only when it is created.',
    secret: (number) => `Secret ${number}`,
    secretCreatedAt: (date) => `Created on ${date}`,
    addSecret: 'Create second secret',
    replacing:
      'Both secrets sign every request. Move your application to the new one, then revoke the old one.',
    revoke: (number) => `Revoke secret ${number}`,
    revokeTitle: 'Revoke this secret?',
    revokeWarning:
      'AlvorPay stops signing with it. First check that your application already accepts the other one.',
    revokeConfirm: 'Revoke secret',
    revoked: 'Secret revoked.',
    remove: 'Remove address',
    removeTitle: 'Remove this address?',
    removeWarning:
      'The application stops receiving webhooks, and unfinished deliveries are cancelled. This cannot be undone.',
    removed: 'Address removed.',
    newSecretTitle: 'New signing secret',
    secretLabel: 'Signing secret',
    guide: 'How to check the signature',
  },
});
