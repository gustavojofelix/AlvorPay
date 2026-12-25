import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Alert, CodeBlock } from '@alvorpay/design-system/components';
import { Icon } from '@alvorpay/design-system/icons';
import { PageContainer } from '@alvorpay/design-system/layouts';
import { I18n, defineTranslations, usePageTitle } from '@alvorpay/shared/services';
import { DocumentationPage } from '../article';
import { CodeExamplesView } from '../code-examples/code-examples';
import { RichText } from '../rich-text/rich-text';

const TEXTS = defineTranslations({
  pt: {
    contents: 'Nesta página',
    around: 'Outras páginas',
    previous: 'Anterior',
    next: 'Seguinte',
  },
  en: { contents: 'On this page', around: 'Other pages', previous: 'Previous', next: 'Next' },
});

/** Shows one article, with its contents and the pages around it. The route passes the inputs. */
@Component({
  selector: 'doc-article-page',
  imports: [Alert, CodeBlock, CodeExamplesView, Icon, PageContainer, RichText, RouterLink],
  templateUrl: './article-page.html',
  styleUrl: './article-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ArticlePage {
  readonly page = input.required<DocumentationPage>();
  readonly previous = input<DocumentationPage>();
  readonly next = input<DocumentationPage>();
  private readonly i18n = inject(I18n);
  protected readonly text = this.i18n.texts(TEXTS);
  protected readonly article = computed(() => this.page().article[this.i18n.language()]);

  constructor() {
    usePageTitle(() => this.article().title);
  }

  protected titleOf(page: DocumentationPage): string {
    return page.article[this.i18n.language()].title;
  }
}
