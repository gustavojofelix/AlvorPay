import { DOCUMENT, Injectable, Signal, computed, effect, inject, signal } from '@angular/core';
import {
  DEFAULT_LANGUAGE,
  LANGUAGES,
  LOCALES,
  Language,
  STORAGE_KEYS,
} from '@alvorpay/shared/constants';
import { Preferences } from '../preferences';
import { Translations } from './translations';

@Injectable({ providedIn: 'root' })
export class I18n {
  private readonly preferences = inject(Preferences);
  private readonly document = inject(DOCUMENT);
  private readonly chosen = signal<Language>(
    this.preferences.read(STORAGE_KEYS.language, LANGUAGES) ?? DEFAULT_LANGUAGE,
  );

  readonly language = this.chosen.asReadonly();
  readonly locale = computed(() => LOCALES[this.chosen()]);

  constructor() {
    effect(() => {
      this.document.documentElement.lang = this.locale();
    });
  }

  choose(language: Language): void {
    this.chosen.set(language);
    this.preferences.write(STORAGE_KEYS.language, language);
  }

  /** The texts in the current language. They follow a change of language at once. */
  texts<T>(translations: Translations<T>): Signal<T> {
    return computed(() => translations[this.chosen()]);
  }
}
