import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
  output,
} from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { SessionStore } from '@alvorpay/authentication';
import {
  Alert,
  Button,
  Card,
  Dialog,
  Field,
  Input,
  Skeleton,
  TextArea,
  Toaster,
} from '@alvorpay/design-system/components';
import { PaymentDetails, PaymentsGateway, RefundStatusBadge } from '@alvorpay/payments';
import { Formatter, I18n } from '@alvorpay/shared/services';
import { Action, ErrorState } from '@alvorpay/shared/ui';
import { parseAmount, toDecimalString } from '@alvorpay/shared/utilities';
import { REFUNDS_TEXTS } from '../refunds/texts';

const LONGEST_REASON = 500;

/** What was given back of one payment, and the form to give back more. */
@Component({
  selector: 'tx-payment-refunds',
  imports: [
    Alert,
    Button,
    Card,
    Dialog,
    ErrorState,
    Field,
    Input,
    ReactiveFormsModule,
    RefundStatusBadge,
    Skeleton,
    TextArea,
  ],
  templateUrl: './payment-refunds.html',
  styleUrl: './payment-refunds.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PaymentRefunds {
  readonly payment = input.required<PaymentDetails>();
  /** A refund was recorded, so the payment has other totals. */
  readonly changed = output<void>();
  private readonly gateway = inject(PaymentsGateway);
  private readonly session = inject(SessionStore);
  private readonly toaster = inject(Toaster);
  protected readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(REFUNDS_TEXTS);
  private readonly paymentId = computed(() => this.payment().id);

  protected readonly refunds = rxResource({
    params: () => {
      const merchantId = this.session.merchant()?.id;
      return merchantId
        ? { merchantId, id: this.paymentId(), updatedAt: this.payment().updatedAt }
        : undefined;
    },
    stream: ({ params }) => this.gateway.refundsOf(params.merchantId, params.id),
  });
  /** The server decides in the end. This only saves people from asking for too much. */
  protected readonly remaining = computed(() => {
    const { amount } = this.payment();
    const taken = this.refunds.hasValue()
      ? this.refunds
          .value()
          .filter(({ status }) => status !== 'FAILED')
          .reduce((sum, refund) => sum + refund.amount.amount, 0)
      : 0;
    return { amount: Math.max(0, amount.amount - taken), currency: amount.currency };
  });
  protected readonly canRefund = computed(
    () =>
      this.refunds.hasValue() && this.remaining().amount > 0 && this.session.can('refunds:write'),
  );

  protected readonly form = new FormGroup({
    amount: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        // An empty form exists before the payment does, so its amount cannot be compared yet.
        ({ value }) => (value && this.amountOf(value) === null ? { amount: true } : null),
      ],
    }),
    reason: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.pattern(/\S/),
        Validators.required,
        Validators.maxLength(LONGEST_REASON),
      ],
    }),
  });
  protected readonly action = new Action(this.paymentId);
  protected readonly open = linkedSignal({ source: this.paymentId, computation: () => false });
  /** One for each opening of the form, so that sending it twice cannot refund twice. */
  private idempotencyKey = '';

  protected start(): void {
    this.idempotencyKey = crypto.randomUUID();
    this.action.clear();
    this.form.reset({ amount: toDecimalString(this.remaining()), reason: '' });
    this.open.set(true);
  }

  protected async send(): Promise<void> {
    this.form.markAllAsTouched();
    const merchantId = this.session.merchant()?.id;
    const amount = this.amountOf(this.form.getRawValue().amount);
    if (!merchantId || this.form.invalid || amount === null) {
      return;
    }
    const reason = this.form.getRawValue().reason.trim();
    const done = await this.action.run(
      this.gateway.refund(merchantId, this.paymentId(), { amount, reason }, this.idempotencyKey),
    );
    if (done) {
      this.open.set(false);
      this.toaster.show(this.text().recorded);
      this.refunds.reload();
      this.changed.emit();
    }
  }

  private amountOf(text: string): number | null {
    const { amount: remaining, currency } = this.remaining();
    const amount = parseAmount(text, currency);
    return amount !== null && amount > 0 && amount <= remaining ? amount : null;
  }
}
