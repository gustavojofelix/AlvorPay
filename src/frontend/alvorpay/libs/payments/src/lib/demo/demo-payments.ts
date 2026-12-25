import { PaymentDto } from '../api/payment-dto';
import { PaymentMethod, PaymentStatus } from '../payment';
import { randomFrom } from './random';

const MINUTE = 60_000;
const PREFIXES = ['FT', 'ENC', 'RES'] as const;
const FAILURES = ['INSUFFICIENT_FUNDS', 'DECLINED', 'INVALID_CUSTOMER'] as const;

/** Invented payments of one merchant on one day, oldest first, up to the present moment. */
export function demoPaymentsOn(merchantId: string, day: string, now: Date): PaymentDto[] {
  const random = randomFrom(`${merchantId}/${day}`);
  const weekday = new Date(`${day}T00:00:00Z`).getUTCDay();
  const busyness = weekday === 0 ? 0.45 : weekday === 6 ? 0.8 : 1;
  const count = Math.round((26 + random() * 22) * busyness);
  const midnight = Date.parse(`${day}T00:00:00+02:00`);

  return Array.from({ length: count }, () => {
    // Always draw the same number of values, so that one payment cannot change the next.
    const [time, method, size, cents, outcome, failure, digits, prefix, id] = Array.from(
      { length: 9 },
      random,
    );
    const createdAt = midnight + (7 * 60 + Math.floor(time * 14 * 60)) * MINUTE;
    const status = pickStatus(outcome, now.getTime() - createdAt);
    const number = 1000 + Math.floor(digits * 9000);
    return {
      id: demoId(createdAt, id),
      merchantReference: `${pick(PREFIXES, prefix)}-${day.slice(2, 4)}${day.slice(5, 7)}-${number}`,
      amount: pickAmount(size, cents),
      currency: 'MZN',
      method: pickMethod(method),
      status,
      failureReason: status === 'FAILED' ? pick(FAILURES, failure) : null,
      providerReference: status === 'SUCCEEDED' ? `DEMO-${number}` : null,
      customerPhoneNumber: `*********${String(Math.floor(id * 1000)).padStart(3, '0')}`,
      createdAt: new Date(createdAt).toISOString(),
      updatedAt: new Date(Math.min(createdAt + MINUTE, now.getTime())).toISOString(),
    };
  })
    .filter((payment) => Date.parse(payment.createdAt) <= now.getTime())
    .sort((a, b) => a.id.localeCompare(b.id));
}

function pick<T>(values: readonly T[], random: number): T {
  return values[Math.floor(random * values.length)];
}

function pickMethod(random: number): PaymentMethod {
  return random < 0.57 ? 'MPESA' : random < 0.82 ? 'EMOLA' : random < 0.94 ? 'VISA' : 'MASTERCARD';
}

/** Mostly small purchases and a few large ones: 50 to 18,000 MZN, some with centavos. */
function pickAmount(size: number, cents: number): number {
  const meticais = Math.round((50 * Math.pow(360, size * size)) / 5) * 5;
  return meticais * 100 + (cents < 0.15 ? 50 : 0);
}

function pickStatus(random: number, age: number): PaymentStatus {
  if (age < 10 * MINUTE) {
    return 'PENDING';
  }
  if (random > 0.985 || (age < 120 * MINUTE && random > 0.8)) {
    return age < 48 * 60 * MINUTE ? 'PROCESSING' : 'EXPIRED';
  }
  return random < 0.91 ? 'SUCCEEDED' : random < 0.965 ? 'FAILED' : 'EXPIRED';
}

/** Begins with the creation time, like the identifiers of the API, so sorting by ID sorts by age. */
function demoId(createdAt: number, random: number): string {
  const time = createdAt.toString(16).padStart(12, '0');
  const tail = Math.floor(random * 0xffffffffffff)
    .toString(16)
    .padStart(12, '0');
  return `${time.slice(0, 8)}-${time.slice(8)}-7000-8000-${tail}`;
}

/** The creation time in an identifier made by `demoId`, or null for any other text. */
export function demoTimeOf(id: string): Date | null {
  const match = /^([0-9a-f]{8})-([0-9a-f]{4})-7000-8000-[0-9a-f]{12}$/.exec(id);
  return match && new Date(parseInt(match[1] + match[2], 16));
}
