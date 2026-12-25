import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { ApplicationPicker, ApplicationStore } from '@alvorpay/applications';
import { Card, Skeleton } from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { I18n, defineTranslations, usePageTitle } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { Exchange } from '../exchange/exchange';
import { RequestLogsGateway } from '../request-logs-gateway';

const TEXTS = defineTranslations({
  pt: { title: 'Pedido', logs: 'Registo de pedidos' },
  en: { title: 'Request', logs: 'Request log' },
});

@Component({
  selector: 'dt-log-details-page',
  imports: [ApplicationPicker, Card, ErrorState, Exchange, PageContainer, PageHeader, Skeleton],
  templateUrl: './log-details.html',
  styleUrl: './log-details.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LogDetailsPage {
  /** From the address. */
  readonly id = input.required<string>();
  private readonly gateway = inject(RequestLogsGateway);
  protected readonly applicationId = inject(ApplicationStore).selectedId;
  protected readonly text = inject(I18n).texts(TEXTS);

  protected readonly resource = rxResource({
    params: () => {
      const applicationId = this.applicationId();
      return applicationId ? { applicationId, id: this.id() } : undefined;
    },
    stream: ({ params }) => this.gateway.get(params.applicationId, params.id),
  });
  protected readonly exchange = computed(() =>
    this.resource.hasValue() ? this.resource.value() : null,
  );
  protected readonly heading = computed(() => {
    const exchange = this.exchange();
    return exchange ? `${exchange.method} ${exchange.path}` : this.text().title;
  });
  protected readonly breadcrumbs = computed(() => [
    { label: this.text().logs, link: '/logs' },
    { label: this.text().title },
  ]);

  constructor() {
    usePageTitle(() => this.heading());
  }
}
