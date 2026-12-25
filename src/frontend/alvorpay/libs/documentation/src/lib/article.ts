import { IconName } from '@alvorpay/design-system/icons';
import { Translations } from '@alvorpay/shared/services';

export const CODE_LANGUAGES = ['curl', 'node', 'csharp'] as const;
export type CodeLanguage = (typeof CODE_LANGUAGES)[number];
/** The same example in the languages that have one. */
export type CodeExamples = Readonly<Partial<Record<CodeLanguage, string>>>;

/** Text in which `code` stands between backticks and links are written as `[label](/address)`. */
export type RichText = string;

export type Block =
  | { readonly kind: 'text'; readonly text: RichText }
  | { readonly kind: 'note'; readonly tone: 'info' | 'warning'; readonly text: RichText }
  | { readonly kind: 'list'; readonly items: readonly RichText[] }
  | { readonly kind: 'steps'; readonly items: readonly RichText[] }
  | { readonly kind: 'code'; readonly label: string; readonly code: string }
  | { readonly kind: 'examples'; readonly examples: CodeExamples }
  | { readonly kind: 'endpoint'; readonly method: 'GET' | 'POST'; readonly path: string }
  | {
      readonly kind: 'table';
      /** Says what the table contains. Only screen readers show it. */
      readonly caption: string;
      readonly headings: readonly string[];
      readonly rows: readonly (readonly RichText[])[];
    }
  | {
      readonly kind: 'links';
      readonly links: readonly {
        readonly icon: IconName;
        readonly title: string;
        readonly description: string;
        readonly link: string;
      }[];
    };

export interface ArticleSection {
  /** Part of the address, so it is the same in every language. */
  readonly id: string;
  readonly heading: string;
  readonly blocks: readonly Block[];
}

export interface Article {
  readonly title: string;
  readonly lead: string;
  readonly sections: readonly ArticleSection[];
}

export interface DocumentationPage {
  readonly path: string;
  readonly article: Translations<Article>;
}
