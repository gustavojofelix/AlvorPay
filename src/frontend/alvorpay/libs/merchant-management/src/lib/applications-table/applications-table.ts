import {
  ChangeDetectionStrategy,
  Component,
  booleanAttribute,
  computed,
  inject,
  input,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { MerchantApplication } from '@alvorpay/administration';
import { Cell, DataTable, TableColumn } from '@alvorpay/design-system/components';
import { Formatter, I18n, defineTranslations } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: {
    caption: 'Aplicações',
    name: 'Nome',
    merchant: 'Comerciante',
    activeKeys: 'Chaves ativas',
    createdAt: 'Registada em',
    id: 'ID',
  },
  en: {
    caption: 'Applications',
    name: 'Name',
    merchant: 'Merchant',
    activeKeys: 'Active keys',
    createdAt: 'Registered on',
    id: 'ID',
  },
});

@Component({
  selector: 'mm-applications-table',
  imports: [Cell, DataTable, RouterLink],
  templateUrl: './applications-table.html',
  styleUrl: './applications-table.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ApplicationsTable {
  readonly applications = input.required<readonly MerchantApplication[]>();
  readonly loading = input(false);
  readonly showMerchant = input(false, { transform: booleanAttribute });
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(TEXTS);
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'name', heading: text.name },
      ...(this.showMerchant() ? [{ key: 'merchant', heading: text.merchant }] : []),
      { key: 'activeKeys', heading: text.activeKeys, numeric: true },
      { key: 'createdAt', heading: text.createdAt },
      { key: 'id', heading: text.id },
    ];
  });
}
