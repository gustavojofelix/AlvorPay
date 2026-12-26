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
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
} from '@angular/forms';
import { Merchant, MerchantAdministrationGateway } from '@alvorpay/administration';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Button,
  Card,
  Dialog,
  Field,
  Input,
  Toaster,
} from '@alvorpay/design-system/components';
import { DEFAULT_CURRENCY } from '@alvorpay/shared/constants';
import { Money } from '@alvorpay/shared/models';
import { Formatter, I18n } from '@alvorpay/shared/services';
import { Action } from '@alvorpay/shared/ui';
import { parseAmount, toDecimalString } from '@alvorpay/shared/utilities';
import { PAYMENT_LIMITS_TEXTS } from './texts';

const NAMES = ['minAmount', 'maxAmount', 'dailyAmount'] as const;
type LimitName = (typeof NAMES)[number];

/** Null for an empty field, which means no limit. */
function readLimit(text: string): Money | null {
  const amount = text.trim() ? parseAmount(text, DEFAULT_CURRENCY) : null;
  return amount === null ? null : { amount, currency: DEFAULT_CURRENCY };
}

function limitValidator({ value }: AbstractControl<string>): ValidationErrors | null {
  return !value.trim() || (readLimit(value)?.amount ?? 0) > 0 ? null : { amount: true };
}

function limitControl(): FormControl<string> {
  return new FormControl('', { nonNullable: true, validators: limitValidator });
}

/** How much a merchant may collect, per payment and per day. */
@Component({
  selector: 'mm-payment-limits',
  imports: [Alert, Button, Card, Dialog, Field, Input, ReactiveFormsModule],
  templateUrl: './payment-limits.html',
  styleUrl: './payment-limits.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PaymentLimitsCard {
  readonly merchant = input.required<Merchant>();
  readonly changed = output<void>();
  private readonly gateway = inject(MerchantAdministrationGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  private readonly format = inject(Formatter);
  private readonly merchantId = computed(() => this.merchant().id);
  protected readonly text = inject(I18n).texts(PAYMENT_LIMITS_TEXTS);
  protected readonly names = NAMES;
  protected readonly formId = 'mm-payment-limits';
  protected readonly canWrite = computed(() => this.session.can('platform:merchants:write'));
  protected readonly saving = new Action(this.merchantId);
  protected readonly problem = signal<string | null>(null);
  protected readonly open = linkedSignal({ source: this.merchantId, computation: () => false });
  protected readonly form = new FormGroup({
    minAmount: limitControl(),
    maxAmount: limitControl(),
    dailyAmount: limitControl(),
  });

  protected describe(limit: Money | null): string {
    return limit ? this.format.money(limit) : this.text().none;
  }

  protected errorOf(name: LimitName): string | null {
    const control = this.form.controls[name];
    return control.touched && control.invalid ? this.text().amountError : null;
  }

  protected start(): void {
    const { minAmount, maxAmount, dailyAmount } = this.merchant().limits;
    const write = (limit: Money | null) => (limit ? toDecimalString(limit) : '');
    this.saving.clear();
    this.problem.set(null);
    this.form.reset({
      minAmount: write(minAmount),
      maxAmount: write(maxAmount),
      dailyAmount: write(dailyAmount),
    });
    this.open.set(true);
  }

  protected async save(): Promise<void> {
    this.form.markAllAsTouched();
    this.problem.set(null);
    if (this.form.invalid) {
      return;
    }
    const typed = this.form.getRawValue();
    const limits = {
      minAmount: readLimit(typed.minAmount),
      maxAmount: readLimit(typed.maxAmount),
      dailyAmount: readLimit(typed.dailyAmount),
    };
    const given = NAMES.flatMap((name) => limits[name]?.amount ?? []);
    if (given.some((amount, index) => index > 0 && amount < given[index - 1])) {
      this.problem.set(this.text().order);
      return;
    }
    if (await this.saving.run(this.gateway.changeLimits(this.merchantId(), limits))) {
      this.open.set(false);
      this.toaster.show(this.text().saved);
      this.changed.emit();
    }
  }
}
