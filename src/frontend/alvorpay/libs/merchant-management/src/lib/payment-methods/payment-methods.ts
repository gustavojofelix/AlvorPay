import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
  output,
  signal,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { Merchant, MerchantAdministrationGateway } from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Badge,
  Button,
  Card,
  ConfirmDialog,
  Toaster,
} from '@alvorpay/design-system/components';
import { PAYMENT_METHODS, PAYMENT_METHOD_NAMES, PaymentMethod } from '@alvorpay/payments';
import { I18n } from '@alvorpay/shared/services';
import { Action } from '@alvorpay/shared/ui';
import { PAYMENT_METHODS_TEXTS } from './texts';

/** Which methods a merchant may use for new payments. */
@Component({
  selector: 'mm-payment-methods',
  imports: [Alert, Badge, Button, Card, ConfirmDialog, RouterLink],
  templateUrl: './payment-methods.html',
  styleUrl: './payment-methods.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PaymentMethods {
  readonly merchant = input.required<Merchant>();
  readonly changed = output<void>();
  private readonly gateway = inject(MerchantAdministrationGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  private readonly merchantId = computed(() => this.merchant().id);
  protected readonly text = inject(I18n).texts(PAYMENT_METHODS_TEXTS);
  protected readonly canWrite = computed(() => this.session.can('platform:merchants:write'));
  protected readonly canSeeProviders = computed(() => this.session.can('platform:providers:read'));
  protected readonly names = PAYMENT_METHOD_NAMES;
  protected readonly change = new Action(this.merchantId);
  /** The method of the running change, whose button shows it. */
  protected readonly changing = signal<PaymentMethod | null>(null);
  protected readonly disabling = linkedSignal({
    source: this.merchantId,
    computation: (): PaymentMethod | null => null,
  });
  protected readonly methods = computed(() =>
    PAYMENT_METHODS.map((method) => ({
      method,
      enabled: this.merchant().paymentMethods.includes(method),
    })),
  );

  protected async set(method: PaymentMethod, enabled: boolean): Promise<void> {
    if (this.change.busy()) {
      return;
    }
    this.changing.set(method);
    const done = await this.change.run(
      this.gateway.changePaymentMethod(this.merchantId(), method, enabled),
    );
    this.changing.set(null);
    this.disabling.set(null);
    if (done) {
      const name = this.names[method];
      const text = this.text();
      this.toaster.show(enabled ? text.wasEnabled(name) : text.wasDisabled(name));
      this.changed.emit();
    }
  }
}
