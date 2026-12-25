import { ChangeDetectionStrategy, Component, ElementRef, inject, input } from '@angular/core';
import { Icon, IconName } from '@alvorpay/design-system/icons';

/** Use it on `button` or `a` inside a menu. */
@Component({
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'button[dsMenuItem], a[dsMenuItem]',
  imports: [Icon],
  templateUrl: './menu-item.html',
  styleUrl: './menu-item.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    '[attr.role]': "checked() === undefined ? 'menuitem' : 'menuitemradio'",
    '[attr.aria-checked]': 'checked()',
    tabindex: '-1',
  },
})
export class MenuItem {
  readonly icon = input<IconName>();
  /** Set it when the menu offers a choice. */
  readonly checked = input<boolean>();
  private readonly element = inject<ElementRef<HTMLElement>>(ElementRef);

  focus(): void {
    this.element.nativeElement.focus();
  }

  hasFocus(): boolean {
    return this.element.nativeElement === document.activeElement;
  }
}
