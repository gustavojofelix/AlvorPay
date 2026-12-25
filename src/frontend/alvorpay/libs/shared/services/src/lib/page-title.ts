import { effect, inject } from '@angular/core';
import { Title } from '@angular/platform-browser';

/** Sets the browser title of a page, and follows a change of language. */
export function usePageTitle(title: () => string): void {
  const browser = inject(Title);
  effect(() => browser.setTitle(`${title()} · AlvorPay`));
}
