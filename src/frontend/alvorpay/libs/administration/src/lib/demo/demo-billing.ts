import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiError, CursorPage, DateRange } from '@alvorpay/shared/models';
import { addDays } from '@alvorpay/shared/utilities';
import {
  Invoice,
  InvoiceDetails,
  InvoiceLine,
  InvoiceStatus,
  Plan,
  Subscription,
} from '../billing/billing';
import {
  BillingGateway,
  InvoiceQuery,
  NewInvoiceLine,
  NewPlan,
  SubscriptionQuery,
} from '../billing/billing-gateway';
import { MerchantSummary } from '../merchants/merchant';
import { DemoAdministration } from './demo-administration';
import { metical, sumOf } from './demo-money';
import { newestFirst } from './demo-pages';

const ACTOR = 'DEMO-utilizador';

/** Follows the rules of the Billing module. Every plan and price is invented. */
@Injectable()
export class DemoBilling implements BillingGateway {
  private readonly administration = inject(DemoAdministration);
  private readonly today = this.administration.today();
  // Oldest first.
  private allPlans: readonly Plan[] = [
    {
      id: 'demo-plan-1',
      code: 'EXEMPLO',
      name: 'Plano Exemplo',
      description: 'Um plano inventado para a demonstração.',
      interval: 'MONTHLY',
      price: metical(100_000),
      tax: metical(16_000),
      isRetired: false,
      createdAt: '2026-01-05T08:00:00Z',
    },
  ];
  private allSubscriptions: readonly Subscription[] = [
    {
      id: 'demo-subscription-1',
      merchant: this.summary('demo-merchant-1'),
      plan: this.allPlans[0],
      status: 'ACTIVE',
      startsOn: addDays(this.today, -40),
      nextInvoiceOn: addDays(this.today, 20),
      endsOn: null,
      createdAt: `${addDays(this.today, -40)}T08:00:00Z`,
      cancelledAt: null,
    },
  ];
  private allInvoices: readonly InvoiceDetails[] = [
    this.newInvoice('demo-invoice-1', 'demo-merchant-1', -40, [
      { description: 'Plano Exemplo', quantity: 1, unit: 100_000, tax: 16_000 },
    ]),
    this.newInvoice('demo-invoice-2', 'demo-merchant-2', -10, []),
  ].map((invoice, index) =>
    index === 0
      ? {
          ...this.moved(invoice, 'ISSUED', null),
          number: 'DEMO-0001',
          dueOn: addDays(this.today, 5),
          issuedAt: this.administration.now(),
        }
      : invoice,
  );

  plans(): Observable<readonly Plan[]> {
    return this.administration.answer(() => this.allPlans);
  }

  createPlan({ priceMinorUnits, taxMinorUnits, ...plan }: NewPlan): Observable<void> {
    return this.administration.answer(() => {
      if (this.allPlans.some(({ code }) => code === plan.code)) {
        throw new ApiError('conflict', 'PLAN_CODE_TAKEN');
      }
      const id = `demo-plan-${this.allPlans.length + 1}`;
      this.allPlans = [
        ...this.allPlans,
        {
          ...plan,
          id,
          price: metical(priceMinorUnits),
          tax: metical(taxMinorUnits),
          isRetired: false,
          createdAt: this.administration.now(),
        },
      ];
      this.administration.record('plan.created', 'plan', id, null);
    });
  }

  retirePlan(id: string): Observable<void> {
    return this.administration.answer(() => {
      this.allPlans = this.allPlans.map((plan) =>
        plan.id === id ? { ...plan, isRetired: true } : plan,
      );
      this.administration.record('plan.retired', 'plan', id, null);
    });
  }

  subscriptions({
    merchant,
    activeOnly,
    ...page
  }: SubscriptionQuery): Observable<CursorPage<Subscription>> {
    return this.administration.answer(() =>
      newestFirst(
        this.allSubscriptions.filter(
          (row) =>
            (!merchant || row.merchant.id === merchant) && (!activeOnly || row.status === 'ACTIVE'),
        ),
        page,
      ),
    );
  }

  startSubscription(merchantId: string, planId: string, startsOn: string): Observable<void> {
    return this.administration.answer(() => {
      const plan = this.allPlans.find(({ id }) => id === planId);
      if (!plan || plan.isRetired) {
        throw new ApiError('invalid', 'PLAN_RETIRED');
      }
      if (
        this.allSubscriptions.some(
          (row) => row.merchant.id === merchantId && row.status === 'ACTIVE',
        )
      ) {
        throw new ApiError('conflict', 'ALREADY_SUBSCRIBED');
      }
      const merchant = this.summary(merchantId);
      const id = `demo-subscription-${this.allSubscriptions.length + 1}`;
      this.allSubscriptions = [
        ...this.allSubscriptions,
        {
          id,
          merchant,
          plan,
          status: 'ACTIVE',
          startsOn,
          nextInvoiceOn: startsOn,
          endsOn: null,
          createdAt: this.administration.now(),
          cancelledAt: null,
        },
      ];
      this.administration.record('subscription.started', 'subscription', id, merchant);
    });
  }

  cancelSubscription(id: string): Observable<void> {
    return this.administration.answer(() => {
      const row = this.allSubscriptions.find((candidate) => candidate.id === id);
      if (!row) {
        throw new ApiError('not-found', 'SUBSCRIPTION_NOT_FOUND');
      }
      const cancelled: Subscription = {
        ...row,
        status: 'CANCELLED',
        endsOn: row.nextInvoiceOn,
        nextInvoiceOn: null,
        cancelledAt: this.administration.now(),
      };
      this.allSubscriptions = this.allSubscriptions.map((item) =>
        item.id === id ? cancelled : item,
      );
      this.administration.record('subscription.cancelled', 'subscription', id, row.merchant);
    });
  }

