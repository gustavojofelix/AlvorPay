import { ChangeDetectionStrategy, Component, input } from '@angular/core';

let nextId = 0;

/** A titled section. Put controls for the header in an element with `dsCardActions`. */
@Component({
  selector: 'ds-card',
  templateUrl: './card.html',
  styleUrl: './card.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Card {
  readonly heading = input<string>();
  readonly description = input<string>();
  protected readonly headingId = `ds-card-${nextId++}`;
}
