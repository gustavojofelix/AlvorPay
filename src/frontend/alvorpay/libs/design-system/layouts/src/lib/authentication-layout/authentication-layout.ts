import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { Logo } from '@alvorpay/design-system/icons';

/** The page around sign-in forms. Preferences go in an element with `dsPreferences`. */
@Component({
  selector: 'ds-authentication-layout',
  imports: [Logo],
  templateUrl: './authentication-layout.html',
  styleUrl: './authentication-layout.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AuthenticationLayout {
  /** The sentence on the brand panel. */
  readonly statement = input.required<string>();
  readonly company = input.required<string>();
}
