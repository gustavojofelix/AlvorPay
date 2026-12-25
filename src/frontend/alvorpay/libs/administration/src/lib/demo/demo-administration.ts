import { Injectable, InjectionToken, inject } from '@angular/core';
import { Observable, defer, delay, of } from 'rxjs';
import {
  OPEN_STATUSES,
  PAYMENT_METHODS,
  PAYMENT_STATUSES,
  PaymentMethod,
  PaymentStatus,
  toPayment,
} from '@alvorpay/payments';
import { demoPaymentsOn, demoTimeOf } from '@alvorpay/payments/demo';
import { BUSINESS_TIME_ZONE } from '@alvorpay/shared/constants';
import { ApiError, CursorPage } from '@alvorpay/shared/models';
import { Clock, PageRequest } from '@alvorpay/shared/services';
import { addDays, dayInZone } from '@alvorpay/shared/utilities';
import { AuditEntry } from '../audit/audit-entry';
import { AuditGateway, AuditQuery } from '../audit/audit-gateway';
import {
  MAX_NAME_LENGTH,
  Merchant,
  MerchantApplication,
  MerchantStatus,
} from '../merchants/merchant';
import {
  ApplicationQuery,
  MerchantAdministrationGateway,
  MerchantQuery,
} from '../merchants/merchant-administration-gateway';
import {
  MonitoredPayment,
  MonitoredPaymentDetails,
  OpenReview,
} from '../monitoring/monitored-payment';
import { MonitoringGateway, MonitoringQuery } from '../monitoring/monitoring-gateway';
import { OVERVIEW_DAYS, OperationsOverview } from '../monitoring/operations-overview';
import { MAX_RESOLUTION_LENGTH, PaymentReview } from '../monitoring/payment-review';
import { MOCK_PROVIDER, ProviderRoute } from '../monitoring/provider-route';
import { demoAudit, demoAuditId } from './demo-audit';
import { demoMerchants } from './demo-merchants';
import { demoReviews } from './demo-reviews';

export const DEMO_ADMINISTRATION_DELAY = new InjectionToken<number>('DEMO_ADMINISTRATION_DELAY');

const DAYS_OF_HISTORY = 60;
const DEAD_WEBHOOKS = 3;
/** The mock provider handles only these today. */
const ROUTED_METHODS: readonly PaymentMethod[] = ['MPESA', 'EMOLA'];

