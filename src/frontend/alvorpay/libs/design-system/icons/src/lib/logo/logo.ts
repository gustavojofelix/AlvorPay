import { ChangeDetectionStrategy, Component, input } from '@angular/core';

/** The sun rising over a horizon: "alvor" is the first light of the day. */
@Component({
  selector: 'ds-logo',
  templateUrl: './logo.html',
  styleUrl: './logo.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '[class.on-brand]': 'onBrand()' },
})
export class Logo {
  /** Set it on the dark brand surface. */
  readonly onBrand = input(false);
}
