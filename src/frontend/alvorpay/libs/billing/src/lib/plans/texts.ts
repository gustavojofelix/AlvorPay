import { defineTranslations } from '@alvorpay/shared/services';

export const PLANS_TEXTS = defineTranslations({
  pt: {
    description: 'O preço de um plano nunca muda. Para outro preço, crie outro plano.',
    name: 'Plano',
    interval: 'Período',
    price: 'Preço sem imposto',
    tax: 'Imposto',
    state: 'Estado',
    available: 'Disponível',
    retired: 'Retirado',
    actions: 'Ações',
    retire: 'Retirar',
    retireOf: (name: string) => `Retirar ${name}`,
    retireTitle: (name: string) => `Retirar o plano ${name}?`,
    retireWarning:
      'Deixa de aceitar subscrições novas. As que já existem continuam. Não pode ser desfeito.',
    done: 'Plano retirado.',
    none: 'Ainda não há planos',
  },
  en: {
    description: 'The price of a plan never changes. For another price, create another plan.',
    name: 'Plan',
    interval: 'Period',
    price: 'Price without tax',
    tax: 'Tax',
    state: 'Status',
    available: 'Available',
    retired: 'Retired',
    actions: 'Actions',
    retire: 'Retire',
    retireOf: (name) => `Retire ${name}`,
    retireTitle: (name) => `Retire the plan ${name}?`,
    retireWarning:
      'It accepts no new subscriptions. Existing ones continue. This cannot be undone.',
    done: 'Plan retired.',
    none: 'There are no plans yet',
  },
});
