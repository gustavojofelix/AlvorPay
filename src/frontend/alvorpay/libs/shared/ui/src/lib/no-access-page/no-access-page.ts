import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Button, EmptyState } from '@alvorpay/design-system/components';
import { I18n, defineTranslations, usePageTitle } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: {
    heading: 'Sem acesso a esta página',
    description: 'A sua função não inclui esta página. Peça acesso a um administrador.',
    home: 'Ir para o início',
  },
  en: {
    heading: 'No access to this page',
    description: 'Your role does not include this page. Ask an administrator for access.',
    home: 'Go to the start',
  },
});

@Component({
  selector: 'sh-no-access-page',
  imports: [Button, EmptyState, RouterLink],
  templateUrl: './no-access-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NoAccessPage {
  protected readonly text = inject(I18n).texts(TEXTS);

  constructor() {
    usePageTitle(() => this.text().heading);
  }
}
