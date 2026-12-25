import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Button, EmptyState } from '@alvorpay/design-system/components';
import { I18n, defineTranslations, usePageTitle } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: {
    heading: 'Página não encontrada',
    description: 'O endereço pode estar errado ou a página pode ter sido movida.',
    home: 'Ir para o início',
  },
  en: {
    heading: 'Page not found',
    description: 'The address may be wrong, or the page may have moved.',
    home: 'Go to the start',
  },
});

@Component({
  selector: 'sh-not-found-page',
  imports: [Button, EmptyState, RouterLink],
  templateUrl: './not-found-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NotFoundPage {
  protected readonly text = inject(I18n).texts(TEXTS);

  constructor() {
    usePageTitle(() => this.text().heading);
  }
}
