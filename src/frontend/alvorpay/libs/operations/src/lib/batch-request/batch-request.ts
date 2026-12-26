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
import {
  FIRST_RECONCILIATION_DAY,
  MOCK_PROVIDER,
  ProvidersGateway,
  ReconciliationGateway,
} from '@alvorpay/administration';
import {
  Alert,
  Button,
  DatePicker,
  Dialog,
  Field,
  Select,
  Toaster,
} from '@alvorpay/design-system/components';
import { Clock, I18n, defineTranslations } from '@alvorpay/shared/services';
import { Action, ErrorState } from '@alvorpay/shared/ui';
import { addDays } from '@alvorpay/shared/utilities';

const TEXTS = defineTranslations({
  pt: {
    request: 'Comparar um dia',
    explanation:
      'O AlvorPay pede o extrato ao operador e compara-o com os pagamentos desse dia. Uma nova comparação substitui a anterior, e nunca altera pagamentos.',
    provider: 'Operador',
    chooseProvider: 'Escolha um operador',
    simulated: (code: string) => `${code} (simulado)`,
    noProvider: 'Nenhum operador ligado fornece extratos.',
    day: 'Dia',
    dayHint: 'O dia tem de ter terminado, exceto com o operador simulado.',
    required: 'Preencha este campo.',
    send: 'Comparar',
    requested: 'Comparação pedida.',
  },
  en: {
    request: 'Compare a day',
    explanation:
      'AlvorPay asks the provider for the statement and compares it with the payments of that day. A new comparison replaces the earlier one, and never changes payments.',
    provider: 'Provider',
    chooseProvider: 'Choose a provider',
    simulated: (code) => `${code} (simulated)`,
    noProvider: 'No connected provider supplies statements.',
    day: 'Day',
    dayHint: 'The day must have ended, except with the simulated provider.',
    required: 'Fill in this field.',
    send: 'Compare',
    requested: 'Comparison requested.',
  },
});

/** Asks for the comparison of one day with the statement of a provider. */
@Component({
  selector: 'op-batch-request',
  imports: [Alert, Button, DatePicker, Dialog, ErrorState, Field, ReactiveFormsModule, Select],
  templateUrl: './batch-request.html',
  styleUrl: './batch-request.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BatchRequest {
  readonly requested = output<void>();
  private readonly gateway = inject(ReconciliationGateway);
  private readonly catalogue = inject(ProvidersGateway);
  private readonly toaster = inject(Toaster);
  protected readonly text = inject(I18n).texts(TEXTS);
  protected readonly formId = 'op-batch-request';
  protected readonly today = inject(Clock).today();
  protected readonly firstDay = FIRST_RECONCILIATION_DAY;
  protected readonly open = signal(false);
  protected readonly action = new Action();

  protected readonly providers = rxResource({
    params: () => this.open() || undefined,
    stream: () => this.catalogue.providers(),
  });
  protected readonly options = computed(() =>
    (this.providers.hasValue() ? this.providers.value() : [])
      .filter(({ isConfigured, capabilities }) => isConfigured && capabilities?.statements)
      .map(({ code, name }) => ({
        value: code,
        label: code === MOCK_PROVIDER ? this.text().simulated(name) : name,
      })),
  );
  protected readonly form = new FormGroup({
    provider: new FormControl('', { nonNullable: true, validators: Validators.required }),
    day: new FormControl('', { nonNullable: true, validators: Validators.required }),
  });

  protected errorOf(name: 'provider' | 'day'): string | null {
    const control = this.form.controls[name];
    return control.touched && control.invalid ? this.text().required : null;
  }

  protected start(): void {
    this.action.clear();
    this.form.reset({ provider: '', day: addDays(this.today, -1) });
    this.open.set(true);
  }

  protected async send(): Promise<void> {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      return;
    }
    const { provider, day } = this.form.getRawValue();
    if (await this.action.run(this.gateway.requestBatch(provider, day))) {
      this.open.set(false);
      this.toaster.show(this.text().requested);
      this.requested.emit();
    }
  }
}
