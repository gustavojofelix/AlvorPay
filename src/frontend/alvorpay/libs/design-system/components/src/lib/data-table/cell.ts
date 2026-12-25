import { Directive, TemplateRef, inject, input } from '@angular/core';

interface CellContext<Row> {
  readonly $implicit: Row;
}

/**
 * Draws one column: `<ng-template dsCell="amount" [dsCellOf]="rows()" let-row>`.
 * Passing the rows gives `row` its type.
 */
@Directive({ selector: 'ng-template[dsCell]' })
export class Cell<Row> {
  readonly key = input.required<string>({ alias: 'dsCell' });
  // eslint-disable-next-line @angular-eslint/no-input-rename -- structural directives need the prefix
  readonly rows = input.required<readonly Row[]>({ alias: 'dsCellOf' });
  readonly template = inject<TemplateRef<CellContext<Row>>>(TemplateRef);

  static ngTemplateContextGuard<Row>(
    _: Cell<Row>,
    _context: unknown,
  ): _context is CellContext<Row> {
    return true;
  }
}
