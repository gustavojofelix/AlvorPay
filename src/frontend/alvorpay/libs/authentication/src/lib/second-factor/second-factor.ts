import { ChangeDetectionStrategy, Component, inject, input, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { of } from 'rxjs';
import {
  Alert,
  Button,
  CodeBlock,
  Field,
  Input,
  Skeleton,
} from '@alvorpay/design-system/components';
import { I18n } from '@alvorpay/shared/services';
import { ErrorState } from '@alvorpay/shared/ui';
import { AuthenticationGateway } from '../authentication-gateway';
import { AuthenticationPage } from '../authentication-page/authentication-page';
import { FormSubmission } from '../form-submission';
import { QrCode } from '../qr-code/qr-code';
import { safeReturnUrl } from '../return-url';
import { SessionStore } from '../session-store';
import { AUTHENTICATION_TEXTS } from '../texts';

/** The step after the password: a code, and before the first one, setting up the app for it. */
@Component({
  selector: 'auth-second-factor-page',
  imports: [
    Alert,
    AuthenticationPage,
    Button,
    CodeBlock,
    ErrorState,
    Field,
    Input,
    QrCode,
    ReactiveFormsModule,
    RouterLink,
    Skeleton,
  ],
  templateUrl: './second-factor.html',
  styleUrl: './second-factor.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SecondFactorPage {
  /** From the query string. */
  readonly returnUrl = input<string>();
  private readonly gateway = inject(AuthenticationGateway);
  private readonly session = inject(SessionStore);
  private readonly router = inject(Router);
  protected readonly text = inject(I18n).texts(AUTHENTICATION_TEXTS);
  protected readonly submission = new FormSubmission();
  /** Read once: the step is gone as soon as the code is accepted. */
  protected readonly needsSetup = this.session.signInStep() === 'SET_UP_AUTHENTICATOR';
  protected readonly setup = rxResource({
    stream: () => (this.needsSetup ? this.gateway.beginSecondFactorSetup() : of(null)),
  });
  protected readonly recoveryCodes = signal<readonly string[]>([]);
  protected readonly form = inject(NonNullableFormBuilder).group({
    code: ['', Validators.required],
  });

  protected confirm(): Promise<void> {
    return this.submission.send(this.form, async () => {
      const codes = await this.session.confirmSecondFactor(this.form.getRawValue().code.trim());
      if (codes.length > 0) {
        this.recoveryCodes.set(codes);
      } else {
        await this.finish();
      }
    });
  }

  protected async finish(): Promise<void> {
    this.recoveryCodes.set([]);
    await this.router.navigateByUrl(safeReturnUrl(this.returnUrl()));
  }
}
