import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { Card, EmptyState } from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { I18n, Translations, defineTranslations, usePageTitle } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: {
    heading: 'Ainda em desenvolvimento',
    description: 'Esta área faz parte de uma próxima fase do portal.',
  },
  en: {
    heading: 'Still in development',
    description: 'This area belongs to a later phase of the portal.',
  },
});

export interface PlannedPageText {
  readonly title: string;
  /** What the page waits for. Without it, a general text appears. */
  readonly description?: string;
}

/** Holds the address of a page that is planned. The route passes its `text` as route data. */
@Component({
  selector: 'sh-planned-page',
  imports: [Card, EmptyState, PageContainer, PageHeader],
  templateUrl: './planned-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PlannedPage {
  readonly text = input.required<Translations<PlannedPageText>>();
  private readonly i18n = inject(I18n);
  protected readonly shared = this.i18n.texts(TEXTS);
  protected readonly own = computed(() => this.text()[this.i18n.language()]);

  constructor() {
    usePageTitle(() => this.own().title);
  }
}
