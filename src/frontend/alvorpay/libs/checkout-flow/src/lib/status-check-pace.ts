import { InjectionToken } from '@angular/core';

/** How long to wait before asking for the result again, given how long the customer has waited. */
export type StatusCheckPace = (waited: number) => number;

/** Often at first, when most customers confirm. A result can take hours, so it slows down. */
export const STATUS_CHECK_PACE = new InjectionToken<StatusCheckPace>('STATUS_CHECK_PACE', {
  providedIn: 'root',
  factory: () => (waited) => (waited < 60_000 ? 3_000 : waited < 300_000 ? 10_000 : 30_000),
});
