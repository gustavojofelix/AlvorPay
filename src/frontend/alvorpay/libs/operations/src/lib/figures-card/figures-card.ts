import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Alert, Button, Card, Skeleton } from '@alvorpay/design-system/components';
import { ErrorState } from '@alvorpay/shared/ui';

export interface Figure {
  readonly label: string;
  readonly value: string;
}

/** The figures of one area, with a link to its page. */
@Component({
  selector: 'op-figures-card',
  imports: [Alert, Button, Card, ErrorState, RouterLink, Skeleton],
  templateUrl: './figures-card.html',
  styleUrl: './figures-card.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FiguresCard {
  readonly heading = input.required<string>();
  /** Left out for someone who may not open the page behind it. */
  readonly link = input<string>();
  readonly linkLabel = input<string>();
  /** Null while loading. */
  readonly figures = input.required<readonly Figure[] | null>();
  readonly warning = input<string | null>(null);
  readonly error = input<Error>();
  readonly retried = output<void>();
}
