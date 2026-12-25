import { effect, inject } from '@angular/core';
import { Router } from '@angular/router';

/**
 * Reads the `cursor` values of an address: one for every page after the first, up to this one.
 * A cursor only leads forward, so going back needs the earlier ones.
 */
export function cursorTrail(value: string | readonly string[] | undefined): readonly string[] {
  return typeof value === 'string' ? [value] : (value ?? []);
}

/**
 * Opens the first page of a list when its owner changes, such as the merchant.
 * The filters and the page belonged to the owner that was open before.
 */
export function resetListOnChange(owner: () => string | undefined, path: string): void {
  const router = inject(Router);
  let shown = owner();
  effect(() => {
    const current = owner();
    if (current && shown && current !== shown) {
      void router.navigate([path], { replaceUrl: true });
    }
    shown = current ?? shown;
  });
}
