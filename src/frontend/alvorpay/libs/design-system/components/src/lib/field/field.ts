import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { Icon } from '@alvorpay/design-system/icons';

let nextId = 0;

/** Label, hint and error of one control. The control inside reads its ID and state from here. */
@Component({
  selector: 'ds-field',
  imports: [Icon],
  templateUrl: './field.html',
  styleUrl: './field.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Field {
  readonly label = input.required<string>();
  readonly hint = input<string>();
  /** Set it only when the person should see it. Any text marks the control as invalid. */
  readonly error = input<string | null>();

  readonly controlId = `ds-field-${nextId++}`;
  readonly labelId = `${this.controlId}-label`;
  readonly messageId = `${this.controlId}-message`;
  readonly invalid = computed(() => !!this.error());
  readonly describedBy = computed(() => (this.error() || this.hint() ? this.messageId : null));
}
