import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  booleanAttribute,
  inject,
  input,
} from '@angular/core';
import { Icon } from '@alvorpay/design-system/icons';

/** Use it on `button` for actions and on `a` for navigation. */
@Component({
  // An attribute keeps the native element, with its keyboard and form behaviour.
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'button[dsButton], a[dsButton]',
  imports: [Icon],
  templateUrl: './button.html',
  styleUrl: './button.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    '[class]': 'variant()',
    '[class.small]': 'small()',
    '[class.block]': 'block()',
    '[class.loading]': 'loading()',
    '[attr.aria-busy]': 'loading() || null',
    '[attr.aria-disabled]': 'loading() || null',
  },
})
export class Button {
  readonly variant = input<'primary' | 'secondary' | 'ghost' | 'danger'>('secondary');
  readonly small = input(false, { transform: booleanAttribute });
  readonly block = input(false, { transform: booleanAttribute });
  /** Keeps focus on the button, which disabling it would lose, and ignores further clicks. */
  readonly loading = input(false);

  constructor() {
    // The capture phase comes before any `(click)` of the page. A host listener would come after it,
    // and a second click could then send a request twice.
    inject<ElementRef<HTMLElement>>(ElementRef).nativeElement.addEventListener(
      'click',
      (event) => {
        if (this.loading()) {
          event.preventDefault();
          event.stopImmediatePropagation();
        }
      },
      { capture: true },
    );
  }
}
