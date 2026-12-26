import { Injectable, inject } from '@angular/core';
import { Observable, combineLatest, map } from 'rxjs';
import {
  OPEN_STATUSES,
  PAYMENT_METHODS,
  PAYMENT_STATUSES,
  PaymentStatus,
} from '@alvorpay/payments';
import {
  BillingFigures,
  MerchantFigures,
  PaymentFigures,
  ReconciliationFigures,
  WebhookFigures,
} from '../dashboard/dashboard-figures';
import { DashboardGateway } from '../dashboard/dashboard-gateway';
import { MonitoredPayment } from '../monitoring/monitored-payment';
import { MOCK_PROVIDER } from '../providers/payment-provider';
import { DemoAdministration } from './demo-administration';
import { DemoBilling } from './demo-billing';
import { DemoDeliveries } from './demo-deliveries';
import { DEMO_ROUTED_METHODS } from './demo-providers';
import { DemoReconciliation } from './demo-reconciliation';
import { sumOf } from './demo-money';

const DAYS = 7;
const EVERYTHING = { limit: 1000 };

/** Counts what the other pages of the demonstration show, so the figures agree. */
@Injectable()
export class DemoDashboard implements DashboardGateway {
  private readonly administration = inject(DemoAdministration);
  private readonly billing = inject(DemoBilling);
  private readonly deliveries = inject(DemoDeliveries);
  private readonly reconciliation = inject(DemoReconciliation);

  paymentFigures(): Observable<PaymentFigures> {
    return this.administration.answer(() => {
      const payments = this.administration.recentPayments(DAYS);
      const paid = payments.filter(({ status }) => status === 'SUCCEEDED');
      return {
        days: DAYS,
        counts: Object.fromEntries(
          PAYMENT_STATUSES.map((status) => [status, countOf(payments, [status])]),
        ) as Record<PaymentStatus, number>,
        collected: sumOf(paid.map(({ amount }) => amount)),
        refunded: sumOf([]),
        openReviews: this.administration.stillOpen().length,
        openRefunds: 0,
        methods: PAYMENT_METHODS.map((method) => {
          const own = payments.filter((payment) => payment.method === method);
          const routed = DEMO_ROUTED_METHODS.includes(method);
          return {
            method,
            provider: routed ? MOCK_PROVIDER : null,
            statusQuery: routed,
            succeeded: countOf(own, ['SUCCEEDED']),
            failed: countOf(own, ['FAILED']),
            open: countOf(own, OPEN_STATUSES),
          };
        }),
      };
    });
  }

  merchantFigures(): Observable<MerchantFigures> {
    return this.administration.answer(() => {
      const merchants = this.administration.everyMerchant();
      return {
        active: merchants.filter(({ status }) => status === 'ACTIVE').length,
        suspended: merchants.filter(({ status }) => status === 'SUSPENDED').length,
        awaitingVerification: merchants.filter(({ verification }) => verification === 'SUBMITTED')
          .length,
      };
    });
  }

  reconciliationFigures(): Observable<ReconciliationFigures> {
    return combineLatest([
      this.reconciliation.items({ ...EVERYTHING, openOnly: true }),
      this.reconciliation.batches(EVERYTHING),
    ]).pipe(
      map(([items, batches]) => ({
        openDiscrepancies: items.items.length,
        failedDays: batches.items.filter(({ status }) => status === 'FAILED').length,
        lastCompletedAt:
          batches.items.find(({ status }) => status === 'COMPLETED')?.finishedAt ?? null,
      })),
    );
  }

  webhookFigures(): Observable<WebhookFigures> {
    return this.deliveries.deliveries(EVERYTHING).pipe(
      map(({ items }) => ({
        activeWebhooks: new Set(items.map(({ webhookId }) => webhookId)).size,
        pendingDeliveries: items.filter(({ status }) => status === 'PENDING').length,
        deadDeliveries: items.filter(({ status }) => status === 'DEAD').length,
        mostOverdueSeconds: 0,
      })),
    );
  }

  billingFigures(): Observable<BillingFigures> {
    return combineLatest([
      this.billing.subscriptions({ ...EVERYTHING, activeOnly: true }),
      this.billing.invoices(EVERYTHING),
    ]).pipe(
      map(([subscriptions, invoices]) => {
        const unpaid = invoices.items.filter(({ status }) => status === 'ISSUED');
        const today = this.administration.today();
        return {
          activeSubscriptions: subscriptions.items.length,
          drafts: invoices.items.filter(({ status }) => status === 'DRAFT').length,
          unpaid: unpaid.length,
          overdue: unpaid.filter(({ dueOn }) => dueOn !== null && dueOn < today).length,
          unpaidTotal: sumOf(unpaid.map(({ total }) => total)),
        };
      }),
    );
  }
}

function countOf(payments: readonly MonitoredPayment[], statuses: readonly PaymentStatus[]) {
  return payments.filter((payment) => statuses.includes(payment.status)).length;
}
