import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { Alert, Button, Field, Input } from '@alvorpay/design-system/components';
import { I18n } from '@alvorpay/shared/services';
import { AuthenticationGateway } from '../authentication-gateway';
import { AuthenticationPage } from '../authentication-page/authentication-page';
import { FormSubmission } from '../form-submission';
import { AUTHENTICATION_TEXTS } from '../texts';

@Component({
  selector: 'auth-forgot-password-page',
  imports: [Alert, AuthenticationPage, Button, Field, Input, ReactiveFormsModule, RouterLink],
  templateUrl: './forgot-password.html',
  styleUrl: './forgot-password.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ForgotPasswordPage {
  private readonly gateway = inject(AuthenticationGateway);
  protected readonly text = inject(I18n).texts(AUTHENTICATION_TEXTS);
  protected readonly submission = new FormSubmission();
  protected readonly form = inject(NonNullableFormBuilder).group({
    email: ['', [Validators.required, Validators.email]],
  });

  protected request(): Promise<void> {
    return this.submission.send(this.form, () =>
      firstValueFrom(this.gateway.requestPasswordReset(this.form.getRawValue().email), {
        defaultValue: undefined,
      }),
    );
  }
}
