import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Icon } from '@alvorpay/design-system/icons';
import { I18n } from '@alvorpay/shared/services';
import { COMPONENTS_TEXT } from '../text';

export interface Breadcrumb {
  readonly label: string;
  /** Leave it out for the current page. */
  readonly link?: string;
}

@Component({
  selector: 'ds-breadcrumbs',
  imports: [Icon, RouterLink],
  templateUrl: './breadcrumbs.html',
  styleUrl: './breadcrumbs.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Breadcrumbs {
  readonly items = input.required<readonly Breadcrumb[]>();
  protected readonly text = inject(I18n).texts(COMPONENTS_TEXT);
}
