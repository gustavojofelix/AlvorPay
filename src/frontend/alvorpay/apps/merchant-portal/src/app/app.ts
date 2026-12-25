import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ToastOutlet } from '@alvorpay/design-system/components';
import { I18n, Theme } from '@alvorpay/shared/services';

@Component({
  selector: 'mp-root',
  imports: [RouterOutlet, ToastOutlet],
  templateUrl: './app.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
  constructor() {
    // Created here so that the theme and language apply to every page.
    inject(Theme);
    inject(I18n);
  }
}
