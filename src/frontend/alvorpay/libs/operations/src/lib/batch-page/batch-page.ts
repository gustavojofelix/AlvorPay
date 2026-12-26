import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import {
  MOCK_PROVIDER,
  ReconciliationGateway,
  StatusBadge,
  describeCode,
} from '@alvorpay/administration';
import { Alert, Button, Card, EmptyState, Skeleton } from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { FindingTotals } from '../finding-totals/finding-totals';
import { ProviderName } from '../provider-name/provider-name';
import { RECONCILIATION_NAMES } from '../reconciliation-names';
import { BATCH_PAGE_TEXTS } from './texts';

/** One comparison of a day, with its totals. */
@Component({
  selector: 'op-batch-page',
  imports: [
    Alert,
    Button,
    Card,
    EmptyState,
    ErrorState,
    FindingTotals,
    PageContainer,
    PageHeader,
    ProviderName,
    RouterLink,
    Skeleton,
    StatusBadge,
  ],
  templateUrl: './batch-page.html',
  styleUrl: './batch-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BatchPage {
  /** From the address. */
  readonly id = input.required<string>();
  private readonly gateway = inject(ReconciliationGateway);
  private readonly i18n = inject(I18n);
  protected readonly format = inject(Formatter);
  protected readonly mock = MOCK_PROVIDER;
  protected readonly names = this.i18n.texts(RECONCILIATION_NAMES);
  protected readonly text = this.i18n.texts(BATCH_PAGE_TEXTS);
  protected readonly resource = rxResource({
    params: () => this.id(),
    stream: ({ params }) => this.gateway.batch(params),
  });
  protected readonly heading = computed(() =>
    this.resource.hasValue()
      ? this.format.day(this.resource.value().batch.day, 'long')
      : this.text().title,
  );
  protected readonly breadcrumbs = computed(() => [
    { label: this.names().reconciliation, link: '/reconciliation' },
    { label: this.heading() },
  ]);

  constructor() {
    usePageTitle(() => this.heading());
  }

  protected describe(reason: string | null): string {
    return reason === null ? this.text().unknownReason : describeCode(reason, this.text().reasons);
  }
}
