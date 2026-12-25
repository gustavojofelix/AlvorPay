import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MerchantAdministrationGateway, MerchantApplication } from '@alvorpay/administration';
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
import { ApplicationsTable } from '../applications-table/applications-table';

const TEXTS = defineTranslations({
  pt: {
    title: 'Aplicações',
    description:
      'Os sistemas dos comerciantes que usam a API. Registe uma nova na página do comerciante.',
    refresh: 'Atualizar',
    oneMerchant: 'Só um comerciante',
    clear: 'Ver todas',
    none: 'Ainda não há aplicações',
  },
  en: {
    title: 'Applications',
    description: 'The systems of merchants that use the API. Register one on the merchant’s page.',
    refresh: 'Refresh',
    oneMerchant: 'One merchant only',
    clear: 'See all',
    none: 'There are no applications yet',
  },
});

@Component({
  selector: 'mm-applications-page',
  imports: [
    ApplicationsTable,
    Button,
    Card,
    EmptyState,
    ErrorState,
    ListPagination,
    PageContainer,
    PageHeader,
    RouterLink,
  ],
  templateUrl: './applications.html',
  styleUrl: './applications.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ApplicationsPage {
  // From the address.
  readonly merchant = input<string>();
  readonly cursor = input([], { transform: cursorTrail });
  private readonly gateway = inject(MerchantAdministrationGateway);
  protected readonly text = inject(I18n).texts(TEXTS);
  protected readonly list = cursorList<MerchantApplication, { readonly merchant?: string }>({
    path: '/applications',
    pageSize: 20,
    cursor: this.cursor,
    filter: () => ({ merchant: this.merchant() || undefined }),
    load: (query) => this.gateway.applications(query),
  });

  constructor() {
    usePageTitle(() => this.text().title);
  }
}
