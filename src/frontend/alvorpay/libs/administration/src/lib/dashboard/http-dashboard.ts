import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { PAYMENT_METHODS, PAYMENT_STATUSES, PaymentStatus } from '@alvorpay/payments';
import {
  BillingOverviewResponse,
  MerchantCountsResponse,
  PaymentOverviewResponse,
  ReconciliationOverviewResponse,
  WebhookOverviewResponse,
} from '@alvorpay/shared/api-contract';
import { Api } from '@alvorpay/shared/services';
import { knownValue } from '@alvorpay/shared/utilities';
import {
  BillingFigures,
  MerchantFigures,
  PaymentFigures,
  ReconciliationFigures,
  WebhookFigures,
} from './dashboard-figures';
import { DashboardGateway } from './dashboard-gateway';

@Injectable()
export class HttpDashboard implements DashboardGateway {
  private readonly api = inject(Api);

  paymentFigures(): Observable<PaymentFigures> {
    return this.api.get<PaymentOverviewResponse>('/admin/dashboard/payments').pipe(
      map(({ counts, methods, ...figures }) => ({
        ...figures,
        counts: Object.fromEntries(
          PAYMENT_STATUSES.map((status) => [status, counts[status] ?? 0]),
        ) as Record<PaymentStatus, number>,
        methods: methods.map((route) => ({
          ...route,
          method: knownValue(PAYMENT_METHODS, route.method),
        })),
      })),
    );
  }

  merchantFigures(): Observable<MerchantFigures> {
    return this.api.get<MerchantCountsResponse>('/admin/dashboard/merchants');
  }

  reconciliationFigures(): Observable<ReconciliationFigures> {
    return this.api.get<ReconciliationOverviewResponse>('/admin/dashboard/reconciliation');
  }

  webhookFigures(): Observable<WebhookFigures> {
    return this.api.get<WebhookOverviewResponse>('/admin/dashboard/webhooks');
  }

  billingFigures(): Observable<BillingFigures> {
    return this.api.get<BillingOverviewResponse>('/admin/dashboard/billing').pipe(
      map(({ unpaidMinorUnits, currency, ...figures }) => ({
        ...figures,
        unpaidTotal: { amount: unpaidMinorUnits, currency },
      })),
    );
  }
}
