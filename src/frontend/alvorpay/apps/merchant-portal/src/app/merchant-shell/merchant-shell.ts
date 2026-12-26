import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { PortalSection, PortalShell } from '@alvorpay/navigation';
import { I18n } from '@alvorpay/shared/services';
import { NAVIGATION, NAVIGATION_TEXTS } from './navigation';

@Component({
  selector: 'mp-merchant-shell',
  imports: [PortalShell],
  templateUrl: './merchant-shell.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MerchantShell {
  private readonly text = inject(I18n).texts(NAVIGATION_TEXTS);
  protected readonly sections = computed<readonly PortalSection[]>(() =>
    NAVIGATION.map(({ heading, items }) => ({
      heading: heading && this.text()[heading],
      items: items.map(({ text, ...item }) => ({ ...item, label: this.text()[text] })),
    })),
  );
}
