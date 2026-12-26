import { AbstractControl, ValidationErrors } from '@angular/forms';
import { MAX_BILLING_AMOUNT } from '@alvorpay/administration';
import { DEFAULT_CURRENCY } from '@alvorpay/shared/constants';
import { parseAmount } from '@alvorpay/shared/utilities';

/** An amount that a person typed, in minor units. Zero is allowed, and nothing is rounded. */
export function readAmount(text: string): number | null {
  const amount = parseAmount(text, DEFAULT_CURRENCY);
  return amount !== null && amount <= MAX_BILLING_AMOUNT ? amount : null;
}

/** Use it together with `Validators.required`. */
export function amountValidator({ value }: AbstractControl<string>): ValidationErrors | null {
  return value && readAmount(value) === null ? { amount: true } : null;
}
