import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { Icon } from '@alvorpay/design-system/icons';
import { APP_CONFIG, I18n, defineTranslations } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: { message: 'Demonstração: os dados são fictícios e não há pagamentos reais.' },
  en: { message: 'Demonstration: the data is invented and no payment is real.' },
});

/** Says that data is invented. It decides by itself whether to appear, so no page can forget it. */
@Component({
  selector: 'sh-demonstration-notice',
  imports: [Icon],
  templateUrl: './demonstration-notice.html',
  styleUrl: './demonstration-notice.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DemonstrationNotice {
  protected readonly active = inject(APP_CONFIG).demonstration;
  protected readonly text = inject(I18n).texts(TEXTS);
}
