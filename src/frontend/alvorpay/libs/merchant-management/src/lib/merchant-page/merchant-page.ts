import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
} from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import {
  Merchant,
  MerchantAdministrationGateway,
  MerchantStatusBadge,
} from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Button,
  Card,
  ConfirmDialog,
  Skeleton,
  Toaster,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { Action, ErrorState } from '@alvorpay/shared/ui';
import { MerchantApplications } from '../merchant-applications/merchant-applications';
import { MerchantMembers } from '../merchant-members/merchant-members';
import { MerchantProfileCard } from '../merchant-profile/merchant-profile';
import { PaymentLimitsCard } from '../payment-limits/payment-limits';
import { PaymentMethods } from '../payment-methods/payment-methods';
import { Verification } from '../verification/verification';
import { MERCHANT_PAGE_TEXTS } from './texts';

@Component({
  selector: 'mm-merchant-page',
  imports: [
    Alert,
    Button,
    Card,
    ConfirmDialog,
    ErrorState,
    MerchantApplications,
    MerchantMembers,
    MerchantProfileCard,
    MerchantStatusBadge,
    PageContainer,
    PageHeader,
    PaymentLimitsCard,
    PaymentMethods,
    RouterLink,
    Skeleton,
    Verification,
  ],
  templateUrl: './merchant-page.html',
  styleUrl: './merchant-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MerchantPage {
  /** From the address. */
  readonly id = input.required<string>();
  private readonly gateway = inject(MerchantAdministrationGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(MERCHANT_PAGE_TEXTS);
  protected readonly canWrite = computed(() => this.session.can('platform:merchants:write'));
  protected readonly canSeeAudit = computed(() => this.session.can('platform:audit:read'));
  protected readonly canSeePayments = computed(() => this.session.can('platform:payments:read'));

  protected readonly resource = rxResource({
    params: () => this.id(),
    stream: ({ params }) => this.gateway.merchant(params),
  });
  protected readonly merchant = computed(() =>
    this.resource.hasValue() ? this.resource.value() : null,
  );
  protected readonly heading = computed(() => this.merchant()?.name ?? this.text().title);
  protected readonly breadcrumbs = computed(() => [
    { label: this.text().merchants, link: '/merchants' },
    { label: this.heading() },
  ]);
  protected readonly statusChange = new Action(this.id);
  protected readonly confirming = linkedSignal({ source: this.id, computation: () => false });

  constructor() {
    usePageTitle(() => this.heading());
  }

  protected async changeStatus({ id, status }: Merchant): Promise<void> {
    const suspend = status === 'ACTIVE';
    const done = await this.statusChange.run(
      this.gateway.changeStatus(id, suspend ? 'SUSPENDED' : 'ACTIVE'),
    );
    this.confirming.set(false);
    if (done) {
      this.toaster.show(suspend ? this.text().wasSuspended : this.text().wasActivated);
      this.resource.reload();
    }
  }
}
