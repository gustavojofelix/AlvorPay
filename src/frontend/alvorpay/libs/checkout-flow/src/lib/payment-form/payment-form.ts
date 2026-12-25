import { ChangeDetectionStrategy, Component, computed, inject, linkedSignal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Alert, Button, Field, Input, RadioGroup } from '@alvorpay/design-system/components';
import { PAYMENT_METHOD_NAMES, PaymentMethod } from '@alvorpay/payments';
import { Formatter, I18n } from '@alvorpay/shared/services';
import { Checkout } from '../checkout';
import { toPhoneNumber } from '../phone-number';
import { FORM_TEXTS } from './texts';

const CARDS: readonly PaymentMethod[] = ['VISA', 'MASTERCARD'];

/**
 * Offers the methods of the session and nothing else. It has no card fields and never will: cards are
 * paid on the page of an acquirer (ADR-008). None is selected yet, so choosing a card only says so.
 */
@Component({
  selector: 'chk-payment-form',
  imports: [Alert, Button, Field, Input, RadioGroup, ReactiveFormsModule],
  templateUrl: './payment-form.html',
  styleUrl: './payment-form.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PaymentForm {
  protected readonly checkout = inject(Checkout);
  private readonly format = inject(Formatter);
  protected readonly text = inject(I18n).texts(FORM_TEXTS);

  private readonly methods = computed(() => this.checkout.session()?.methods ?? []);
  protected readonly options = computed(() =>
    this.methods().map((method) => ({
      value: method,
      label: PAYMENT_METHOD_NAMES[method],
      hint: this.isCard(method) ? this.text().cardHint : this.text().walletHint,
    })),
  );
  protected readonly method = linkedSignal<string>(() => this.methods()[0] ?? '');
  protected readonly methodName = computed(
    () => PAYMENT_METHOD_NAMES[this.method() as PaymentMethod],
  );
  protected readonly byCard = computed(() => this.isCard(this.method()));
  protected readonly amount = computed(() => {
    const session = this.checkout.session();
    return session ? this.format.money(session.amount) : '';
  });
  protected readonly problem = computed(() => {
    const problem = this.checkout.problem();
    return problem && this.text().problems[problem];
  });

  protected readonly form = new FormGroup({
    phone: new FormControl('', {
      nonNullable: true,
      validators: (control) => (toPhoneNumber(control.value) ? null : { phone: true }),
    }),
  });

  protected choose(method: string): void {
    this.method.set(method);
    this.checkout.problem.set(null);
  }

  protected pay(): void {
    this.form.markAllAsTouched();
    const customerPhoneNumber = toPhoneNumber(this.form.getRawValue().phone);
    if (customerPhoneNumber && !this.byCard()) {
      const method = this.method() as PaymentMethod;
      void this.checkout.pay({ method, customerPhoneNumber });
    }
  }

  private isCard(method: string): boolean {
    return CARDS.some((card) => card === method);
  }
}
