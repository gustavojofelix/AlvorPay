import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { CodeBlock, Tabs } from '@alvorpay/design-system/components';
import { I18n, defineTranslations } from '@alvorpay/shared/services';
import { CODE_LANGUAGES, CodeExamples, CodeLanguage } from '../article';
import { CodeLanguageChoice } from './code-language';

const NAMES: Readonly<Record<CodeLanguage, string>> = {
  curl: 'cURL',
  node: 'Node.js',
  csharp: 'C#',
};
const TEXTS = defineTranslations({
  pt: { label: 'Linguagem do exemplo' },
  en: { label: 'Language of the example' },
});

@Component({
  selector: 'doc-code-examples',
  imports: [CodeBlock, Tabs],
  templateUrl: './code-examples.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CodeExamplesView {
  readonly examples = input.required<CodeExamples>();
  private readonly choice = inject(CodeLanguageChoice);
  protected readonly text = inject(I18n).texts(TEXTS);
  private readonly languages = computed(() =>
    CODE_LANGUAGES.filter((language) => this.examples()[language] !== undefined),
  );
  protected readonly tabs = computed(() =>
    this.languages().map((language) => ({ value: language, label: NAMES[language] })),
  );
  /** Not every example exists in the chosen language. */
  protected readonly selected = computed(
    () =>
      this.languages().find((language) => language === this.choice.language()) ??
      this.languages()[0],
  );
  protected readonly name = computed(() => NAMES[this.selected()]);
  protected readonly code = computed(() => this.examples()[this.selected()] ?? '');

  protected choose(value: string): void {
    const language = CODE_LANGUAGES.find((candidate) => candidate === value);
    if (language) {
      this.choice.language.set(language);
    }
  }
}
