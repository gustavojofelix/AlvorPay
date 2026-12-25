import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { EmptyState } from '@alvorpay/design-system/components';
import { I18n, defineTranslations, usePageTitle } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: {
    heading: 'Pagamento não encontrado',
    description: 'Abra a ligação completa que recebeu do comerciante.',
  },
  en: {
    heading: 'Payment not found',
    description: 'Open the full link that you received from the merchant.',
  },
});

/** For any address without a session. Customers have no start page to go to. */
@Component({
  selector: 'co-address-page',
  imports: [EmptyState],
  templateUrl: './address-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AddressPage {
  protected readonly text = inject(I18n).texts(TEXTS);

  constructor() {
    usePageTitle(() => this.text().heading);
  }
}
