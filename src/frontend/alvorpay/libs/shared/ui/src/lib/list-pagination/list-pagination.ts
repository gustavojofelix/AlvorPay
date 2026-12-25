import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { Pagination } from '@alvorpay/design-system/components';
import { CursorList, I18n, defineTranslations } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: { page: (page: number) => `Página ${page}` },
  en: { page: (page) => `Page ${page}` },
});

/** The controls of a `cursorList`. Hidden when everything fits on one page. */
@Component({
  selector: 'sh-list-pagination',
  imports: [Pagination],
  templateUrl: './list-pagination.html',
  styleUrl: './list-pagination.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ListPagination {
  readonly list =
    input.required<
      Pick<CursorList<unknown, unknown>, 'pageNumber' | 'hasNext' | 'next' | 'previous'>
    >();
  private readonly text = inject(I18n).texts(TEXTS);
  protected readonly summary = computed(() => this.text().page(this.list().pageNumber()));
}
