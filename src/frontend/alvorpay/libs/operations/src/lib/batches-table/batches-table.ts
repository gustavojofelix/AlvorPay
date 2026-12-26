import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MOCK_PROVIDER, ReconciliationBatch, StatusBadge } from '@alvorpay/administration';
import { Cell, DataTable, TableColumn } from '@alvorpay/design-system/components';
import { Formatter, I18n, defineTranslations } from '@alvorpay/shared/services';
import { ProviderName } from '../provider-name/provider-name';

const TEXTS = defineTranslations({
  pt: {
    caption: 'Dias comparados',
    day: 'Dia',
    provider: 'Operador',
    status: 'Estado',
    matched: 'Conferem',
    discrepancies: 'Discrepâncias',
  },
  en: {
    caption: 'Days compared',
    day: 'Day',
    provider: 'Provider',
    status: 'Status',
    matched: 'Matching',
    discrepancies: 'Discrepancies',
  },
});

@Component({
  selector: 'op-batches-table',
  imports: [Cell, DataTable, ProviderName, RouterLink, StatusBadge],
  templateUrl: './batches-table.html',
  styleUrl: './batches-table.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BatchesTable {
  readonly batches = input.required<readonly ReconciliationBatch[]>();
  readonly loading = input(false);
  protected readonly format = inject(Formatter);
  protected readonly mock = MOCK_PROVIDER;
  protected readonly text = inject(I18n).texts(TEXTS);
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'day', heading: text.day },
      { key: 'provider', heading: text.provider },
      { key: 'status', heading: text.status },
      { key: 'matched', heading: text.matched, numeric: true },
      { key: 'discrepancies', heading: text.discrepancies, numeric: true },
    ];
  });
}
