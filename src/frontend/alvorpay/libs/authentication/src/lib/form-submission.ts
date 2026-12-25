import { computed, inject, signal } from '@angular/core';
import { AbstractControl, FormGroup } from '@angular/forms';
import { ApiErrorKind } from '@alvorpay/shared/models';
import { I18n, toApiError } from '@alvorpay/shared/services';
import { ERROR_TEXTS } from '@alvorpay/shared/ui';
import { AUTHENTICATION_TEXTS } from './texts';

/** The state that every form on these pages shares: sending, done or failed. */
export class FormSubmission {
  private readonly texts = inject(I18n).texts(AUTHENTICATION_TEXTS);
  private readonly errorTexts = inject(I18n).texts(ERROR_TEXTS);
  private readonly status = signal<'editing' | 'sending' | 'done' | ApiErrorKind>('editing');

  readonly sending = computed(() => this.status() === 'sending');
  readonly done = computed(() => this.status() === 'done');
  readonly errorKind = computed(() => {
    const status = this.status();
    return status === 'editing' || status === 'sending' || status === 'done' ? null : status;
  });
  readonly error = computed(() => {
    const kind = this.errorKind();
    return kind && this.errorTexts().kinds[kind];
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
      this.status.set(toApiError(error).kind);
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
