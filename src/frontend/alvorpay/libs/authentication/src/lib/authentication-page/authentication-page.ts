import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { Alert } from '@alvorpay/design-system/components';
import { AuthenticationLayout } from '@alvorpay/design-system/layouts';
import { APP_CONFIG, I18n, usePageTitle } from '@alvorpay/shared/services';
import { PreferencesMenu } from '@alvorpay/shared/ui';
import { AUTHENTICATION_TEXTS } from '../texts';

/** The frame of every page here: title, explanation, demonstration notice and error. */
@Component({
  selector: 'auth-page',
  imports: [Alert, AuthenticationLayout, PreferencesMenu],
  templateUrl: './authentication-page.html',
  styleUrl: './authentication-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AuthenticationPage {
  readonly heading = input.required<string>();
  readonly description = input.required<string>();
  readonly error = input<string | null>();
  protected readonly demonstration = inject(APP_CONFIG).demonstration;
  protected readonly text = inject(I18n).texts(AUTHENTICATION_TEXTS);

  constructor() {
    usePageTitle(() => this.heading());
  }
}
