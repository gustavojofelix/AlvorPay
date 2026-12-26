import { computed, inject, signal } from '@angular/core';
import { AbstractControl, FormGroup } from '@angular/forms';
import { ApiError } from '@alvorpay/shared/models';
import { I18n, toApiError } from '@alvorpay/shared/services';
import { describeError } from '@alvorpay/shared/ui';
import { AUTHENTICATION_TEXTS } from './texts';

/** The state that every form on these pages shares: sending, done or failed. */
export class FormSubmission {
  private readonly i18n = inject(I18n);
  private readonly texts = this.i18n.texts(AUTHENTICATION_TEXTS);
  private readonly status = signal<'editing' | 'sending' | 'done' | ApiError>('editing');

  readonly sending = computed(() => this.status() === 'sending');
  readonly done = computed(() => this.status() === 'done');
  readonly failure = computed(() => {
    const status = this.status();
    return status instanceof ApiError ? status : null;
  });
  readonly error = computed(() => {
    const failure = this.failure();
    return failure && describeError(failure, this.i18n);
  });

  /** Sends a valid form once. An invalid one shows its errors instead. */
  async send(form: FormGroup, action: () => Promise<unknown>): Promise<void> {
    form.markAllAsTouched();
    if (form.invalid || this.sending()) {
      return;
    }
    this.status.set('sending');
    try {
      await action();
      this.status.set('done');
    } catch (error) {
      this.status.set(toApiError(error));
    }
  }

  /** The error of one field, once the person has left it. */
  fieldError(control: AbstractControl): string | null {
    if (!control.touched || !control.errors) {
      return null;
    }
    const texts = this.texts().errors;
    if (control.errors['required']) {
      return texts.required;
    }
    return control.errors['email']
      ? texts.email
      : texts.minlength(control.errors['minlength'].requiredLength);
  }
}
