import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  output,
  signal,
} from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { BillingGateway, MerchantPicker } from '@alvorpay/administration';
import {
  Alert,
  Button,
  DatePicker,
  Dialog,
  Field,
  Select,
  Toaster,
} from '@alvorpay/design-system/components';
import { Clock, Formatter, I18n, defineTranslations } from '@alvorpay/shared/services';
import { Action, ErrorState } from '@alvorpay/shared/ui';
import { addDays } from '@alvorpay/shared/utilities';
import { BILLING_TEXTS } from '../billing-texts';

/** The rule of the Billing module. */
const MAX_DAYS_IN_THE_PAST = 31;

const TEXTS = defineTranslations({
  pt: {
    start: 'Iniciar subscrição',
    explanation: 'O comerciante pode ter uma subscrição de cada vez.',
    plan: 'Plano',
    choosePlan: 'Escolha um plano',
    noPlan: 'Crie primeiro um plano.',
    startsOn: 'Primeiro dia',
    startsOnHint: 'Até 31 dias no passado.',
    required: 'Preencha este campo.',
    noMerchant: 'Escolha um comerciante.',
    send: 'Iniciar',
    done: 'Subscrição iniciada.',
  },
  en: {
    start: 'Start subscription',
    explanation: 'A merchant can have one subscription at a time.',
    plan: 'Plan',
    choosePlan: 'Choose a plan',
    noPlan: 'Create a plan first.',
    startsOn: 'First day',
    startsOnHint: 'Up to 31 days in the past.',
    required: 'Fill in this field.',
    noMerchant: 'Choose a merchant.',
    send: 'Start',
    done: 'Subscription started.',
  },
});

@Component({
  selector: 'bil-subscription-start',
  imports: [
    Alert,
    Button,
    DatePicker,
    Dialog,
    ErrorState,
    Field,
    MerchantPicker,
    ReactiveFormsModule,
    Select,
  ],
  templateUrl: './subscription-start.html',
  styleUrl: './subscription-start.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SubscriptionStart {
  readonly started = output<void>();
  private readonly gateway = inject(BillingGateway);
  private readonly toaster = inject(Toaster);
  private readonly format = inject(Formatter);
  private readonly i18n = inject(I18n);
  private readonly shared = this.i18n.texts(BILLING_TEXTS);
  protected readonly text = this.i18n.texts(TEXTS);
  protected readonly formId = 'bil-subscription-start';
  private readonly today = inject(Clock).today();
  protected readonly firstDay = addDays(this.today, -MAX_DAYS_IN_THE_PAST);
  protected readonly open = signal(false);
  protected readonly merchantId = signal<string | null>(null);
  protected readonly problem = signal<string | null>(null);
  protected readonly starting = new Action();
  protected readonly plans = rxResource({
    params: () => this.open() || undefined,
    stream: () => this.gateway.plans(),
  });
  protected readonly options = computed(() =>
    (this.plans.hasValue() ? this.plans.value() : [])
      .filter(({ isRetired }) => !isRetired)
      .map(({ id, name, price, interval }) => ({
        value: id,
        label: `${name}: ${this.format.money(price)}, ${this.shared().intervals[interval]}`,
      })),
  );
  protected readonly form = new FormGroup({
    plan: new FormControl('', { nonNullable: true, validators: Validators.required }),
    startsOn: new FormControl('', {
      nonNullable: true,
      validators: ({ value }) => (value >= this.firstDay ? null : { day: true }),
    }),
  });

  protected errorOf(name: 'plan' | 'startsOn'): string | null {
    const control = this.form.controls[name];
    if (!control.touched || control.valid) {
      return null;
    }
    return control.value ? this.text().startsOnHint : this.text().required;
  }

  protected start(): void {
    this.starting.clear();
    this.problem.set(null);
    this.merchantId.set(null);
    this.form.reset({ plan: '', startsOn: this.today });
    this.open.set(true);
  }

  protected async send(): Promise<void> {
    this.form.markAllAsTouched();
    const merchantId = this.merchantId();
    this.problem.set(merchantId ? null : this.text().noMerchant);
    if (!merchantId || this.form.invalid) {
      return;
    }
    const { plan, startsOn } = this.form.getRawValue();
    if (await this.starting.run(this.gateway.startSubscription(merchantId, plan, startsOn))) {
      this.open.set(false);
      this.toaster.show(this.text().done);
      this.started.emit();
    }
  }
}
