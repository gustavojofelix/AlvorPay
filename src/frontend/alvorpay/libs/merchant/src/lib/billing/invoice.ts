import { Money } from '@alvorpay/shared/models';

/** A merchant never sees a draft. */
export const INVOICE_STATUSES = ['ISSUED', 'PAID', 'VOID'] as const;
export type InvoiceStatus = (typeof INVOICE_STATUSES)[number];

/** What AlvorPay charges the merchant for a period. */
export interface Invoice {
  readonly id: string;
  readonly number: string | null;
  readonly status: InvoiceStatus;
  readonly periodStart: string;
  /** The last day of the period. */
  readonly periodEnd: string;
  readonly dueOn: string | null;
  readonly net: Money;
  readonly tax: Money;
  readonly total: Money;
}

export interface InvoiceLine {
  readonly description: string;
  readonly quantity: number;
  readonly unitPrice: Money;
  readonly net: Money;
  readonly tax: Money;
}

export interface InvoiceDetails extends Invoice {
  readonly lines: readonly InvoiceLine[];
}

export interface Subscription {
  readonly planName: string;
  readonly interval: string;
  readonly price: Money;
  readonly tax: Money;
  readonly startsOn: string;
  readonly nextInvoiceOn: string | null;
  /** The first day without a subscription, once it is cancelled. */
  readonly endsOn: string | null;
}
