import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { MonitoringGateway } from '@alvorpay/administration';
import { Button, Card, EmptyState } from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import {
  I18n,
  cursorList,
  cursorTrail,
  defineTranslations,
  usePageTitle,
} from '@alvorpay/shared/services';
import { ErrorState, ListPagination } from '@alvorpay/shared/ui';
import { ReviewsTable } from '../reviews-table/reviews-table';

const TEXTS = defineTranslations({
  pt: {
    title: 'Revisões',
    description: 'Pagamentos que precisam de uma pessoa, dos que esperam há mais tempo.',
    refresh: 'Atualizar',
    none: 'Nenhum pagamento precisa de revisão',
  },
  en: {
    title: 'Reviews',
    description: 'Payments that need a person, longest wait first.',
    refresh: 'Refresh',
    none: 'No payment needs a review',
  },
});

@Component({
  selector: 'op-reviews-page',
  imports: [
    Button,
    Card,
    EmptyState,
    ErrorState,
    ListPagination,
    PageContainer,
    PageHeader,
    ReviewsTable,
  ],
  templateUrl: './reviews-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ReviewsPage {
  /** From the address. */
  readonly cursor = input([], { transform: cursorTrail });
  private readonly gateway = inject(MonitoringGateway);
  protected readonly text = inject(I18n).texts(TEXTS);
  protected readonly list = cursorList({
    path: '/reviews',
    pageSize: 20,
    cursor: this.cursor,
    filter: () => ({}),
    load: (request) => this.gateway.openReviews(request),
  });

  constructor() {
    usePageTitle(() => this.text().title);
  }
}
