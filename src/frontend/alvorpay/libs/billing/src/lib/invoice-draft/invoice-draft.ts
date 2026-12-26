import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { BillingGateway, MerchantPicker } from '@alvorpay/administration';
import {
  Alert,
  Button,
  DatePicker,
  Dialog,
  Field,
  Toaster,
} from '@alvorpay/design-system/components';
import { I18n, defineTranslations } from '@alvorpay/shared/services';
import { Action } from '@alvorpay/shared/ui';
import { addDays } from '@alvorpay/shared/utilities';

const TEXTS = defineTranslations({
  pt: {
    start: 'Criar fatura',
    explanation: 'Começa por um rascunho. As linhas juntam-se depois, antes de emitir.',
    from: 'Primeiro dia do período',
    to: 'Último dia do período',
    toHint: 'Este dia ainda conta.',
    required: 'Escolha um dia.',
    noMerchant: 'Escolha um comerciante.',
    badPeriod: 'O último dia não pode ser anterior ao primeiro.',
    send: 'Criar rascunho',
    done: 'Rascunho criado.',
  },
  en: {
    start: 'Create invoice',
    explanation: 'It begins as a draft. The lines come next, before it is issued.',
    from: 'First day of the period',
    to: 'Last day of the period',
    toHint: 'This day still counts.',
    required: 'Choose a day.',
    noMerchant: 'Choose a merchant.',
    badPeriod: 'The last day cannot be before the first.',
    send: 'Create draft',
    done: 'Draft created.',
  },
});

@Component({
  selector: 'bil-invoice-draft',
  imports: [Alert, Button, DatePicker, Dialog, Field, MerchantPicker, ReactiveFormsModule],
  templateUrl: './invoice-draft.html',
  styleUrl: './invoice-draft.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class InvoiceDraft {
  private readonly gateway = inject(BillingGateway);
  private readonly router = inject(Router);
  private readonly toaster = inject(Toaster);
  protected readonly text = inject(I18n).texts(TEXTS);
  protected readonly formId = 'bil-invoice-draft';
  protected readonly open = signal(false);
  protected readonly merchantId = signal<string | null>(null);
  protected readonly problem = signal<string | null>(null);
  protected readonly drafting = new Action();
  protected readonly form = new FormGroup({
    from: new FormControl('', { nonNullable: true, validators: Validators.required }),
    to: new FormControl('', { nonNullable: true, validators: Validators.required }),
  });

  protected errorOf(name: 'from' | 'to'): string | null {
    const control = this.form.controls[name];
    return control.touched && control.invalid ? this.text().required : null;
  }

  protected start(): void {
    this.drafting.clear();
    this.problem.set(null);
    this.merchantId.set(null);
    this.form.reset();
    this.open.set(true);
  }

  protected async send(): Promise<void> {
    this.form.markAllAsTouched();
    const merchantId = this.merchantId();
    const { from, to } = this.form.getRawValue();
    this.problem.set(
      !merchantId ? this.text().noMerchant : from && to && to < from ? this.text().badPeriod : null,
    );
    if (!merchantId || this.form.invalid || this.problem()) {
      return;
    }
    // The server wants the first day after the period.
    const period = { from, to: addDays(to, 1) };
    const drafted = await this.drafting.run(this.gateway.draftInvoice(merchantId, period));
    if (drafted) {
      this.open.set(false);
      this.toaster.show(this.text().done);
      void this.router.navigate(['/billing/invoices', drafted.value]);
    }
  }
}
