import { ChangeDetectionStrategy, Component, inject, input, output } from '@angular/core';
import { I18n } from '@alvorpay/shared/services';
import { IconButton } from '../icon-button/icon-button';
import { COMPONENTS_TEXT } from '../text';

/**
 * Back and forward only. AlvorPay lists use cursors, so there is no page count
 * and no way to jump to a page.
 */
@Component({
  selector: 'ds-pagination',
  imports: [IconButton],
  templateUrl: './pagination.html',
  styleUrl: './pagination.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Pagination {
  /** Such as "20 pagamentos". */
  readonly summary = input<string>();
  readonly hasPrevious = input.required<boolean>();
  readonly hasNext = input.required<boolean>();
  readonly previous = output<void>();
  readonly next = output<void>();
  protected readonly text = inject(I18n).texts(COMPONENTS_TEXT);
}
