import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { FindingTotal } from '@alvorpay/administration';
import { Cell, DataTable, TableColumn } from '@alvorpay/design-system/components';
import { Formatter, I18n, defineTranslations } from '@alvorpay/shared/services';
import { RECONCILIATION_NAMES } from '../reconciliation-names';

const TEXTS = defineTranslations({
  pt: {
    caption: 'Totais por resultado',
    finding: 'Resultado',
    kind: 'Tipo',
    count: 'Linhas',
    open: 'Por resolver',
  },
  en: {
    caption: 'Totals by result',
    finding: 'Result',
    kind: 'Kind',
    count: 'Lines',
    open: 'To resolve',
  },
});

/** The totals as the server calculated them. They never mix currencies. */
@Component({
  selector: 'op-finding-totals',
  imports: [Cell, DataTable],
  templateUrl: './finding-totals.html',
  styleUrl: './finding-totals.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FindingTotals {
  readonly totals = input.required<readonly FindingTotal[]>();
  private readonly i18n = inject(I18n);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(TEXTS);
  protected readonly names = this.i18n.texts(RECONCILIATION_NAMES);
  protected readonly rows = computed(() =>
    this.totals().map((total) => ({
      ...total,
      id: `${total.kind}/${total.finding}/${total.expected.currency}`,
    })),
  );
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'finding', heading: text.finding },
      { key: 'kind', heading: text.kind },
      { key: 'count', heading: text.count, numeric: true },
      { key: 'open', heading: text.open, numeric: true },
      { key: 'expected', heading: this.names().expected, numeric: true },
      { key: 'reported', heading: this.names().reported, numeric: true },
    ];
  });
}
