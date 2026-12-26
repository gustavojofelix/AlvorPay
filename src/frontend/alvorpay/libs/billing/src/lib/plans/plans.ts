import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { BillingGateway, Plan } from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Badge,
  Button,
  Card,
  Cell,
  ConfirmDialog,
  DataTable,
  EmptyState,
  TableColumn,
  Toaster,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { Formatter, I18n, usePageTitle } from '@alvorpay/shared/services';
import { Action, ErrorState } from '@alvorpay/shared/ui';
import { BILLING_TEXTS } from '../billing-texts';
import { PlanCreation } from '../plan-creation/plan-creation';
import { PLANS_TEXTS } from './texts';

@Component({
  selector: 'bil-plans-page',
  imports: [
    Alert,
    Badge,
    Button,
    Card,
    Cell,
    ConfirmDialog,
    DataTable,
    EmptyState,
    ErrorState,
    PageContainer,
    PageHeader,
    PlanCreation,
  ],
  templateUrl: './plans.html',
  styleUrl: './plans.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PlansPage {
  private readonly gateway = inject(BillingGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  private readonly i18n = inject(I18n);
  protected readonly format = inject(Formatter);
  protected readonly shared = this.i18n.texts(BILLING_TEXTS);
  protected readonly text = this.i18n.texts(PLANS_TEXTS);
  protected readonly canWrite = computed(() => this.session.can('platform:billing:write'));
  protected readonly resource = rxResource({ stream: () => this.gateway.plans() });
  protected readonly plans = computed(() =>
    this.resource.hasValue() ? this.resource.value() : [],
  );
  protected readonly loading = computed(
    () => this.resource.isLoading() && !this.resource.hasValue(),
  );
  protected readonly chosen = signal<Plan | null>(null);
  protected readonly retiring = new Action(this.chosen);
  protected readonly breadcrumbs = computed(() => [
    { label: this.shared().billing, link: '/billing' },
    { label: this.shared().plans },
  ]);
  protected readonly columns = computed<readonly TableColumn[]>(() => {
    const text = this.text();
    return [
      { key: 'name', heading: text.name },
      { key: 'interval', heading: text.interval },
      { key: 'price', heading: text.price, numeric: true },
      { key: 'tax', heading: text.tax, numeric: true },
      { key: 'state', heading: text.state },
      ...(this.canWrite() ? [{ key: 'actions', heading: text.actions }] : []),
    ];
  });

  constructor() {
    usePageTitle(() => this.shared().plans);
  }

  protected async retire({ id }: Plan): Promise<void> {
    if (await this.retiring.run(this.gateway.retirePlan(id))) {
      this.chosen.set(null);
      this.toaster.show(this.text().done);
      this.resource.reload();
    }
  }
}
