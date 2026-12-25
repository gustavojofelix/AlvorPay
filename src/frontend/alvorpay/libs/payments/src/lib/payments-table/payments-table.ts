import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Cell, DataTable, TableColumn } from '@alvorpay/design-system/components';
import { Formatter, I18n } from '@alvorpay/shared/services';
import { Payment } from '../payment';
import { PAYMENT_FIELD_NAMES } from '../payment-field-names';
import { PAYMENT_METHOD_NAMES } from '../payment-method-names';
import { PaymentStatusBadge } from '../payment-status-badge/payment-status-badge';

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
  readonly payments = input.required<readonly Payment[]>();
  readonly loading = input(false);
  /** The page of a payment is at this address followed by its ID. */
  readonly detailsLink = input.required<string>();
  protected readonly format = inject(Formatter);
  protected readonly methodNames = PAYMENT_METHOD_NAMES;
  private readonly names = inject(I18n).texts(PAYMENT_FIELD_NAMES);

  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const names = this.names();
    return [
      { key: 'reference', heading: names.reference },
      { key: 'method', heading: names.method },
      { key: 'customer', heading: names.customer },
      { key: 'status', heading: names.status },
      { key: 'date', heading: names.createdAt },
      { key: 'amount', heading: names.amount, numeric: true },
    ];
  });
}
