import { Money } from '@alvorpay/shared/models';
import { DEMO_CURRENCY } from './demo-merchants';

export function metical(minorUnits: number): Money {
  return { amount: minorUnits, currency: DEMO_CURRENCY };
}

export function sumOf(amounts: readonly Money[]): Money {
  return metical(amounts.reduce((total, { amount }) => total + amount, 0));
}
