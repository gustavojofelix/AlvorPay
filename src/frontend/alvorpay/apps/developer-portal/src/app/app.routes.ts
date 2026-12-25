import { Routes } from '@angular/router';
import { defineTranslations } from '@alvorpay/shared/services';
import { PlannedPage } from '@alvorpay/shared/ui';

/** The pages arrive in a later phase. See docs/frontend/frontend-architecture.md. */
export const appRoutes: Routes = [
  {
    path: '**',
    component: PlannedPage,
    data: {
      text: defineTranslations({
        pt: { title: 'Portal do programador' },
        en: { title: 'Developer portal' },
      }),
    },
  },
];
