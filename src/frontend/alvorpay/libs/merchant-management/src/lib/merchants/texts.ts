import { defineTranslations } from '@alvorpay/shared/services';

export const MERCHANTS_TEXTS = defineTranslations({
  pt: {
    title: 'Comerciantes',
    description: 'As empresas que recebem pagamentos com o AlvorPay.',
    register: 'Registar comerciante',
    name: 'Nome',
    nameHint: 'Começa ativo, mas sem métodos de pagamento até os ativar.',
    notVerified:
      'O registo não verifica a empresa. Ainda não está decidido que documentos são exigidos por lei.',
    registered: 'Comerciante registado.',
    search: 'Pesquisar',
    searchLabel: 'Nome do comerciante',
    status: 'Estado',
    all: 'Todos os estados',
    methods: 'Métodos',
    noMethods: 'Nenhum',
    createdAt: 'Registado em',
    clear: 'Limpar filtros',
    none: 'Ainda não há comerciantes',
    notFound: 'Nenhum comerciante com estes filtros',
  },
  en: {
    title: 'Merchants',
    description: 'The businesses that collect payments through AlvorPay.',
    register: 'Register merchant',
    name: 'Name',
    nameHint: 'It starts active, but without payment methods until you enable them.',
    notVerified:
      'Registering does not check the business. Which documents the law requires is still undecided.',
    registered: 'Merchant registered.',
    search: 'Search',
    searchLabel: 'Merchant name',
    status: 'Status',
    all: 'Every status',
    methods: 'Methods',
    noMethods: 'None',
    createdAt: 'Registered on',
    clear: 'Clear filters',
    none: 'There are no merchants yet',
    notFound: 'No merchant matches these filters',
  },
});
