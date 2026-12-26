import { Observable } from 'rxjs';
import { CursorPage, DateRange } from '@alvorpay/shared/models';
import { PageRequest } from '@alvorpay/shared/services';
import {
  Invoice,
  InvoiceDetails,
  InvoiceStatus,
  Plan,
  PlanInterval,
  Subscription,
} from './billing';

export interface NewPlan {
  readonly code: string;
  readonly name: string;
  readonly description: string | null;
  readonly interval: PlanInterval;
  readonly priceMinorUnits: number;
  readonly taxMinorUnits: number;
}

export interface NewInvoiceLine {
  readonly description: string;
  readonly quantity: number;
  readonly unitPriceMinorUnits: number;
  readonly taxMinorUnits: number;
}

export interface SubscriptionQuery extends PageRequest {
  /** The ID of a merchant. */
  readonly merchant?: string;
  readonly activeOnly: boolean;
}

export interface InvoiceQuery extends PageRequest {
  /** The ID of a merchant. */
  readonly merchant?: string;
  readonly status?: InvoiceStatus;
}

/** What merchants owe Alvor for the service. It records money, and never moves any. */
export abstract class BillingGateway {
  abstract plans(): Observable<readonly Plan[]>;
  abstract createPlan(plan: NewPlan): Observable<void>;
  /** Cannot be undone. Subscriptions that use the plan continue. */
  abstract retirePlan(id: string): Observable<void>;

  /** Newest first. */
  abstract subscriptions(query: SubscriptionQuery): Observable<CursorPage<Subscription>>;
  /** A merchant can have one at a time. */
  abstract startSubscription(
    merchantId: string,
    planId: string,
    startsOn: string,
  ): Observable<void>;
  /** It runs until the end of the period that has begun. */
  abstract cancelSubscription(id: string): Observable<void>;

  /** Newest first. */
  abstract invoices(query: InvoiceQuery): Observable<CursorPage<Invoice>>;
  abstract invoice(id: string): Observable<InvoiceDetails>;
  /** Answers with the new ID. `to` is the first day after the period. */
  abstract draftInvoice(merchantId: string, period: DateRange): Observable<string>;
  abstract addInvoiceLine(id: string, line: NewInvoiceLine): Observable<void>;
  /** Gives it a number and closes its lines. */
  abstract issueInvoice(id: string, dueOn: string): Observable<void>;
  /** Records that a person confirmed the money. The note says how. */
  abstract markInvoicePaid(id: string, note: string): Observable<void>;
  abstract cancelInvoice(id: string, note: string): Observable<void>;
}
