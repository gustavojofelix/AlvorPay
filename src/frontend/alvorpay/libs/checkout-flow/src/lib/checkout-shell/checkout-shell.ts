import { ChangeDetectionStrategy, Component, computed, effect, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { filter, map, startWith } from 'rxjs';
import { Button, EmptyState, Skeleton } from '@alvorpay/design-system/components';
import { Logo } from '@alvorpay/design-system/icons';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { DemonstrationNotice, ErrorState, PreferencesMenu } from '@alvorpay/shared/ui';
import { Checkout } from '../checkout';
import { SHELL_TEXTS } from './texts';

/** The order beside the page that its state calls for. It corrects an address that says otherwise. */
@Component({
  selector: 'chk-checkout-shell',
  imports: [
    Button,
    DemonstrationNotice,
    EmptyState,
    ErrorState,
    Logo,
    PreferencesMenu,
    RouterOutlet,
    Skeleton,
  ],
  templateUrl: './checkout-shell.html',
  styleUrl: './checkout-shell.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [Checkout],
})
export class CheckoutShell {
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  protected readonly checkout = inject(Checkout);
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(SHELL_TEXTS);

  private readonly addressed = toSignal(
    this.router.events.pipe(
      filter((event) => event instanceof NavigationEnd),
      startWith(null),
      map(() => this.route.snapshot.firstChild?.routeConfig?.path ?? ''),
    ),
    { requireSync: true },
  );
  protected readonly ready = computed(() => this.addressed() === this.checkout.page());
  protected readonly closed = computed(() => {
    const session = this.checkout.session();
    return !!session && !session.payment && !session.acceptsPayment;
  });
  /** The merchant chooses this address, so only a secure web address becomes a link. */
  protected readonly returnUrl = computed(() => {
    const url = this.checkout.session()?.returnUrl;
    return url && URL.canParse(url) && new URL(url).protocol === 'https:' ? url : null;
  });

  constructor() {
    usePageTitle(() => this.text().titles[this.checkout.page() || 'pay']);
    effect(() => {
      if (this.checkout.session() && !this.ready()) {
        const page = this.checkout.page();
        void this.router.navigate(page ? [page] : ['.'], {
          relativeTo: this.route,
          replaceUrl: true,
        });
      }
    });
  }
}
