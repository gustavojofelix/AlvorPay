import { ChangeDetectionStrategy, Component, inject, input, signal } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { MerchantAccount, SessionStore } from '@alvorpay/authentication';
import {
  Avatar,
  Button,
  Dialog,
  EmptyState,
  IconButton,
  Menu,
  MenuItem,
  Toaster,
} from '@alvorpay/design-system/components';
import { Icon } from '@alvorpay/design-system/icons';
import { AppShell, Sidebar, SidebarSection, TopBar } from '@alvorpay/design-system/layouts';
import { I18n } from '@alvorpay/shared/services';
import { initials } from '@alvorpay/shared/utilities';
import { DemonstrationNotice, PreferencesMenu } from '@alvorpay/shared/ui';
import { PORTAL_SHELL_TEXTS } from './texts';

/** The frame around the pages of a portal. Visitors who are not signed in get a link to do so. Each portal passes its own sections. */
@Component({
  selector: 'nav-portal-shell',
  imports: [
    AppShell,
    Avatar,
    Button,
    DemonstrationNotice,
    Dialog,
    EmptyState,
    Icon,
    IconButton,
    Menu,
    MenuItem,
    PreferencesMenu,
    RouterLink,
    RouterOutlet,
    Sidebar,
    TopBar,
  ],
  templateUrl: './portal-shell.html',
  styleUrl: './portal-shell.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PortalShell {
  readonly sections = input.required<readonly SidebarSection[]>();
  /** Names the portal in the top bar for people who belong to no merchant. */
  readonly area = input<string>();
  private readonly router = inject(Router);
  private readonly toaster = inject(Toaster);
  protected readonly session = inject(SessionStore);
  protected readonly text = inject(I18n).texts(PORTAL_SHELL_TEXTS);
  protected readonly initials = initials;
  protected readonly drawerOpen = signal(false);
  protected readonly notificationsOpen = signal(false);

  protected chooseMerchant(merchant: MerchantAccount): void {
    this.session.chooseMerchant(merchant.id);
  }

  protected async signOut(): Promise<void> {
    try {
      await this.session.signOut();
      await this.router.navigateByUrl('/login');
    } catch {
      this.toaster.show(this.text().signOutFailed, 'danger');
    }
  }
}
