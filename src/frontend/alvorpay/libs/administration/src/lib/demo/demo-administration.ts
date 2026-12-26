import { Injectable, InjectionToken, inject } from '@angular/core';
import { Observable, defer, delay, of } from 'rxjs';
import { OPEN_STATUSES, PaymentEvent, PaymentMethod, toPayment } from '@alvorpay/payments';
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
  MerchantApplicationStatus,
  MerchantMember,
  MerchantStatus,
  PaymentLimits,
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
import { MAX_RESOLUTION_LENGTH, PaymentReview } from '../monitoring/payment-review';
import { MOCK_PROVIDER } from '../providers/payment-provider';
import { demoAudit, demoAuditId } from './demo-audit';
import { DEMO_CURRENCY, demoMerchants } from './demo-merchants';
import { newestFirst, pageOf } from './demo-pages';
import { demoReviews } from './demo-reviews';

export const DEMO_ADMINISTRATION_DELAY = new InjectionToken<number>('DEMO_ADMINISTRATION_DELAY');

const DAYS_OF_HISTORY = 60;
/** Reviews are invented for the payments of these last days. */
const DAYS_WITH_REVIEWS = 7;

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
  private allMembers: readonly (MerchantMember & { readonly merchantId: string })[] =
    this.examples.flatMap(({ members }) => members);
  private audit: readonly AuditEntry[] = demoAudit(this.examples);
  private reviews: readonly OpenReview[] | null = null;

  merchants({
    name,
    status,
    verification,
    ...page
  }: MerchantQuery): Observable<CursorPage<Merchant>> {
    return this.answer(() => {
      const part = name?.trim().toLocaleLowerCase('pt') ?? '';
      return newestFirst(
        this.allMerchants.filter(
          (merchant) =>
            merchant.name.toLocaleLowerCase('pt').includes(part) &&
            (!status || merchant.status === status) &&
            (!verification || merchant.verification === verification),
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
        verification: 'NOT_SUBMITTED',
        verificationNote: null,
        paymentMethods: [],
        currencies: [DEMO_CURRENCY],
        profile: {
          legalName: null,
          taxNumber: null,
          address: null,
          website: null,
          contactName: null,
          contactEmail: null,
          contactPhone: null,
          isComplete: false,
        },
        limits: { minAmount: null, maxAmount: null, dailyAmount: null },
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

  changeLimits(id: string, limits: PaymentLimits): Observable<void> {
    return this.answer(() => {
      const [min, max, daily] = [limits.minAmount, limits.maxAmount, limits.dailyAmount].map(
        (limit) => limit?.amount ?? null,
      );
      const isAscending = [min, max, daily]
        .filter((amount) => amount !== null)
        .every((amount, index, all) => amount > 0 && (index === 0 || all[index - 1] <= amount));
      if (!isAscending) {
        throw new ApiError('invalid', 'INVALID_LIMITS');
      }
      this.record('merchant.limits-changed', 'merchant', id, this.change(id, { limits }));
    });
  }

  decideVerification(id: string, accepted: boolean, note: string | null): Observable<void> {
    return this.answer(() => {
      if (this.find(id).verification !== 'SUBMITTED') {
        throw new ApiError('conflict', 'VERIFICATION_NOT_REQUESTED');
      }
      if (!accepted && !note?.trim()) {
        throw new ApiError('invalid', 'INVALID_NOTE');
      }
      const merchant = this.change(id, {
        verification: accepted ? 'VERIFIED' : 'REJECTED',
        verificationNote: accepted ? null : note,
      });
      const action = accepted ? 'merchant.verified' : 'merchant.verification-rejected';
      this.record(action, 'merchant', id, merchant);
    });
  }

  inviteOwner(id: string, { name, email }: { name: string; email: string }): Observable<void> {
    return this.answer(() => {
      const merchant = this.find(id);
      if (this.allMembers.some((member) => member.merchantId === id && member.email === email)) {
        throw new ApiError('conflict', 'ALREADY_MEMBER');
      }
      const member = {
        id: `demo-member-${this.allMembers.length + 1}`,
        merchantId: id,
        name: checkedName(name),
        email,
        role: 'OWNER',
        status: 'INVITED' as const,
        addedAt: this.clock.now().toISOString(),
      };
      this.allMembers = [...this.allMembers, member];
      this.record('member.added', 'user', member.id, merchant);
    });
  }

  members(id: string): Observable<readonly MerchantMember[]> {
    return this.answer(() => this.allMembers.filter(({ merchantId }) => merchantId === id));
  }

  changeApplicationStatus(id: string, status: MerchantApplicationStatus): Observable<void> {
    return this.answer(() => {
      const application = this.allApplications.find((candidate) => candidate.id === id);
      if (!application) {
        throw new ApiError('not-found', 'APPLICATION_NOT_FOUND');
      }
      if (application.status === status) {
        return;
      }
      this.allApplications = this.allApplications.map((item) =>
        item.id === id ? { ...item, status } : item,
      );
      const action = status === 'ACTIVE' ? 'application.activated' : 'application.deactivated';
      this.record(action, 'application', id, this.find(application.merchantId));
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
        description: null,
        status: 'ACTIVE',
        paymentMethods: [],
        activeKeys: 0,
        createdAt: this.clock.now().toISOString(),
      };
      this.allApplications = [...this.allApplications, application];
      this.record('application.registered', 'application', application.id, merchant);
      return application.id;
    });
  }

  payments(query: MonitoringQuery): Observable<CursorPage<MonitoredPayment>> {
    return this.answer(() => {
      const { cursor, limit, merchant, reference, status, method, from, to } = query;
      const found: MonitoredPayment[] = [];
      const today = this.clock.today();
      for (let age = 0; age < DAYS_OF_HISTORY && found.length <= limit; age++) {
        const day = addDays(today, -age);
        if ((from && day < from) || (to && day > to)) {
          continue;
        }
        found.push(
          ...this.paymentsOn(day).filter(
            (payment) =>
              (!cursor || payment.id < cursor) &&
              (!merchant || payment.merchantId === merchant) &&
              (!reference || payment.merchantReference === reference) &&
              (!status || payment.status === status) &&
              (!method || payment.method === method),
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
      return { ...payment, ...invisibleInLists(payment), reviews };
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

  entries({
    merchant,
    action,
    actor,
    resourceType,
    resourceId,
    from,
    to,
    ...page
  }: AuditQuery): Observable<CursorPage<AuditEntry>> {
    return this.answer(() =>
      newestFirst(
        this.audit.filter((entry) => {
          const day = dayInZone(new Date(entry.occurredAt), BUSINESS_TIME_ZONE);
          return (
            (!merchant || entry.merchant?.id === merchant) &&
            (!action || entry.action === action) &&
            (!actor || entry.actor === actor) &&
            (!resourceType || entry.resourceType === resourceType) &&
            (!resourceId || entry.resourceId === resourceId) &&
            (!from || day >= from) &&
            (!to || day <= to)
          );
        }),
        page,
      ),
    );
  }

  today(): string {
    return this.clock.today();
  }

  now(): string {
    return this.clock.now().toISOString();
  }

  everyMerchant(): readonly Merchant[] {
    return this.allMerchants;
  }

  find(id: string): Merchant {
    const merchant = this.allMerchants.find((candidate) => candidate.id === id);
    if (!merchant) {
      throw new ApiError('not-found', 'MERCHANT_NOT_FOUND');
    }
    return merchant;
  }

  private change(
    id: string,
    changes: Partial<Omit<Merchant, 'id' | 'createdAt' | 'updatedAt'>>,
  ): Merchant {
    const merchant = { ...this.find(id), ...changes, updatedAt: this.clock.now().toISOString() };
    this.allMerchants = this.allMerchants.map((item) => (item.id === id ? merchant : item));
    return merchant;
  }

  record(
    action: string,
    resourceType: string,
    resourceId: string,
    merchant: { readonly id: string; readonly name: string } | null,
    details: Readonly<Record<string, string>> | null = null,
  ): void {
    this.audit = [
      ...this.audit,
      {
        id: demoAuditId(this.audit.length),
        occurredAt: this.clock.now().toISOString(),
        merchant: merchant && { id: merchant.id, name: merchant.name },
        actor: 'DEMO-utilizador',
        origin: 'DEMO-portal',
        action,
        resourceType,
        resourceId,
        ipAddress: null,
        correlationId: null,
        details,
      },
    ];
  }

  /** Fixed at the first look, so that a review does not vanish when its payment finishes. */
  private allReviews(): readonly OpenReview[] {
    this.reviews ??= demoReviews(
      this.recentPayments(DAYS_WITH_REVIEWS),
      this.clock.now().getTime(),
    );
    return this.reviews;
  }

  /** With the present status of each payment. */
  stillOpen(): OpenReview[] {
    const present = new Map(
      this.recentPayments(DAYS_WITH_REVIEWS + 1).map((payment) => [payment.id, payment]),
    );
    return this.allReviews()
      .filter((review) => review.closedAt === null)
      .map((review) => ({ ...review, payment: present.get(review.payment.id) ?? review.payment }));
  }

  recentPayments(days: number): MonitoredPayment[] {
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

  answer<T>(create: () => T): Observable<T> {
    const answer = defer(() => of(create()));
    return this.delay > 0 ? answer.pipe(delay(this.delay)) : answer;
  }
}

/** The rest of what the details of a payment show. */
function invisibleInLists({
  amount,
  status,
  createdAt,
  updatedAt,
  failureReason,
}: MonitoredPayment) {
  const created: PaymentEvent = {
    status: 'CREATED',
    source: 'API',
    reason: null,
    occurredAt: createdAt,
  };
  const latest = { status, source: 'CALLBACK', reason: failureReason, occurredAt: updatedAt };
  return {
    description: null,
    customerName: null,
    customerEmail: null,
    expiresAt: null,
    settlementStatus: status === 'SUCCEEDED' ? ('AWAITING' as const) : ('NOT_DUE' as const),
    refunded: { amount: 0, currency: amount.currency },
    cancelRequestedAt: null,
    provider: MOCK_PROVIDER,
    events: status === 'CREATED' ? [created] : [created, latest],
    refunds: [],
  };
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
