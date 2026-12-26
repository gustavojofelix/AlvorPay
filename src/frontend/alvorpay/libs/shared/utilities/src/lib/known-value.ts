import { ApiError } from '@alvorpay/shared/models';

/** Refuses a value that this version does not know. Guessing could mislead someone about money. */
export function knownValue<T extends string>(values: readonly T[], value: string): T {
  const match = values.find((candidate) => candidate === value);
  if (match === undefined) {
    throw new ApiError('unexpected');
  }
  return match;
}
