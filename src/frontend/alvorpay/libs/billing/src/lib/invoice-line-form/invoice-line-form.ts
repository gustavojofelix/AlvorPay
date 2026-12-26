import { ChangeDetectionStrategy, Component, inject, input, output, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  BillingGateway,
  MAX_LINE_DESCRIPTION_LENGTH,
  MAX_LINE_QUANTITY,
} from '@alvorpay/administration';
import { Alert, Button, Dialog, Field, Input, Toaster } from '@alvorpay/design-system/components';
import { I18n, defineTranslations } from '@alvorpay/shared/services';
import { Action } from '@alvorpay/shared/ui';
import { amountValidator, readAmount } from '../amounts';
import { BILLING_TEXTS } from '../billing-texts';

const TEXTS = defineTranslations({
  pt: {
    start: 'Juntar linha',
    explanation: 'Uma linha não pode ser alterada nem retirada depois. Se errar, anule o rascunho.',
    description: 'Descrição',
    descriptionError: (length: number) => `Escreva entre 1 e ${length} caracteres.`,
    quantity: 'Quantidade',
    quantityError: 'Escreva um número inteiro, a partir de 1.',
    unitPrice: 'Preço unitário, sem imposto',
    tax: 'Imposto da linha inteira',
    taxHint: 'O valor em meticais, não uma percentagem. Escreva 0 se não houver.',
    send: 'Juntar linha à fatura',
    done: 'Linha adicionada.',
  },
  en: {
    start: 'Add line',
    explanation:
      'A line cannot be changed or taken out afterwards. After a mistake, cancel the draft.',
    description: 'Description',
    descriptionError: (length) => `Write between 1 and ${length} characters.`,
    quantity: 'Quantity',
    quantityError: 'Write a whole number, from 1 up.',
    unitPrice: 'Unit price, without tax',
    tax: 'Tax of the whole line',
    taxHint: 'The amount in meticais, not a percentage. Write 0 if there is none.',
    send: 'Add line to the invoice',
    done: 'Line added.',
  },
});

/** Adds a line to a draft. */
@Component({
  selector: 'bil-invoice-line-form',
  imports: [Alert, Button, Dialog, Field, Input, ReactiveFormsModule],
  templateUrl: './invoice-line-form.html',
  styleUrl: './invoice-line-form.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class InvoiceLineForm {
  readonly invoiceId = input.required<string>();
  readonly added = output<void>();
  private readonly gateway = inject(BillingGateway);
  private readonly toaster = inject(Toaster);
  private readonly i18n = inject(I18n);
  protected readonly shared = this.i18n.texts(BILLING_TEXTS);
  protected readonly text = this.i18n.texts(TEXTS);
  protected readonly formId = 'bil-invoice-line';
  protected readonly open = signal(false);
  protected readonly adding = new Action(this.invoiceId);
  protected readonly form = new FormGroup({
    description: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.pattern(/\S/),
        Validators.maxLength(MAX_LINE_DESCRIPTION_LENGTH),
      ],
    }),
    quantity: new FormControl('1', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.pattern(/^\s*[1-9]\d*\s*$/),
        Validators.max(MAX_LINE_QUANTITY),
      ],
    }),
    unitPrice: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, amountValidator],
    }),
    tax: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, amountValidator],
    }),
  });

  protected errorOf(name: 'description' | 'quantity' | 'unitPrice' | 'tax'): string | null {
    const control = this.form.controls[name];
    if (!control.touched || control.valid) {
      return null;
    }
    switch (name) {
      case 'description':
        return this.text().descriptionError(MAX_LINE_DESCRIPTION_LENGTH);
      case 'quantity':
        return this.text().quantityError;
      default:
        return this.shared().amountError;
    }
  }

  protected start(): void {
    this.adding.clear();
    this.form.reset();
    this.open.set(true);
  }

  protected async send(): Promise<void> {
    this.form.markAllAsTouched();
    const { description, quantity, unitPrice, tax } = this.form.getRawValue();
    const unitPriceMinorUnits = readAmount(unitPrice);
    const taxMinorUnits = readAmount(tax);
    if (this.form.invalid || unitPriceMinorUnits === null || taxMinorUnits === null) {
      return;
    }
    const line = {
      description: description.trim(),
      quantity: Number(quantity),
      unitPriceMinorUnits,
      taxMinorUnits,
    };
    if (await this.adding.run(this.gateway.addInvoiceLine(this.invoiceId(), line))) {
      this.open.set(false);
      this.toaster.show(this.text().done);
      this.added.emit();
    }
  }
}
