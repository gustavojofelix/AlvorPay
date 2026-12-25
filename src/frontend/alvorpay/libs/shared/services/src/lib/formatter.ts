import { Injectable, inject } from '@angular/core';
import { BUSINESS_TIME_ZONE } from '@alvorpay/shared/constants';
import { Money } from '@alvorpay/shared/models';
import {
  formatDateTime,
  formatDay,
  formatMoney,
  formatMoneyCompact,
  formatNumber,
  formatPercent,
} from '@alvorpay/shared/utilities';
import { I18n } from './i18n/i18n';

/** Formats values for the current language. Templates that call it update when the language changes. */
@Injectable({ providedIn: 'root' })
export class Formatter {
  private readonly i18n = inject(I18n);

  money(money: Money): string {
    return formatMoney(money, this.i18n.locale());
  }

  /** Rounded, for chart axes only. */
  moneyCompact(money: Money): string {
    return formatMoneyCompact(money, this.i18n.locale());
  }

  number(value: number): string {
    return formatNumber(value, this.i18n.locale());
  }

  percent(ratio: number): string {
    return formatPercent(ratio, this.i18n.locale());
  }

  dateTime(instant: string): string {
    return formatDateTime(instant, this.i18n.locale(), BUSINESS_TIME_ZONE);
  }

  day(day: string, style: 'short' | 'long' = 'short'): string {
    return formatDay(day, this.i18n.locale(), style);
  }
}
