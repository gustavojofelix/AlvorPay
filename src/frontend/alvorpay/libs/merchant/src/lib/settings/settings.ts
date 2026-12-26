import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { SessionStore } from '@alvorpay/authentication';
import { Card, Option, RadioGroup } from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { LANGUAGES } from '@alvorpay/shared/constants';
import { I18n, THEME_PREFERENCES, Theme, usePageTitle } from '@alvorpay/shared/services';
import { LANGUAGE_NAMES, PREFERENCE_TEXTS } from '@alvorpay/shared/ui';
import { AccountSettings } from './account-settings/account-settings';
import { BusinessSettings } from './business-settings/business-settings';
import { SETTINGS_TEXTS } from './texts';

@Component({
  selector: 'mc-settings-page',
  imports: [AccountSettings, BusinessSettings, Card, PageContainer, PageHeader, RadioGroup],
  templateUrl: './settings.html',
  styleUrl: './settings.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SettingsPage {
  /** From the route. Alvor staff have settings without a business. */
  readonly business = input(false);
  protected readonly session = inject(SessionStore);
  protected readonly i18n = inject(I18n);
  protected readonly theme = inject(Theme);
  protected readonly text = this.i18n.texts(SETTINGS_TEXTS);
  protected readonly preferenceText = this.i18n.texts(PREFERENCE_TEXTS);

  protected readonly languages: readonly Option[] = LANGUAGES.map((language) => ({
    value: language,
    label: LANGUAGE_NAMES[language],
  }));
  protected readonly themes = computed<readonly Option[]>(() =>
    THEME_PREFERENCES.map((theme) => ({
      value: theme,
      label: this.preferenceText().themes[theme],
    })),
  );

  constructor() {
    usePageTitle(() => this.text().title);
  }

  protected chooseLanguage(value: string): void {
    const language = LANGUAGES.find((candidate) => candidate === value);
    if (language) {
      this.i18n.choose(language);
    }
  }

  protected chooseTheme(value: string): void {
    const theme = THEME_PREFERENCES.find((candidate) => candidate === value);
    if (theme) {
      this.theme.choose(theme);
    }
  }
}
