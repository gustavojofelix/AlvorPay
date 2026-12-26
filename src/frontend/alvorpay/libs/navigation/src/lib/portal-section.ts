import { Permission } from '@alvorpay/authentication';
import { SidebarItem } from '@alvorpay/design-system/layouts';

export interface PortalItem extends SidebarItem {
  /** Hides the item from people who may not open the page. Visitors see every item. */
  readonly permission?: Permission;
}

export interface PortalSection {
  /** Left out for the first section. */
  readonly heading?: string;
  readonly items: readonly PortalItem[];
}
