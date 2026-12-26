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
import { Merchant, MerchantAdministrationGateway } from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import { Button, Card, Dialog, EmptyState, Toaster } from '@alvorpay/design-system/components';
import { I18n } from '@alvorpay/shared/services';
import { Action, ErrorState } from '@alvorpay/shared/ui';
import { ApplicationsTable } from '../applications-table/applications-table';
import { NameForm } from '../name-form/name-form';
import { MERCHANT_APPLICATIONS_TEXTS } from './texts';

const SHOWN = 5;

/** The latest applications of one merchant, and the form that registers another. */
@Component({
  selector: 'mm-merchant-applications',
  imports: [ApplicationsTable, Button, Card, Dialog, EmptyState, ErrorState, NameForm, RouterLink],
  templateUrl: './merchant-applications.html',
  styleUrl: './merchant-applications.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MerchantApplications {
  readonly merchant = input.required<Merchant>();
  private readonly gateway = inject(MerchantAdministrationGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  protected readonly merchantId = computed(() => this.merchant().id);
  protected readonly text = inject(I18n).texts(MERCHANT_APPLICATIONS_TEXTS);
  protected readonly canWrite = computed(() => this.session.can('platform:merchants:write'));
  protected readonly registration = new Action(this.merchantId);
  protected readonly registering = linkedSignal({
    source: this.merchantId,
    computation: () => false,
  });
  protected readonly resource = rxResource({
    params: () => this.merchantId(),
    stream: ({ params }) => this.gateway.applications({ merchant: params, limit: SHOWN }),
  });
  protected readonly applications = computed(() =>
    this.resource.hasValue() ? this.resource.value().items : [],
  );

  protected openRegistration(): void {
    this.registration.clear();
    this.registering.set(true);
  }

  protected async register(name: string): Promise<void> {
    const done = await this.registration.run(
      this.gateway.registerApplication(this.merchantId(), name),
    );
    if (done) {
      this.registering.set(false);
      this.toaster.show(this.text().registered);
      this.resource.reload();
    }
  }
}
