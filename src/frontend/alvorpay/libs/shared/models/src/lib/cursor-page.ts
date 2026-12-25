/** One page of a list, newest first. */
export interface CursorPage<T> {
  readonly items: readonly T[];
  /** Send it as the next cursor. Null on the last page. */
  readonly nextCursor: string | null;
}
