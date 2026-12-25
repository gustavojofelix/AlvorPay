import { Injectable, signal } from '@angular/core';
import { CodeLanguage } from '../article';

/** The language of the examples. Choosing one changes every example, until the page is reloaded. */
@Injectable({ providedIn: 'root' })
export class CodeLanguageChoice {
  readonly language = signal<CodeLanguage>('curl');
}
