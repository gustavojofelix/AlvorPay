import { Injectable } from '@angular/core';
import { BUSINESS_TIME_ZONE } from '@alvorpay/shared/constants';
import { dayInZone } from '@alvorpay/shared/utilities';

/** Replaced in tests, so that results do not depend on the date. */
@Injectable({ providedIn: 'root' })
export class Clock {
  now(): Date {
    return new Date();
  }

  /** Today in the merchant's time zone, as `YYYY-MM-DD`. */
  today(): string {
    return dayInZone(this.now(), BUSINESS_TIME_ZONE);
  }
}
