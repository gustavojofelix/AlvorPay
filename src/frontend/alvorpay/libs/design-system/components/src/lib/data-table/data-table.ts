import { NgTemplateOutlet } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  contentChildren,
  input,
} from '@angular/core';
import { Skeleton } from '../skeleton/skeleton';
import { Cell } from './cell';
import { TableColumn } from './table-column';

/** A table that turns into a list of cards where it has little room. More columns need more room. */
@Component({
  selector: 'ds-data-table',
  imports: [NgTemplateOutlet, Skeleton],
  templateUrl: './data-table.html',
  styleUrl: './data-table.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DataTable<Row extends { readonly id: string }> {
  /** Says what the table contains. Only screen readers show it. */
  readonly caption = input.required<string>();
  readonly columns = input.required<readonly TableColumn[]>();
  readonly rows = input.required<readonly Row[]>();
  readonly loading = input(false);
  protected readonly placeholders = [1, 2, 3, 4, 5];
  private readonly cells = contentChildren<Cell<Row>>(Cell);
  protected readonly templates = computed(
    () => new Map(this.cells().map((cell) => [cell.key(), cell.template])),
  );
}
