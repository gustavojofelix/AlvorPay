import {
  ChangeDetectionStrategy,
  Component,
  booleanAttribute,
  computed,
  inject,
  input,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { Cell, DataTable, TableColumn } from '@alvorpay/design-system/components';
import { Formatter, I18n } from '@alvorpay/shared/services';
import { Payment } from '../payment';
import { PAYMENT_FIELD_NAMES } from '../payment-field-names';
import { PAYMENT_METHOD_NAMES } from '../payment-method-names';
import { PaymentStatusBadge } from '../payment-status-badge/payment-status-badge';

/** The name appears only in tables that show the merchant. */
export interface ListedPayment extends Payment {
  readonly merchantName?: string;
}

/** Payments in rows, each with a link to its details. */
@Component({
  selector: 'pay-payments-table',
  imports: [Cell, DataTable, PaymentStatusBadge, RouterLink],
  templateUrl: './payments-table.html',
  styleUrl: './payments-table.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PaymentsTable {
  /** Says what the table contains. Only screen readers show it. */
  readonly caption = input.required<string>();
  readonly payments = input.required<readonly ListedPayment[]>();
  readonly loading = input(false);
  /** For lists with payments of several merchants. */
  readonly showMerchant = input(false, { transform: booleanAttribute });
  /** The page of a payment is at this address followed by its ID. */
  readonly detailsLink = input.required<string>();
  protected readonly format = inject(Formatter);
  protected readonly methodNames = PAYMENT_METHOD_NAMES;
  private readonly names = inject(I18n).texts(PAYMENT_FIELD_NAMES);

  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const names = this.names();
    return [
      { key: 'reference', heading: names.reference },
      ...(this.showMerchant() ? [{ key: 'merchant', heading: names.merchant }] : []),
      { key: 'method', heading: names.method },
      { key: 'customer', heading: names.customer },
      { key: 'status', heading: names.status },
      { key: 'date', heading: names.createdAt },
      { key: 'amount', heading: names.amount, numeric: true },
    ];
  });
}
