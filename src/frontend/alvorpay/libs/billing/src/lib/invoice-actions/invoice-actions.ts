import { ChangeDetectionStrategy, Component, inject, input, output, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Observable } from 'rxjs';
import {
  BillingGateway,
  InvoiceDetails,
  MAX_INVOICE_NOTE_LENGTH,
  NoteDialog,
} from '@alvorpay/administration';
import {
  Alert,
  Button,
  ConfirmDialog,
  DatePicker,
  Field,
  Toaster,
} from '@alvorpay/design-system/components';
import { Clock, Formatter, I18n } from '@alvorpay/shared/services';
import { Action } from '@alvorpay/shared/ui';
import { addDays } from '@alvorpay/shared/utilities';
import { INVOICE_ACTIONS_TEXTS } from './texts';

// Only fills in the field. The person decides.
const DAYS_TO_PAY = 15;

/** What can still happen to an invoice. The status decides which buttons exist. */
@Component({
  selector: 'bil-invoice-actions',
  imports: [Alert, Button, ConfirmDialog, DatePicker, Field, NoteDialog, ReactiveFormsModule],
  templateUrl: './invoice-actions.html',
  styleUrl: './invoice-actions.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class InvoiceActions {
  readonly invoice = input.required<InvoiceDetails>();
  readonly changed = output<void>();
  private readonly gateway = inject(BillingGateway);
  private readonly toaster = inject(Toaster);
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(INVOICE_ACTIONS_TEXTS);
  protected readonly maxLength = MAX_INVOICE_NOTE_LENGTH;
  protected readonly today = inject(Clock).today();
  protected readonly question = signal<'issue' | 'pay' | 'cancel' | null>(null);
  protected readonly action = new Action(() => this.invoice().id);
  protected readonly dueOn = new FormControl('', {
    nonNullable: true,
    validators: ({ value }) => (value >= this.today ? null : { day: true }),
  });

  protected ask(question: 'issue' | 'pay' | 'cancel'): void {
    this.action.clear();
    this.dueOn.reset(addDays(this.today, DAYS_TO_PAY));
    this.question.set(question);
  }

  protected close(open: boolean): void {
    if (!open) {
      this.question.set(null);
    }
  }

  protected issue(): void {
    this.dueOn.markAsTouched();
    if (this.dueOn.valid) {
      void this.change(
        this.gateway.issueInvoice(this.invoice().id, this.dueOn.value),
        this.text().issued,
      );
    }
  }

  protected pay(note: string): void {
    void this.change(this.gateway.markInvoicePaid(this.invoice().id, note), this.text().paid);
  }

  protected cancel(note: string): void {
    void this.change(this.gateway.cancelInvoice(this.invoice().id, note), this.text().cancelled);
  }

  private async change(request: Observable<void>, done: string): Promise<void> {
    if (await this.action.run(request)) {
      this.question.set(null);
      this.toaster.show(done);
      this.changed.emit();
    }
  }
}
