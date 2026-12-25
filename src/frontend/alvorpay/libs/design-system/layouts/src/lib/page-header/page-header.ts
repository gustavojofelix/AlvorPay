import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { Breadcrumb, Breadcrumbs } from '@alvorpay/design-system/components';

/** The title of a page. The content holds its actions and filters. */
@Component({
  selector: 'ds-page-header',
  imports: [Breadcrumbs],
  templateUrl: './page-header.html',
  styleUrl: './page-header.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PageHeader {
  readonly heading = input.required<string>();
  readonly description = input<string>();
  readonly breadcrumbs = input<readonly Breadcrumb[]>([]);
}
