import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { SidebarSection } from '@alvorpay/design-system/layouts';
import { PortalShell } from '@alvorpay/navigation';
import { I18n } from '@alvorpay/shared/services';
import { NAVIGATION, NAVIGATION_TEXTS } from './navigation';

@Component({
  selector: 'ap-admin-shell',
  imports: [PortalShell],
  templateUrl: './admin-shell.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AdminShell {
  private readonly text = inject(I18n).texts(NAVIGATION_TEXTS);
  protected readonly area = computed(() => this.text().area);
  protected readonly sections = computed<readonly SidebarSection[]>(() =>
    NAVIGATION.map(({ heading, items }) => ({
      heading: heading && this.text()[heading],
      items: items.map(({ text, icon, link }) => ({ label: this.text()[text], icon, link })),
    })),
  );
}
