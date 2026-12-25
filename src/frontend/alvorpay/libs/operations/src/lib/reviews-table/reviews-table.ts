import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { OpenReview, REVIEW_REASON_NAMES, describeReviewReason } from '@alvorpay/administration';
import { Cell, DataTable, TableColumn } from '@alvorpay/design-system/components';
import { PAYMENT_FIELD_NAMES, PaymentStatusBadge } from '@alvorpay/payments';
import { Formatter, I18n, defineTranslations } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: { caption: 'Revisões abertas', reason: 'Motivo', openedAt: 'Aberta em' },
  en: { caption: 'Open reviews', reason: 'Reason', openedAt: 'Opened on' },
});

/** Open reviews. Each one leads to its payment, where it can be closed. */
@Component({
  selector: 'op-reviews-table',
  imports: [Cell, DataTable, PaymentStatusBadge, RouterLink],
  templateUrl: './reviews-table.html',
  styleUrl: './reviews-table.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ReviewsTable {
  readonly reviews = input.required<readonly OpenReview[]>();
  readonly loading = input(false);
  private readonly i18n = inject(I18n);
  private readonly names = this.i18n.texts(PAYMENT_FIELD_NAMES);
  private readonly reasonNames = this.i18n.texts(REVIEW_REASON_NAMES);
  protected readonly format = inject(Formatter);
  protected readonly text = this.i18n.texts(TEXTS);
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const names = this.names();
    return [
      { key: 'reference', heading: names.reference },
      { key: 'merchant', heading: names.merchant },
      { key: 'reason', heading: this.text().reason },
      { key: 'status', heading: names.status },
      { key: 'openedAt', heading: this.text().openedAt },
      { key: 'amount', heading: names.amount, numeric: true },
    ];
  });

  protected describe(reason: string): string {
    return describeReviewReason(reason, this.reasonNames());
  }
}
