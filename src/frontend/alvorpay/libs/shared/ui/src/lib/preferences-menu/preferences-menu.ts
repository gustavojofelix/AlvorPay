import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { Menu, MenuItem } from '@alvorpay/design-system/components';
import { Icon, IconName } from '@alvorpay/design-system/icons';
import { LANGUAGES, Language } from '@alvorpay/shared/constants';
import {
  I18n,
  THEME_PREFERENCES,
  Theme,
  ThemePreference,
  defineTranslations,
} from '@alvorpay/shared/services';

const TEXTS = defineTranslations({
  pt: {
    theme: 'Tema',
    language: 'Idioma',
    themes: { light: 'Claro', dark: 'Escuro', system: 'Igual ao sistema' },
  },
  en: {
    theme: 'Theme',
    language: 'Language',
    themes: { light: 'Light', dark: 'Dark', system: 'Same as system' },
  },
});

/** Each language is named in itself, so that anyone can find their own. */
const LANGUAGE_NAMES: Readonly<Record<Language, string>> = { pt: 'Português', en: 'English' };

const THEME_ICONS: Readonly<Record<ThemePreference, IconName>> = {
  light: 'themeLight',
  dark: 'themeDark',
  system: 'themeSystem',
};

@Component({
  selector: 'sh-preferences-menu',
  imports: [Icon, Menu, MenuItem],
  templateUrl: './preferences-menu.html',
  styleUrl: './preferences-menu.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PreferencesMenu {
  protected readonly i18n = inject(I18n);
  protected readonly theme = inject(Theme);
  protected readonly text = this.i18n.texts(TEXTS);
  protected readonly languages = LANGUAGES;
  protected readonly languageNames = LANGUAGE_NAMES;
  protected readonly themes = THEME_PREFERENCES;
  protected readonly themeIcons = THEME_ICONS;
  protected readonly themeIcon = computed(() => THEME_ICONS[this.theme.active()]);
}
