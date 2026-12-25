import { ChangeDetectionStrategy, Component } from '@angular/core';

/** Holds the place of content that is loading. Set its size where it is used. */
@Component({
  selector: 'ds-skeleton',
  templateUrl: './skeleton.html',
  styleUrl: './skeleton.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { 'aria-hidden': 'true' },
})
export class Skeleton {}
