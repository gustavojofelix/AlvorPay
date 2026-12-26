import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { Alert, Button, Field, Input, PasswordInput } from '@alvorpay/design-system/components';
import { I18n } from '@alvorpay/shared/services';
import { AuthenticationGateway } from '../authentication-gateway';
import { AuthenticationPage } from '../authentication-page/authentication-page';
import { FormSubmission } from '../form-submission';
import { AUTHENTICATION_TEXTS, MINIMUM_PASSWORD_LENGTH } from '../texts';

/** Asks for the least possible. The data that onboarding needs is undecided (OD-R5). */
@Component({
  selector: 'auth-register-page',
  imports: [
    Alert,
    AuthenticationPage,
    Button,
    Field,
    Input,
    PasswordInput,
    ReactiveFormsModule,
    RouterLink,
  ],
  templateUrl: './register.html',
  styleUrl: './register.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RegisterPage {
  private readonly gateway = inject(AuthenticationGateway);
  protected readonly acceptsRegistrations = this.gateway.acceptsRegistrations;
  protected readonly text = inject(I18n).texts(AUTHENTICATION_TEXTS);
  protected readonly submission = new FormSubmission();
  protected readonly passwordLength = MINIMUM_PASSWORD_LENGTH;
  protected readonly form = inject(NonNullableFormBuilder).group({
    name: ['', Validators.required],
    businessName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(MINIMUM_PASSWORD_LENGTH)]],
  });

  protected register(): Promise<void> {
    return this.submission.send(this.form, () =>
      firstValueFrom(this.gateway.register(this.form.getRawValue()), { defaultValue: undefined }),
    );
  }
}
