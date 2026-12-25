import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { Router, RouterLink } from '@angular/router';
import {
  Button,
  Card,
  Cell,
  DataTable,
  EmptyState,
  Pagination,
  Select,
  TableColumn,
} from '@alvorpay/design-system/components';
import { Formatter, I18n } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import {
  DELIVERY_STATUS_NAMES,
  DeliveryStatusBadge,
} from '../delivery-status-badge/delivery-status-badge';
import { DELIVERY_STATUSES, DeliveryStatus } from '../webhook';
import { WebhooksGateway } from '../webhooks-gateway';
import { DELIVERIES_TEXTS } from './texts';

const PAGE_SIZE = 10;

/** What was sent to one application. The filter and the page are in the address. */
@Component({
  selector: 'wh-deliveries',
  imports: [
    Button,
    Card,
    Cell,
    DataTable,
    DeliveryStatusBadge,
    EmptyState,
    ErrorState,
    Pagination,
    RouterLink,
    Select,
  ],
  templateUrl: './deliveries.html',
  styleUrl: './deliveries.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Deliveries {
  readonly applicationId = input.required<string>();
  readonly status = input<DeliveryStatus>();
  readonly cursor = input.required<readonly string[]>();
  private readonly gateway = inject(WebhooksGateway);
  private readonly router = inject(Router);
  private readonly i18n = inject(I18n);
  private readonly statusNames = this.i18n.texts(DELIVERY_STATUS_NAMES);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(DELIVERIES_TEXTS);

  protected readonly page = rxResource({
    params: () => ({
      applicationId: this.applicationId(),
      limit: PAGE_SIZE,
      cursor: this.cursor().at(-1),
      status: this.status(),
    }),
    stream: ({ params }) => this.gateway.deliveries(params),
  });
  protected readonly rows = computed(() => (this.page.hasValue() ? this.page.value().items : []));
  protected readonly nextCursor = computed(() =>
    this.page.hasValue() ? this.page.value().nextCursor : null,
  );
  protected readonly loading = computed(() => this.page.isLoading() && !this.page.hasValue());
  protected readonly summary = computed(() =>
    this.loading() ? '' : this.text().page(this.cursor().length + 1, this.rows().length),
  );
  protected readonly filters = computed(() => [
    { value: '', label: this.text().all },
    ...DELIVERY_STATUSES.map((status) => ({ value: status, label: this.statusNames()[status] })),
  ]);
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'event', heading: text.event },
      { key: 'payment', heading: text.payment },
      { key: 'status', heading: text.status },
      { key: 'attempts', heading: text.attempts, numeric: true },
      { key: 'date', heading: text.createdAt },
    ];
  });

  reload(): void {
    this.page.reload();
  }

  protected filter(status: string): void {
    this.open(status, []);
  }

  protected next(): void {
    const next = this.nextCursor();
    if (next) {
      this.open(this.status(), [...this.cursor(), next]);
    }
  }

  protected previous(): void {
    this.open(this.status(), this.cursor().slice(0, -1));
  }

  private open(status: string | undefined, cursor: readonly string[]): void {
    void this.router.navigate(['/webhooks'], {
      queryParams: { status: status || null, cursor: cursor.length > 0 ? cursor : null },
    });
  }
}
