import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { Skeleton } from '../skeleton/skeleton';

/** One figure with its name. The content is an optional note under it. */
@Component({
  selector: 'ds-stat-card',
  imports: [Skeleton],
  templateUrl: './stat-card.html',
  styleUrl: './stat-card.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StatCard {
  readonly label = input.required<string>();
  /** Leave it null while loading. */
  readonly value = input.required<string | null>();
}
