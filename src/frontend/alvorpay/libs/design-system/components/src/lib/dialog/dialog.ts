import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  effect,
  inject,
  input,
  model,
  viewChild,
} from '@angular/core';
import { I18n } from '@alvorpay/shared/services';
import { IconButton } from '../icon-button/icon-button';
import { COMPONENTS_TEXT } from '../text';

let nextId = 0;

/**
 * A modal dialog. The native element keeps focus inside, closes on Escape and
 * returns focus afterwards. Put buttons in an element with the `dsDialogActions` attribute.
 */
@Component({
  selector: 'ds-dialog',
  imports: [IconButton],
  templateUrl: './dialog.html',
  styleUrl: './dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Dialog {
  readonly open = model(false);
  readonly heading = input.required<string>();
  protected readonly headingId = `ds-dialog-${nextId++}`;
  protected readonly text = inject(I18n).texts(COMPONENTS_TEXT);
  private readonly element = viewChild.required<ElementRef<HTMLDialogElement>>('dialog');

  constructor() {
    effect(() => {
      const dialog = this.element().nativeElement;
      if (this.open() && !dialog.open) {
        dialog.showModal();
      } else if (!this.open() && dialog.open) {
        dialog.close();
      }
    });
  }
}
