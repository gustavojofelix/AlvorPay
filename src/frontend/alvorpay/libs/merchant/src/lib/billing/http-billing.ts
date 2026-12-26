import { Injectable, inject } from '@angular/core';
import { Observable, catchError, map, of, throwError } from 'rxjs';
import {
  CursorPageOfInvoiceResponse,
  InvoiceDetails as InvoiceDetailsDto,
  InvoiceResponse,
  SubscriptionResponse,
} from '@alvorpay/shared/api-contract';
import { CursorPage } from '@alvorpay/shared/models';
import { Api, PageRequest, toApiError } from '@alvorpay/shared/services';
import { addDays, knownValue } from '@alvorpay/shared/utilities';
import { BillingGateway } from './billing-gateway';
import { INVOICE_STATUSES, Invoice, InvoiceDetails, Subscription } from './invoice';

@Injectable()
export class HttpBilling implements BillingGateway {
  private readonly api = inject(Api);

  subscription(merchantId: string): Observable<Subscription | null> {
    return this.api.get<SubscriptionResponse>(`${pathOf(merchantId)}/subscription`).pipe(
      map(toSubscription),
      catchError((error: unknown) =>
        toApiError(error).code === 'SUBSCRIPTION_NOT_FOUND' ? of(null) : throwError(() => error),
      ),
    );
  }

  invoices(merchantId: string, page: PageRequest): Observable<CursorPage<Invoice>> {
    return this.api
      .get<CursorPageOfInvoiceResponse>(`${pathOf(merchantId)}/invoices`, page)
      .pipe(map(({ items, nextCursor }) => ({ items: items.map(toInvoice), nextCursor })));
  }

  invoice(merchantId: string, id: string): Observable<InvoiceDetails> {
    return this.api
      .get<InvoiceDetailsDto>(`${pathOf(merchantId)}/invoices/${encodeURIComponent(id)}`)
      .pipe(
        map(({ invoice, lines }) => ({
          ...toInvoice(invoice),
          lines: lines.map((line) => ({
            description: line.description,
            quantity: line.quantity,
            unitPrice: { amount: line.unitPriceMinorUnits, currency: invoice.currency },
            net: { amount: line.netMinorUnits, currency: invoice.currency },
            tax: { amount: line.taxMinorUnits, currency: invoice.currency },
          })),
        })),
      );
  }
}

function pathOf(merchantId: string): string {
  return `/portal/merchants/${merchantId}/billing`;
}

function toInvoice(invoice: InvoiceResponse): Invoice {
  const money = (amount: number) => ({ amount, currency: invoice.currency });
  return {
    id: invoice.id,
    number: invoice.number,
    status: knownValue(INVOICE_STATUSES, invoice.status),
    periodStart: invoice.periodStart,
    // The API sends the first day after the period.
    periodEnd: addDays(invoice.periodEnd, -1),
    dueOn: invoice.dueOn,
    net: money(invoice.netMinorUnits),
    tax: money(invoice.taxMinorUnits),
    total: money(invoice.totalMinorUnits),
  };
}

function toSubscription({ plan, ...subscription }: SubscriptionResponse): Subscription {
  return {
    planName: plan.name,
    interval: plan.interval,
    price: { amount: plan.priceMinorUnits, currency: plan.currency },
    tax: { amount: plan.taxMinorUnits, currency: plan.currency },
    startsOn: subscription.startsOn,
    nextInvoiceOn: subscription.nextInvoiceOn,
    endsOn: subscription.endsOn,
  };
}
