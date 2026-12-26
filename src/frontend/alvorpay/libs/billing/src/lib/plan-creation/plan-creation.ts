import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  output,
  signal,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  BillingGateway,
  MAX_PLAN_CODE_LENGTH,
  MAX_PLAN_DESCRIPTION_LENGTH,
  MAX_PLAN_NAME_LENGTH,
  PLAN_INTERVALS,
  PlanInterval,
} from '@alvorpay/administration';
import {
  Alert,
  Button,
  Dialog,
  Field,
  Input,
  Select,
  TextArea,
  Toaster,
} from '@alvorpay/design-system/components';
import { I18n } from '@alvorpay/shared/services';
import { Action } from '@alvorpay/shared/ui';
import { amountValidator, readAmount } from '../amounts';
import { BILLING_TEXTS } from '../billing-texts';
import { PLAN_CREATION_TEXTS } from './texts';

@Component({
  selector: 'bil-plan-creation',
  imports: [Alert, Button, Dialog, Field, Input, ReactiveFormsModule, Select, TextArea],
  templateUrl: './plan-creation.html',
  styleUrl: './plan-creation.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PlanCreation {
  readonly created = output<void>();
  private readonly gateway = inject(BillingGateway);
  private readonly toaster = inject(Toaster);
  private readonly i18n = inject(I18n);
  protected readonly shared = this.i18n.texts(BILLING_TEXTS);
  protected readonly text = this.i18n.texts(PLAN_CREATION_TEXTS);
  protected readonly formId = 'bil-plan-creation';
  protected readonly open = signal(false);
  protected readonly creating = new Action();
  protected readonly intervals = computed(() =>
    PLAN_INTERVALS.map((interval) => ({
      value: interval,
      label: this.shared().intervals[interval],
    })),
  );
  protected readonly form = new FormGroup({
    code: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.pattern(/^[A-Z0-9_-]+$/),
        Validators.maxLength(MAX_PLAN_CODE_LENGTH),
      ],
    }),
    name: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.pattern(/\S/),
        Validators.maxLength(MAX_PLAN_NAME_LENGTH),
      ],
    }),
    description: new FormControl('', {
      nonNullable: true,
      validators: Validators.maxLength(MAX_PLAN_DESCRIPTION_LENGTH),
    }),
    interval: new FormControl<PlanInterval>('MONTHLY', { nonNullable: true }),
    price: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, amountValidator],
    }),
    tax: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, amountValidator],
    }),
  });

  protected errorOf(name: 'code' | 'name' | 'description' | 'price' | 'tax'): string | null {
    const control = this.form.controls[name];
    if (!control.touched || control.valid) {
      return null;
    }
    switch (name) {
      case 'code':
        return this.text().codeError(MAX_PLAN_CODE_LENGTH);
      case 'name':
        return this.text().nameError(MAX_PLAN_NAME_LENGTH);
      case 'description':
        return this.text().descriptionError(MAX_PLAN_DESCRIPTION_LENGTH);
      default:
        return this.shared().amountError;
    }
  }

  protected start(): void {
    this.creating.clear();
    this.form.reset();
    this.open.set(true);
  }

  protected async send(): Promise<void> {
    this.form.markAllAsTouched();
    const { code, name, description, interval, price, tax } = this.form.getRawValue();
    const priceMinorUnits = readAmount(price);
    const taxMinorUnits = readAmount(tax);
    if (this.form.invalid || priceMinorUnits === null || taxMinorUnits === null) {
      return;
    }
    const plan = {
      code,
      name: name.trim(),
      description: description.trim() || null,
      interval,
      priceMinorUnits,
      taxMinorUnits,
    };
    if (await this.creating.run(this.gateway.createPlan(plan))) {
      this.open.set(false);
      this.toaster.show(this.text().done);
      this.created.emit();
    }
  }
}