/** Follows the rules of the Merchants, Payments and Audit modules. Changes last until a reload. */
@Injectable()
export class DemoAdministration
  implements AuditGateway, MerchantAdministrationGateway, MonitoringGateway
{
  private readonly clock = inject(Clock);
  private readonly delay = inject(DEMO_ADMINISTRATION_DELAY);
  private readonly examples = demoMerchants(Date.parse(`${this.clock.today()}T00:00:00+02:00`));
  private readonly suspensions = new Map(
    this.examples.map(({ merchant, suspendedAt }) => [merchant.id, suspendedAt]),
  );
  // Oldest first. The lists read them backwards.
  private allMerchants: readonly Merchant[] = this.examples.map(({ merchant }) => merchant);
  private allApplications = this.examples.flatMap(({ applications }) => applications);
  private audit: readonly AuditEntry[] = demoAudit(this.examples);
  private reviews: readonly OpenReview[] | null = null;

  merchants({ name, status, ...page }: MerchantQuery): Observable<CursorPage<Merchant>> {
    return this.answer(() => {
      const part = name?.trim().toLocaleLowerCase('pt') ?? '';
      return newestFirst(
        this.allMerchants.filter(
          (merchant) =>
            merchant.name.toLocaleLowerCase('pt').includes(part) &&
            (!status || merchant.status === status),
        ),
        page,
      );
    });
  }

  merchant(id: string): Observable<Merchant> {
    return this.answer(() => this.find(id));
  }

  register(name: string): Observable<string> {
    return this.answer(() => {
      const now = this.clock.now().toISOString();
      const merchant: Merchant = {
        id: `demo-merchant-${this.allMerchants.length + 1}`,
        name: checkedName(name),
        status: 'ACTIVE',
        paymentMethods: [],
        createdAt: now,
        updatedAt: now,
      };
      this.allMerchants = [...this.allMerchants, merchant];
      this.record('merchant.registered', 'merchant', merchant.id, merchant);
      return merchant.id;
    });
  }

  changeStatus(id: string, status: MerchantStatus): Observable<void> {
    return this.answer(() => {
      if (this.find(id).status === status) {
        return;
      }
      const merchant = this.change(id, { status });
      const action = status === 'SUSPENDED' ? 'merchant.suspended' : 'merchant.activated';
      this.record(action, 'merchant', id, merchant);
    });
  }

  changePaymentMethod(id: string, method: PaymentMethod, enabled: boolean): Observable<void> {
    return this.answer(() => {
      const { paymentMethods } = this.find(id);
      if (paymentMethods.includes(method) === enabled) {
        return;
      }
      const merchant = this.change(id, {
        paymentMethods: enabled
          ? [...paymentMethods, method]
          : paymentMethods.filter((candidate) => candidate !== method),
      });
      const change = enabled ? 'enabled' : 'disabled';
      this.record(`merchant.payment-method-${change}:${method}`, 'merchant', id, merchant);
    });
  }

  applications({ merchant, ...page }: ApplicationQuery) {
    return this.answer(() =>
      newestFirst(
        this.allApplications.filter(({ merchantId }) => !merchant || merchantId === merchant),
        page,
      ),
    );
  }

  registerApplication(merchantId: string, name: string): Observable<string> {
    return this.answer(() => {
      const merchant = this.find(merchantId);
      if (merchant.status === 'SUSPENDED') {
        throw new ApiError('invalid', 'MERCHANT_SUSPENDED');
      }
      const count = this.allApplications.filter((item) => item.merchantId === merchantId).length;
      const application: MerchantApplication = {
        id: `${merchantId}-application-${count + 1}`,
        merchantId,
        merchantName: merchant.name,
        name: checkedName(name),
        activeKeys: 0,
        createdAt: this.clock.now().toISOString(),
      };
      this.allApplications = [...this.allApplications, application];
      this.record('application.registered', 'application', application.id, merchant);
      return application.id;
    });
  }

  overview(): Observable<OperationsOverview> {
    return this.answer(() => {
      const payments = this.recentPayments(OVERVIEW_DAYS);
      const withStatus = (status: MerchantStatus) =>
        this.allMerchants.filter((merchant) => merchant.status === status).length;
      return {
        activeMerchants: withStatus('ACTIVE'),
        suspendedMerchants: withStatus('SUSPENDED'),
        openReviews: this.stillOpen().length,
        deadWebhooks: DEAD_WEBHOOKS,
        counts: Object.fromEntries(
          PAYMENT_STATUSES.map((status) => [status, countOf(payments, [status])]),
        ) as Record<PaymentStatus, number>,
      };
    });
  }

  payments(query: MonitoringQuery): Observable<CursorPage<MonitoredPayment>> {
    return this.answer(() => {
      const { cursor, limit, merchant, reference, status } = query;
      const found: MonitoredPayment[] = [];
      const today = this.clock.today();
      for (let age = 0; age < DAYS_OF_HISTORY && found.length <= limit; age++) {
        found.push(
          ...this.paymentsOn(addDays(today, -age)).filter(
            (payment) =>
              (!cursor || payment.id < cursor) &&
              (!merchant || payment.merchantId === merchant) &&
              (!reference || payment.merchantReference === reference) &&
              (!status || payment.status === status),
          ),
        );
      }
      return pageOf(found, limit);
    });
  }

  payment(id: string): Observable<MonitoredPaymentDetails> {
    return this.answer(() => {
      const createdAt = demoTimeOf(id);
      const payment =
        createdAt &&
        this.paymentsOn(dayInZone(createdAt, BUSINESS_TIME_ZONE)).find((item) => item.id === id);
      if (!payment) {
        throw new ApiError('not-found', 'PAYMENT_NOT_FOUND');
      }
      const reviews = this.allReviews()
        .filter((review) => review.payment.id === id)
        .map(withoutPayment);
      return { ...payment, reviews };
    });
  }

  openReviews({ cursor, limit }: PageRequest): Observable<CursorPage<OpenReview>> {
    return this.answer(() =>
      pageOf(
        this.stillOpen().filter((review) => !cursor || review.id > cursor),
        limit,
      ),
    );
  }

  closeReview(reviewId: string, resolution: string): Observable<void> {
    return this.answer(() => {
      const review = this.stillOpen().find(({ id }) => id === reviewId);
      if (!review) {
        throw new ApiError('not-found', 'REVIEW_NOT_FOUND');
      }
      const text = resolution.trim();
      if (text.length === 0 || text.length > MAX_RESOLUTION_LENGTH) {
        throw new ApiError('invalid', 'INVALID_RESOLUTION');
      }
      if (OPEN_STATUSES.includes(review.payment.status)) {
        throw new ApiError('invalid', 'PAYMENT_NOT_FINISHED');
      }
      const closedAt = this.clock.now().toISOString();
      this.reviews = this.allReviews().map((candidate) =>
        candidate.id === reviewId ? { ...candidate, closedAt, resolution: text } : candidate,
      );
      const merchant = this.find(review.payment.merchantId);
      this.record('payment-review.closed', 'payment-review', reviewId, merchant);
    });
  }

  providers(): Observable<readonly ProviderRoute[]> {
    return this.answer(() => {
      const payments = this.recentPayments(OVERVIEW_DAYS);
      return PAYMENT_METHODS.map((method) => {
        const own = payments.filter((payment) => payment.method === method);
        const routed = ROUTED_METHODS.includes(method);
        return {
          method,
          provider: routed ? MOCK_PROVIDER : null,
          statusQuery: routed,
          succeeded: countOf(own, ['SUCCEEDED']),
          failed: countOf(own, ['FAILED', 'EXPIRED', 'CANCELLED']),
          open: countOf(own, OPEN_STATUSES),
        };
      });
    });
  }

  entries({ merchant, ...page }: AuditQuery): Observable<CursorPage<AuditEntry>> {
    return this.answer(() =>
      newestFirst(
        this.audit.filter((entry) => !merchant || entry.merchant?.id === merchant),
        page,
      ),
    );
  }

  private find(id: string): Merchant {
    const merchant = this.allMerchants.find((candidate) => candidate.id === id);
    if (!merchant) {
      throw new ApiError('not-found', 'MERCHANT_NOT_FOUND');
    }
    return merchant;
  }

  private change(
    id: string,
    changes: Partial<Pick<Merchant, 'status' | 'paymentMethods'>>,
  ): Merchant {
    const merchant = { ...this.find(id), ...changes, updatedAt: this.clock.now().toISOString() };
    this.allMerchants = this.allMerchants.map((item) => (item.id === id ? merchant : item));
    return merchant;
  }

  private record(action: string, resourceType: string, resourceId: string, merchant: Merchant) {
    this.audit = [
      ...this.audit,
      {
        id: demoAuditId(this.audit.length),
        occurredAt: this.clock.now().toISOString(),
        merchant: { id: merchant.id, name: merchant.name },
        actor: 'DEMO-utilizador',
        origin: 'DEMO-portal',
        action,
        resourceType,
        resourceId,
      },
    ];
  }

  /** Fixed at the first look, so that a review does not vanish when its payment finishes. */
  private allReviews(): readonly OpenReview[] {
    this.reviews ??= demoReviews(this.recentPayments(OVERVIEW_DAYS), this.clock.now().getTime());
    return this.reviews;
  }

  /** With the present status of each payment. */
  private stillOpen(): OpenReview[] {
    const present = new Map(
      this.recentPayments(OVERVIEW_DAYS + 1).map((payment) => [payment.id, payment]),
    );
    return this.allReviews()
      .filter((review) => review.closedAt === null)
      .map((review) => ({ ...review, payment: present.get(review.payment.id) ?? review.payment }));
  }

  private recentPayments(days: number): MonitoredPayment[] {
    const today = this.clock.today();
    return Array.from({ length: days }, (_, age) => this.paymentsOn(addDays(today, -age))).flat();
  }

  /** Newest first. The payments are those of the merchant portal, except cards, which have no provider. */
  private paymentsOn(day: string): MonitoredPayment[] {
    return this.examples
      .flatMap(({ merchant }) =>
        demoPaymentsOn(merchant.id, day, this.clock.now())
          .map(toPayment)
          .filter(
            (payment) =>
              merchant.paymentMethods.includes(payment.method) &&
              payment.createdAt > merchant.createdAt &&
              Date.parse(payment.createdAt) < (this.suspensions.get(merchant.id) ?? Infinity),
          )
          .map((payment) => ({
            ...payment,
            merchantId: merchant.id,
            merchantName: merchant.name,
          })),
      )
      .sort((a, b) => b.id.localeCompare(a.id));
  }

  private answer<T>(create: () => T): Observable<T> {
    const answer = defer(() => of(create()));
    return this.delay > 0 ? answer.pipe(delay(this.delay)) : answer;
  }
}

function countOf(payments: readonly MonitoredPayment[], statuses: readonly PaymentStatus[]) {
  return payments.filter((payment) => statuses.includes(payment.status)).length;
}

function withoutPayment({ payment: _, ...review }: OpenReview): PaymentReview {
  return review;
}

function checkedName(name: string): string {
  const trimmed = name.trim();
  if (trimmed.length === 0 || trimmed.length > MAX_NAME_LENGTH) {
    throw new ApiError('invalid', 'VALIDATION_FAILED');
  }
  return trimmed;
}

function pageOf<T extends { readonly id: string }>(
  found: readonly T[],
  limit: number,
): CursorPage<T> {
  const items = found.slice(0, limit);
  return { items, nextCursor: found.length > limit ? items[items.length - 1].id : null };
}

/** Takes rows that are oldest first. The cursor is the ID of the last row shown. */
function newestFirst<T extends { readonly id: string }>(
  oldestFirst: readonly T[],
  { cursor, limit }: PageRequest,
): CursorPage<T> {
  const rows = [...oldestFirst].reverse();
  const start = cursor ? rows.findIndex((row) => row.id === cursor) + 1 : 0;
  return pageOf(rows.slice(start), limit);
}
