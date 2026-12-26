import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import {
  AddInvoiceLineRequest,
  CreatePlanRequest,
  CreatedBillingResponse,
  CursorPageOfMerchantInvoice,
  CursorPageOfMerchantSubscription,
  MerchantInvoiceDetails as DetailsDto,
  MerchantInvoice as InvoiceDto,
  PlanResponse,
  MerchantSubscription as SubscriptionDto,
} from '@alvorpay/shared/api-contract';
import { CursorPage, DateRange } from '@alvorpay/shared/models';
import { Api } from '@alvorpay/shared/services';
import { knownValue } from '@alvorpay/shared/utilities';
import { toPage } from '../common/to-page';
import { toMerchantSummary } from '../merchants/http-merchant-administration';
import {
  INVOICE_STATUSES,
  Invoice,
  InvoiceDetails,
  PLAN_INTERVALS,
  Plan,
  SUBSCRIPTION_STATUSES,
  Subscription,
} from './billing';
import {
  BillingGateway,
  InvoiceQuery,
  NewInvoiceLine,
  NewPlan,
  SubscriptionQuery,
} from './billing-gateway';

const PLANS = '/admin/billing/plans';
const SUBSCRIPTIONS = '/admin/billing/subscriptions';
const INVOICES = '/admin/billing/invoices';

@Injectable()
export class HttpBilling implements BillingGateway {
  private readonly api = inject(Api);

  plans(): Observable<readonly Plan[]> {
    return this.api.get<readonly PlanResponse[]>(PLANS).pipe(map((plans) => plans.map(toPlan)));
  }

  createPlan(plan: NewPlan): Observable<void> {
    const request: CreatePlanRequest = plan;
    return this.api.post<PlanResponse>(PLANS, request).pipe(map(() => undefined));
  }

  retirePlan(id: string): Observable<void> {
    return this.api.post(`${PLANS}/${encodeURIComponent(id)}/retirement`);
  }

  subscriptions({ merchant, ...query }: SubscriptionQuery): Observable<CursorPage<Subscription>> {
    return this.api
      .get<CursorPageOfMerchantSubscription>(SUBSCRIPTIONS, { merchantId: merchant, ...query })
      .pipe(map(toPage(toSubscription)));
  }

  startSubscription(merchantId: string, planId: string, startsOn: string): Observable<void> {
    return this.api
      .post<CreatedBillingResponse>(SUBSCRIPTIONS, { merchantId, planId, startsOn })
      .pipe(map(() => undefined));
  }

  cancelSubscription(id: string): Observable<void> {
    return this.api.post(`${SUBSCRIPTIONS}/${encodeURIComponent(id)}/cancellation`);
  }

  invoices({ merchant, ...query }: InvoiceQuery): Observable<CursorPage<Invoice>> {
    return this.api
      .get<CursorPageOfMerchantInvoice>(INVOICES, { merchantId: merchant, ...query })
      .pipe(map(toPage(toInvoice)));
  }

  invoice(id: string): Observable<InvoiceDetails> {
    return this.api.get<DetailsDto>(invoicePath(id)).pipe(map(toInvoiceDetails));
  }

  draftInvoice(merchantId: string, period: DateRange): Observable<string> {
    return this.api
      .post<CreatedBillingResponse>(INVOICES, {
        merchantId,
        periodStart: period.from,
        periodEnd: period.to,
      })
      .pipe(map(({ id }) => id));
  }

  addInvoiceLine(id: string, line: NewInvoiceLine): Observable<void> {
    const request: AddInvoiceLineRequest = line;
    return this.api.post(`${invoicePath(id)}/lines`, request);
  }

  issueInvoice(id: string, dueOn: string): Observable<void> {
    return this.api.post(`${invoicePath(id)}/issue`, { dueOn });
  }

  markInvoicePaid(id: string, note: string): Observable<void> {
    return this.api.post(`${invoicePath(id)}/payment`, { note });
  }

  cancelInvoice(id: string, note: string): Observable<void> {
    return this.api.post(`${invoicePath(id)}/cancellation`, { note });
  }
}

function invoicePath(id: string): string {
  return `${INVOICES}/${encodeURIComponent(id)}`;
}

function toPlan({ priceMinorUnits, taxMinorUnits, currency, ...dto }: PlanResponse): Plan {
  return {
    ...dto,
    interval: knownValue(PLAN_INTERVALS, dto.interval),
    price: { amount: priceMinorUnits, currency },
    tax: { amount: taxMinorUnits, currency },
  };
}

function toSubscription({ merchant, subscription }: SubscriptionDto): Subscription {
  return {
    ...subscription,
    merchant: toMerchantSummary(merchant),
    plan: toPlan(subscription.plan),
    status: knownValue(SUBSCRIPTION_STATUSES, subscription.status),
  };
}

function toInvoice({ merchant, invoice }: InvoiceDto): Invoice {
  const { currency, netMinorUnits, taxMinorUnits, totalMinorUnits, ...rest } = invoice;
  return {
    ...rest,
    merchant: toMerchantSummary(merchant),
    status: knownValue(INVOICE_STATUSES, invoice.status),
    net: { amount: netMinorUnits, currency },
    tax: { amount: taxMinorUnits, currency },
    total: { amount: totalMinorUnits, currency },
  };
}

function toInvoiceDetails({ merchant, details, history }: DetailsDto): InvoiceDetails {
  const { currency } = details.invoice;
  return {
    ...toInvoice({ merchant, invoice: details.invoice }),
    lines: details.lines.map((line) => ({
      description: line.description,
      quantity: line.quantity,
      unitPrice: { amount: line.unitPriceMinorUnits, currency },
      net: { amount: line.netMinorUnits, currency },
      tax: { amount: line.taxMinorUnits, currency },
    })),
    history: history.map((event) => ({
      ...event,
      status: knownValue(INVOICE_STATUSES, event.status),
    })),
  };
}
