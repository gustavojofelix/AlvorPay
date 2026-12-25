import { DOCUMENT, Injectable, computed, effect, inject, signal } from '@angular/core';
import { STORAGE_KEYS } from '@alvorpay/shared/constants';
import { Preferences } from './preferences';

export const THEME_PREFERENCES = ['light', 'dark', 'system'] as const;
export type ThemePreference = (typeof THEME_PREFERENCES)[number];

@Injectable({ providedIn: 'root' })
export class Theme {
  private readonly preferences = inject(Preferences);
  private readonly document = inject(DOCUMENT);
  private readonly systemIsDark = signal(false);
  private readonly chosen = signal<ThemePreference>(
    this.preferences.read(STORAGE_KEYS.theme, THEME_PREFERENCES) ?? 'system',
  );

  readonly preference = this.chosen.asReadonly();
  readonly active = computed<'light' | 'dark'>(() => {
    const preference = this.chosen();
    return preference === 'system' ? (this.systemIsDark() ? 'dark' : 'light') : preference;
  });

  constructor() {
    const query = this.document.defaultView?.matchMedia?.('(prefers-color-scheme: dark)');
    if (query) {
      this.systemIsDark.set(query.matches);
      query.addEventListener('change', (event) => this.systemIsDark.set(event.matches));
    }
    effect(() => {
      this.document.documentElement.dataset['theme'] = this.active();
    });
  }

  choose(preference: ThemePreference): void {
    this.chosen.set(preference);
    this.preferences.write(STORAGE_KEYS.theme, preference);
  }
}
