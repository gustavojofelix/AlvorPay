import { ChangeDetectionStrategy, Component } from '@angular/core';

/** Sets the width and margins of a page. */
@Component({
  selector: 'ds-page-container',
  templateUrl: './page-container.html',
  styleUrl: './page-container.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PageContainer {}
