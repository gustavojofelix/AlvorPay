import { ChangeDetectionStrategy, Component, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Alert, Button } from '@alvorpay/design-system/components';
import { I18n } from '@alvorpay/shared/services';
import { Action } from '@alvorpay/shared/ui';
import { AuthenticationGateway } from '../authentication-gateway';
import { AuthenticationPage } from '../authentication-page/authentication-page';
import { SessionStore } from '../session-store';
import { AUTHENTICATION_TEXTS } from '../texts';

/**
 * Opened from the link in an email. It waits for a click, because mail programs open links by
 * themselves to check them, and that would use up the link.
 */
@Component({
  selector: 'auth-verify-email-page',
  imports: [Alert, AuthenticationPage, Button, RouterLink],
  templateUrl: './verify-email.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class VerifyEmailPage {
  /** From the query string. */
  readonly token = input<string>();
  private readonly gateway = inject(AuthenticationGateway);
  private readonly session = inject(SessionStore);
  protected readonly text = inject(I18n).texts(AUTHENTICATION_TEXTS);
  protected readonly action = new Action();
  protected readonly done = signal(false);

  protected async verify(token: string): Promise<void> {
    if (await this.action.run(this.gateway.verifyEmail(token))) {
      this.done.set(true);
      if (this.session.signedIn()) {
        await this.session.refresh();
      }
    }
  }
}
