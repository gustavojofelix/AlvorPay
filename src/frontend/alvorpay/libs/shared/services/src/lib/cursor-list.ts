import { Signal, computed, inject } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { Observable } from 'rxjs';
import { CursorPage } from '@alvorpay/shared/models';

export interface PageRequest {
  readonly limit: number;
  readonly cursor?: string;
}

/** One page of a list whose filter and position are in the address. */
export interface CursorList<Row, Filter> {
  readonly rows: Signal<readonly Row[]>;
  readonly error: Signal<Error | undefined>;
  /** Only the first load of a page. Refreshing keeps the rows in place. */
  readonly loading: Signal<boolean>;
  readonly refreshing: Signal<boolean>;
  /** Counted from 1. A cursor list has no total. */
  readonly pageNumber: Signal<number>;
  readonly hasNext: Signal<boolean>;
  reload(): void;
  next(): void;
  previous(): void;
  /** Opens the first page with another filter. Empty values are left out of the address. */
  filter(filter: Filter): void;
}

/** Call it while a page is created. The names in the filter are the names in the address. */
export function cursorList<Row, Filter extends object>(options: {
  readonly path: string;
  readonly pageSize: number;
  /** Read with `cursorTrail`. */
  readonly cursor: Signal<readonly string[]>;
  readonly filter: () => Filter;
  readonly load: (request: Filter & PageRequest) => Observable<CursorPage<Row>>;
}): CursorList<Row, Filter> {
  const router = inject(Router);
  const page = rxResource({
    params: () => ({
      ...options.filter(),
      limit: options.pageSize,
      cursor: options.cursor().at(-1),
    }),
    stream: ({ params }) => options.load(params),
  });
  const nextCursor = computed(() => (page.hasValue() ? page.value().nextCursor : null));

  const open = (filter: Filter, cursor: readonly string[]) => {
    const filled = Object.entries(filter).map(([name, value]) => [name, value || null]);
    void router.navigate([options.path], {
      queryParams: { ...Object.fromEntries(filled), cursor: cursor.length > 0 ? cursor : null },
    });
  };

  return {
    rows: computed(() => (page.hasValue() ? page.value().items : [])),
    error: page.error,
    loading: computed(() => page.isLoading() && !page.hasValue()),
    refreshing: page.isLoading,
    pageNumber: computed(() => options.cursor().length + 1),
    hasNext: computed(() => nextCursor() !== null),
    reload: () => void page.reload(),
    next: () => {
      const next = nextCursor();
      if (next) {
        open(options.filter(), [...options.cursor(), next]);
      }
    },
    previous: () => open(options.filter(), options.cursor().slice(0, -1)),
    filter: (filter) => open(filter, []),
  };
}
