import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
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
import { AppShell, Sidebar, TopBar } from '@alvorpay/design-system/layouts';
import { I18n } from '@alvorpay/shared/services';
import { initials } from '@alvorpay/shared/utilities';
import { DemonstrationNotice, PreferencesMenu } from '@alvorpay/shared/ui';
import { PortalSection } from '../portal-section';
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
  readonly sections = input.required<readonly PortalSection[]>();
  /** Names the portal in the top bar for people who belong to no merchant. */
  readonly area = input<string>();
  /** Whom the pages are for. Anyone else who is signed in gets an explanation instead. */
  readonly audience = input<'merchants' | 'staff' | 'everyone'>('everyone');
  private readonly router = inject(Router);
  private readonly toaster = inject(Toaster);
  protected readonly session = inject(SessionStore);
  protected readonly text = inject(I18n).texts(PORTAL_SHELL_TEXTS);
  protected readonly initials = initials;
  /** The server refuses the hidden pages too. */
  protected readonly visibleSections = computed(() =>
    this.sections()
      .map(({ heading, items }) => ({
        heading,
        items: items.filter(
          ({ permission }) =>
            !permission || !this.session.signedIn() || this.session.can(permission),
        ),
      }))
      .filter(({ items }) => items.length > 0),
  );
  protected readonly refusal = computed(() => {
    if (!this.session.signedIn()) {
      return null;
    }
    if (this.audience() === 'staff' && !this.session.staff()) {
      return this.text().staffOnly;
    }
    return this.audience() === 'merchants' && !this.session.merchant()
      ? this.text().merchantsOnly
      : null;
  });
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
