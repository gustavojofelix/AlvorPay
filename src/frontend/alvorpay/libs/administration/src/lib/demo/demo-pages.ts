import { CursorPage } from '@alvorpay/shared/models';
import { PageRequest } from '@alvorpay/shared/services';

export function pageOf<T extends { readonly id: string }>(
  found: readonly T[],
  limit: number,
): CursorPage<T> {
  const items = found.slice(0, limit);
  return { items, nextCursor: found.length > limit ? items[items.length - 1].id : null };
}

/** Takes rows that are oldest first. The cursor is the ID of the last row shown. */
export function newestFirst<T extends { readonly id: string }>(
  oldestFirst: readonly T[],
  { cursor, limit }: PageRequest,
): CursorPage<T> {
  const rows = [...oldestFirst].reverse();
  const start = cursor ? rows.findIndex((row) => row.id === cursor) + 1 : 0;
  return pageOf(rows.slice(start), limit);
}
