import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { Alert, Button, Field, PasswordInput } from '@alvorpay/design-system/components';
import { I18n } from '@alvorpay/shared/services';
import { AuthenticationGateway } from '../authentication-gateway';
import { AuthenticationPage } from '../authentication-page/authentication-page';
import { FormSubmission } from '../form-submission';
import { AUTHENTICATION_TEXTS, MINIMUM_PASSWORD_LENGTH } from '../texts';

/** Opened from the link in an email: a recovery, or an invitation. Both choose a password. */
@Component({
  selector: 'auth-reset-password-page',
  imports: [
    Alert,
    AuthenticationPage,
    Button,
    Field,
    PasswordInput,
    ReactiveFormsModule,
    RouterLink,
  ],
  templateUrl: './reset-password.html',
  styleUrl: './reset-password.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ResetPasswordPage {
  /** From the query string. */
  readonly token = input<string>();
  /** From the route. */
  readonly invitation = input(false);
  private readonly gateway = inject(AuthenticationGateway);
  protected readonly text = inject(I18n).texts(AUTHENTICATION_TEXTS);
  protected readonly own = computed(() =>
    this.invitation() ? this.text().invitation : this.text().reset,
  );
  protected readonly submission = new FormSubmission();
  protected readonly passwordLength = MINIMUM_PASSWORD_LENGTH;
  protected readonly form = inject(NonNullableFormBuilder).group({
    password: ['', [Validators.required, Validators.minLength(MINIMUM_PASSWORD_LENGTH)]],
  });

  protected reset(token: string): Promise<void> {
    return this.submission.send(this.form, () => {
      const { password } = this.form.getRawValue();
      const change = this.invitation()
        ? this.gateway.acceptInvitation(token, password)
        : this.gateway.resetPassword(token, password);
      return firstValueFrom(change, { defaultValue: undefined });
    });
  }
}
