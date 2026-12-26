import { Money } from '@alvorpay/shared/models';
import { MerchantSummary } from '../merchants/merchant';

export const PLAN_INTERVALS = ['MONTHLY', 'YEARLY'] as const;
export type PlanInterval = (typeof PLAN_INTERVALS)[number];

export const SUBSCRIPTION_STATUSES = ['ACTIVE', 'CANCELLED'] as const;
export type SubscriptionStatus = (typeof SUBSCRIPTION_STATUSES)[number];

export const INVOICE_STATUSES = ['DRAFT', 'ISSUED', 'PAID', 'VOID'] as const;
export type InvoiceStatus = (typeof INVOICE_STATUSES)[number];

/** The rules of the Billing module, repeated here to catch mistakes while typing. */
export const MAX_BILLING_AMOUNT = 1_000_000_000_000;
export const MAX_PLAN_CODE_LENGTH = 50;
export const MAX_PLAN_NAME_LENGTH = 100;
export const MAX_PLAN_DESCRIPTION_LENGTH = 500;
export const MAX_LINE_DESCRIPTION_LENGTH = 300;
export const MAX_LINE_QUANTITY = 1_000_000;
export const MAX_INVOICE_NOTE_LENGTH = 500;

/** What AlvorPay asks of merchants for its service. The price of a plan never changes. */
export interface Plan {
  readonly id: string;
  readonly code: string;
  readonly name: string;
  readonly description: string | null;
  readonly interval: PlanInterval;
  /** Of one period, without tax. */
  readonly price: Money;
  readonly tax: Money;
  /** No new subscription can use it. */
  readonly isRetired: boolean;
  readonly createdAt: string;
}

export interface Subscription {
  readonly id: string;
  readonly merchant: MerchantSummary;
  readonly plan: Plan;
  /** A cancelled one still runs until it ends. */
  readonly status: SubscriptionStatus;
  readonly startsOn: string;
  readonly nextInvoiceOn: string | null;
  /** The first day without a subscription, once it is cancelled. */
  readonly endsOn: string | null;
  readonly createdAt: string;
  readonly cancelledAt: string | null;
}

/** An internal record. It is not a certified tax document, and AlvorPay collects nothing with it. */
export interface Invoice {
  readonly id: string;
  readonly merchant: MerchantSummary;
  /** Null until it is issued. */
  readonly number: string | null;
  readonly status: InvoiceStatus;
  readonly subscriptionId: string | null;
  readonly periodStart: string;
  /** The first day after the period. */
  readonly periodEnd: string;
  readonly dueOn: string | null;
  readonly net: Money;
  readonly tax: Money;
  readonly total: Money;
  readonly createdAt: string;
  readonly issuedAt: string | null;
}

export interface InvoiceLine {
  readonly description: string;
  readonly quantity: number;
  readonly unitPrice: Money;
  readonly net: Money;
  /** Of the whole line. */
  readonly tax: Money;
}

export interface InvoiceEvent {
  readonly status: InvoiceStatus;
  readonly note: string | null;
  readonly actor: string;
  readonly occurredAt: string;
}

export interface InvoiceDetails extends Invoice {
  readonly lines: readonly InvoiceLine[];
  /** Oldest first. */
  readonly history: readonly InvoiceEvent[];
}
