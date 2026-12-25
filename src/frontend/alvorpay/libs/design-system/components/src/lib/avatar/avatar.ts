import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { initials } from '@alvorpay/shared/utilities';

/** Decorative initials. Show the full name beside it, or in the label of the control around it. */
@Component({
  selector: 'ds-avatar',
  templateUrl: './avatar.html',
  styleUrl: './avatar.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { 'aria-hidden': 'true' },
})
export class Avatar {
  readonly name = input.required<string>();
  protected readonly letters = computed(() => initials(this.name()));
}
