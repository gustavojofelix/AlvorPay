import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { MOCK_PROVIDER } from '@alvorpay/administration';
import { Badge } from '@alvorpay/design-system/components';
import { I18n, defineTranslations } from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: { simulated: 'Simulado' },
  en: { simulated: 'Simulated' },
});

/** The code of a provider, or a plain warning that it only imitates one. */
@Component({
  selector: 'op-provider-name',
  imports: [Badge],
  templateUrl: './provider-name.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProviderName {
  readonly code = input.required<string>();
  protected readonly mock = MOCK_PROVIDER;
  protected readonly text = inject(I18n).texts(TEXTS);
}
