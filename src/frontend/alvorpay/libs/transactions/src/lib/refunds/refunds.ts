import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { NEVER } from 'rxjs';
import { SessionStore } from '@alvorpay/authentication';
import {
  Button,
  Card,
  Cell,
  DataTable,
  EmptyState,
  Select,
  TableColumn,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import {
  PaymentsGateway,
  REFUND_STATUSES,
  REFUND_STATUS_NAMES,
  RefundStatus,
  RefundStatusBadge,
} from '@alvorpay/payments';
import {
  Formatter,
  I18n,
  cursorList,
  cursorTrail,
  resetListOnChange,
  usePageTitle,
} from '@alvorpay/shared/services';
import { ErrorState, ListPagination } from '@alvorpay/shared/ui';
import { REFUNDS_TEXTS } from './texts';

const toStatus = (value: string | undefined): RefundStatus | undefined =>
  REFUND_STATUSES.find((status) => status === value);

/** Every refund of the merchant. The payment has the details, and the button to refund. */
@Component({
  selector: 'tx-refunds-page',
  imports: [
    Button,
    Card,
    Cell,
    DataTable,
    EmptyState,
    ErrorState,
    ListPagination,
    PageContainer,
    PageHeader,
    RefundStatusBadge,
    RouterLink,
    Select,
  ],
  templateUrl: './refunds.html',
  styleUrl: './refunds.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RefundsPage {
  /** From the address. */
  readonly status = input(undefined, { transform: toStatus });
  readonly cursor = input([], { transform: cursorTrail });

  private readonly gateway = inject(PaymentsGateway);
  private readonly session = inject(SessionStore);
  private readonly i18n = inject(I18n);
  private readonly statusNames = this.i18n.texts(REFUND_STATUS_NAMES);
  private readonly merchantId = computed(() => this.session.merchant()?.id);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(REFUNDS_TEXTS);

  protected readonly list = cursorList({
    path: '/refunds',
    pageSize: 20,
    cursor: this.cursor,
    filter: () => ({ status: this.status() }),
    load: (request) => {
      const merchantId = this.merchantId();
      return merchantId ? this.gateway.refunds({ ...request, merchantId }) : NEVER;
    },
  });
  protected readonly statuses = computed(() => [
    { value: '', label: this.text().all },
    ...REFUND_STATUSES.map((status) => ({ value: status, label: this.statusNames()[status] })),
  ]);
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'date', heading: text.date },
      { key: 'reason', heading: text.reason },
      { key: 'status', heading: text.status },
      { key: 'payment', heading: text.payment },
      { key: 'amount', heading: text.amount, numeric: true },
    ];
  });

  constructor() {
    usePageTitle(() => this.text().title);
    resetListOnChange(this.merchantId, '/refunds');
  }

  protected filter(status: string): void {
    this.list.filter({ status: toStatus(status) });
  }
}
