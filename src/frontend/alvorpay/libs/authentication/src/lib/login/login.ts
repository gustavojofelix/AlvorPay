import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Button, Field, Input, PasswordInput } from '@alvorpay/design-system/components';
import { I18n } from '@alvorpay/shared/services';
import { AuthenticationGateway } from '../authentication-gateway';
import { AuthenticationPage } from '../authentication-page/authentication-page';
import { FormSubmission } from '../form-submission';
import { safeReturnUrl } from '../return-url';
import { SessionStore } from '../session-store';
import { AUTHENTICATION_TEXTS } from '../texts';

@Component({
  selector: 'auth-login-page',
  imports: [
    AuthenticationPage,
    Button,
    Field,
    Input,
    PasswordInput,
    ReactiveFormsModule,
    RouterLink,
  ],
  templateUrl: './login.html',
  styleUrl: './login.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LoginPage {
  /** From the query string. */
  readonly returnUrl = input<string>();
  /** From the route. Staff cannot create their own account. */
  readonly staff = input(false);
  private readonly session = inject(SessionStore);
  private readonly router = inject(Router);
  protected readonly acceptsRegistrations = inject(AuthenticationGateway).acceptsRegistrations;
  protected readonly text = inject(I18n).texts(AUTHENTICATION_TEXTS);
  protected readonly submission = new FormSubmission();
  protected readonly form = inject(NonNullableFormBuilder).group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required],
  });
  protected readonly error = computed(() =>
    this.submission.failure()?.kind === 'unauthorized'
      ? this.text().login.refused
      : this.submission.error(),
  );

  protected signIn(): Promise<void> {
    return this.submission.send(this.form, async () => {
      const missingStep = await this.session.signIn(this.form.getRawValue());
      const returnUrl = this.returnUrl();
      await (missingStep
        ? this.router.navigate(['/second-factor'], { queryParams: { returnUrl } })
        : this.router.navigateByUrl(safeReturnUrl(returnUrl)));
    });
  }
}
