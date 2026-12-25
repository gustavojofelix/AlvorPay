import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  linkedSignal,
  signal,
} from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { firstValueFrom, map } from 'rxjs';
import { ApplicationPicker, ApplicationStore } from '@alvorpay/applications';
import {
  Alert,
  Button,
  Card,
  CodeBlock,
  EmptyState,
  Field,
  Input,
  Select,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { PAYMENT_METHODS, PAYMENT_METHOD_NAMES } from '@alvorpay/payments';
import { DEFAULT_CURRENCY } from '@alvorpay/shared/constants';
import { Formatter, I18n, toApiError, usePageTitle } from '@alvorpay/shared/services';
import { ERROR_TEXTS } from '@alvorpay/shared/ui';
import { ApiExchange } from '../api-exchange';
import { Exchange } from '../exchange/exchange';
import { SandboxGateway } from '../sandbox-gateway';
import { SCENARIOS, Scenario } from './scenarios';
import { SANDBOX_TEXTS } from './texts';
import { toCurl } from './to-curl';

const PHONE_PREFIX = '258841234';

/** Creates test payments. Only the amount is checked here, so that the errors of the API can be seen. */
@Component({
  selector: 'dt-sandbox-page',
  imports: [
    Alert,
    ApplicationPicker,
    Button,
    Card,
    CodeBlock,
    EmptyState,
    Exchange,
    Field,
    Input,
    PageContainer,
    PageHeader,
    ReactiveFormsModule,
    RouterLink,
    Select,
  ],
  templateUrl: './sandbox.html',
  styleUrl: './sandbox.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SandboxPage {
  private readonly gateway = inject(SandboxGateway);
  private readonly format = inject(Formatter);
  private readonly i18n = inject(I18n);
  private readonly errorTexts = this.i18n.texts(ERROR_TEXTS);
  protected readonly applicationId = inject(ApplicationStore).selectedId;
  protected readonly text = this.i18n.texts(SANDBOX_TEXTS);
  protected readonly methods = PAYMENT_METHODS.map((method) => ({
    value: method,
    label: PAYMENT_METHOD_NAMES[method],
  }));

  protected readonly form = new FormGroup({
    merchantReference: text('ORDER-1042'),
    amount: new FormControl('15000', {
      nonNullable: true,
      validators: (control) => (toAmount(control.value) === null ? { amount: true } : null),
    }),
    method: text('MPESA'),
    customerPhoneNumber: text(PHONE_PREFIX + SCENARIOS.success),
    idempotencyKey: text(crypto.randomUUID()),
  });
  private readonly values = toSignal(
    this.form.valueChanges.pipe(map(() => this.form.getRawValue())),
    { initialValue: this.form.getRawValue() },
  );
  private readonly draft = computed(() => {
    const { merchantReference, amount, method, customerPhoneNumber } = this.values();
    const minorUnits = toAmount(amount);
    return minorUnits === null
      ? null
      : {
          merchantReference,
          amount: minorUnits,
          currency: DEFAULT_CURRENCY,
          method,
          customerPhoneNumber,
        };
  });
  protected readonly amountHint = computed(() => {
    const draft = this.draft();
    return draft ? this.text().amountHint(this.format.money(draft)) : undefined;
  });
  protected readonly command = computed(() => {
    const draft = this.draft();
    return draft && toCurl(draft, this.values().idempotencyKey);
  });

  protected readonly scenario = computed(() => {
    const digits = this.values().customerPhoneNumber.slice(-3);
    return Object.entries(SCENARIOS).find(([, value]) => value === digits)?.[0] ?? '';
  });
  protected readonly scenarios = computed(() =>
    (Object.keys(SCENARIOS) as Scenario[]).map((scenario) => ({
      value: scenario,
      label: this.text().scenarios[scenario],
    })),
  );

  protected readonly sending = signal(false);
  // The result belongs to one application, and must not outlive a change of it.
  protected readonly exchange = linkedSignal({
    source: this.applicationId,
    computation: (): ApiExchange | null => null,
  });
  protected readonly error = linkedSignal({
    source: this.applicationId,
    computation: (): string | null => null,
  });
  protected readonly replayed = computed(
    () => this.exchange()?.responseHeaders['Idempotency-Replayed'] === 'true',
  );
  protected readonly paymentId = computed(() => {
    const exchange = this.exchange();
    return exchange?.status === 201 ? (JSON.parse(exchange.responseBody).id as string) : null;
  });

  constructor() {
    usePageTitle(() => this.text().title);
  }

  protected chooseScenario(scenario: string): void {
    const digits = SCENARIOS[scenario as Scenario];
    this.form.controls.customerPhoneNumber.setValue(PHONE_PREFIX + digits);
  }

  protected renewKey(): void {
    this.form.controls.idempotencyKey.setValue(crypto.randomUUID());
  }

  protected async send(): Promise<void> {
    this.form.markAllAsTouched();
    const applicationId = this.applicationId();
    const draft = this.draft();
    if (!applicationId || !draft || this.sending()) {
      return;
    }
    const isCurrent = () => this.applicationId() === applicationId;
    this.sending.set(true);
    this.error.set(null);
    try {
      const exchange = await firstValueFrom(
        this.gateway.createPayment(applicationId, draft, this.values().idempotencyKey),
      );
      if (isCurrent()) {
        this.exchange.set(exchange);
      }
    } catch (error) {
      if (isCurrent()) {
        this.exchange.set(null);
        this.error.set(this.errorTexts().kinds[toApiError(error).kind]);
      }
    } finally {
      this.sending.set(false);
    }
  }
}

function text(value: string): FormControl<string> {
  return new FormControl(value, { nonNullable: true });
}

/** Whole numbers only, also zero and below, which the API then refuses. */
function toAmount(value: string): number | null {
  const amount = /^-?\d+$/.test(value.trim()) ? Number(value) : NaN;
  return Number.isSafeInteger(amount) ? amount : null;
}
