import { Routes } from '@angular/router';
import { CheckoutShell } from './checkout-shell/checkout-shell';
import { FailedPage } from './failed-page/failed-page';
import { PaymentForm } from './payment-form/payment-form';
import { PendingPage } from './pending-page/pending-page';
import { SuccessPage } from './success-page/success-page';

/**
 * Not lazy, unlike the portals: a customer whose connection drops after paying must still see the
 * result, which a page that is yet to be downloaded could not show.
 */
export const CHECKOUT_ROUTES: Routes = [
  {
    path: 'checkout/:sessionId',
    component: CheckoutShell,
    children: [
      { path: '', pathMatch: 'full', component: PaymentForm },
      { path: 'pending', component: PendingPage },
      { path: 'success', component: SuccessPage },
      { path: 'failed', component: FailedPage },
    ],
  },
];
