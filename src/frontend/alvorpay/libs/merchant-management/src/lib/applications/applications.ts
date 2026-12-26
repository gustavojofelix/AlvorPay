import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  MerchantAdministrationGateway,
  MerchantApplication,
  MerchantPicker,
} from '@alvorpay/administration';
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
    clear: 'Limpar filtros',
    none: 'Ainda não há aplicações',
    noneOfMerchant: 'Este comerciante ainda não tem aplicações',
  },
  en: {
    title: 'Applications',
    description: 'The systems of merchants that use the API. Register one on the merchant’s page.',
    refresh: 'Refresh',
    clear: 'Clear filters',
    none: 'There are no applications yet',
    noneOfMerchant: 'This merchant has no applications yet',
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
    MerchantPicker,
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
