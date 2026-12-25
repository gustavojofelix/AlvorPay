import { Routes } from '@angular/router';
import { defineTranslations } from '@alvorpay/shared/services';

const loadPlannedPage = () => import('@alvorpay/shared/ui').then((f) => f.PlannedPage);

/** Nothing exists in the backend for these. Each page says what it waits for. */
export const PLANNED_PAGES: Routes = [
  {
    path: 'reconciliation',
    loadComponent: loadPlannedPage,
    data: {
      text: defineTranslations({
        pt: {
          title: 'Reconciliação',
          description:
            'Vai comparar os pagamentos com os extratos dos operadores. Ainda não temos acesso a esses extratos.',
        },
        en: {
          title: 'Reconciliation',
          description:
            'It will compare payments with the statements of the providers. We have no access to those statements yet.',
        },
      }),
    },
  },
  {
    path: 'billing',
    loadComponent: loadPlannedPage,
    data: {
      text: defineTranslations({
        pt: {
          title: 'Faturação',
          description: 'Ainda não está decidido o que o AlvorPay cobra aos comerciantes, nem como.',
        },
        en: {
          title: 'Billing',
          description: 'What AlvorPay charges merchants, and how, is still undecided.',
        },
      }),
    },
  },
  {
    path: 'users',
    loadComponent: loadPlannedPage,
    data: {
      text: defineTranslations({
        pt: {
          title: 'Utilizadores',
          description:
            'Os convites, as contas e as permissões dependem do módulo de identidade, que ainda não foi construído.',
        },
        en: {
          title: 'Users',
          description:
            'Invitations, accounts and permissions depend on the identity module, which is not built yet.',
        },
      }),
    },
  },
];
