import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { Icon, IconName, Logo } from '@alvorpay/design-system/icons';

export interface SidebarItem {
  readonly label: string;
  readonly icon: IconName;
  readonly link: string;
  /** Set it when another item has an address below this one, so that only one is marked. */
  readonly exact?: boolean;
}

export interface SidebarSection {
  /** Left out for the first section. */
  readonly heading?: string;
  readonly items: readonly SidebarItem[];
}

@Component({
  selector: 'ds-sidebar',
  imports: [Icon, Logo, RouterLink, RouterLinkActive],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Sidebar {
  readonly label = input.required<string>();
  readonly sections = input.required<readonly SidebarSection[]>();
  /** Someone followed a link, so a drawer can close. */
  readonly navigated = output<void>();
}