  invoices({ merchant, status, ...page }: InvoiceQuery): Observable<CursorPage<Invoice>> {
    return this.administration.answer(() =>
      newestFirst(
        this.allInvoices.filter(
          (row) =>
            (!merchant || row.merchant.id === merchant) && (!status || row.status === status),
        ),
        page,
      ),
    );
  }

  invoice(id: string): Observable<InvoiceDetails> {
    return this.administration.answer(() => this.find(id));
  }

  draftInvoice(merchantId: string, { from, to }: DateRange): Observable<string> {
    return this.administration.answer(() => {
      if (to <= from) {
        throw new ApiError('invalid', 'INVALID_PERIOD');
      }
      const id = `demo-invoice-${this.allInvoices.length + 1}`;
      const invoice = {
        ...this.newInvoice(id, merchantId, 0, []),
        periodStart: from,
        periodEnd: to,
      };
      this.allInvoices = [...this.allInvoices, invoice];
      this.administration.record('invoice.drafted', 'invoice', id, invoice.merchant);
      return id;
    });
  }

  addInvoiceLine(id: string, line: NewInvoiceLine): Observable<void> {
    return this.administration.answer(() => {
      const invoice = this.find(id);
      if (invoice.status !== 'DRAFT') {
        throw new ApiError('conflict', 'INVOICE_NOT_DRAFT');
      }
      const added = lineOf({
        description: line.description,
        quantity: line.quantity,
        unit: line.unitPriceMinorUnits,
        tax: line.taxMinorUnits,
      });
      this.replace(withLines(invoice, [...invoice.lines, added]), 'invoice.line-added');
    });
  }

  issueInvoice(id: string, dueOn: string): Observable<void> {
    return this.administration.answer(() => {
      const invoice = this.find(id);
      if (invoice.status !== 'DRAFT') {
        throw new ApiError('conflict', 'INVOICE_NOT_DRAFT');
      }
      if (invoice.lines.length === 0) {
        throw new ApiError('invalid', 'INVOICE_INCOMPLETE');
      }
      const issued = this.allInvoices.filter(({ number }) => number !== null).length;
      const number = `DEMO-${String(issued + 1).padStart(4, '0')}`;
      const issuedAt = this.administration.now();
      this.replace(
        { ...this.moved(invoice, 'ISSUED', null), number, dueOn, issuedAt },
        'invoice.issued',
      );
    });
  }

  markInvoicePaid(id: string, note: string): Observable<void> {
    return this.administration.answer(() => {
      const invoice = this.find(id);
      if (invoice.status !== 'ISSUED') {
        throw new ApiError('conflict', 'INVOICE_NOT_ISSUED');
      }
      this.replace(this.moved(invoice, 'PAID', note), 'invoice.paid');
    });
  }

  cancelInvoice(id: string, note: string): Observable<void> {
    return this.administration.answer(() => {
      const invoice = this.find(id);
      if (invoice.status !== 'DRAFT' && invoice.status !== 'ISSUED') {
        throw new ApiError('conflict', 'INVOICE_NOT_CANCELLABLE');
      }
      this.replace(this.moved(invoice, 'VOID', note), 'invoice.cancelled');
    });
  }

  private find(id: string): InvoiceDetails {
    const invoice = this.allInvoices.find((candidate) => candidate.id === id);
    if (!invoice) {
      throw new ApiError('not-found', 'INVOICE_NOT_FOUND');
    }
    return invoice;
  }

  private replace(invoice: InvoiceDetails, action: string): void {
    this.allInvoices = this.allInvoices.map((item) => (item.id === invoice.id ? invoice : item));
    this.administration.record(action, 'invoice', invoice.id, invoice.merchant);
  }

  private moved(
    invoice: InvoiceDetails,
    status: InvoiceStatus,
    note: string | null,
  ): InvoiceDetails {
    const event = { status, note, actor: ACTOR, occurredAt: this.administration.now() };
    return { ...invoice, status, history: [...invoice.history, event] };
  }

  private summary(id: string): MerchantSummary {
    const { name, status } = this.administration.find(id);
    return { id, name, status };
  }

  private newInvoice(
    id: string,
    merchantId: string,
    startsInDays: number,
    lines: readonly ExampleLine[],
  ): InvoiceDetails {
    const now = this.administration.now();
    const periodStart = addDays(this.today, startsInDays);
    return withLines(
      {
        id,
        merchant: this.summary(merchantId),
        number: null,
        status: 'DRAFT',
        subscriptionId: null,
        periodStart,
        periodEnd: addDays(periodStart, 30),
        dueOn: null,
        net: metical(0),
        tax: metical(0),
        total: metical(0),
        createdAt: now,
        issuedAt: null,
        lines: [],
        history: [{ status: 'DRAFT', note: null, actor: ACTOR, occurredAt: now }],
      },
      lines.map(lineOf),
    );
  }
}

interface ExampleLine {
  readonly description: string;
  readonly quantity: number;
  readonly unit: number;
  readonly tax: number;
}

function lineOf({ description, quantity, unit, tax }: ExampleLine): InvoiceLine {
  return {
    description,
    quantity,
    unitPrice: metical(unit),
    net: metical(quantity * unit),
    tax: metical(tax),
  };
}

function withLines(invoice: InvoiceDetails, lines: readonly InvoiceLine[]): InvoiceDetails {
  const net = sumOf(lines.map((line) => line.net));
  const tax = sumOf(lines.map((line) => line.tax));
  return { ...invoice, lines, net, tax, total: sumOf([net, tax]) };
}
