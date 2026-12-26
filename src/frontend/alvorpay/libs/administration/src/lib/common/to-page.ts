import { CursorPage } from '@alvorpay/shared/models';

interface PageDto<Dto> {
  readonly items: readonly Dto[];
  readonly nextCursor: string | null;
}

export function toPage<Dto, Row>(convert: (dto: Dto) => Row) {
  return ({ items, nextCursor }: PageDto<Dto>): CursorPage<Row> => ({
    items: items.map(convert),
    nextCursor,
  });
}
