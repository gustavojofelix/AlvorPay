import { DeliveryStatus, WebhookAttempt, WebhookDeliveryDetails } from '../webhook';

const MINUTE = 60_000;
const COUNT = 34;
/** Minutes before each repeat, as in docs/api/webhooks.md. */
const WAITS = [1 / 6, 1, 5, 15, 60, 120, 240, 480, 720];

type Failure = Pick<WebhookAttempt, 'responseStatus' | 'responseBody' | 'error'>;
const SERVER_ERROR: Failure = {
  responseStatus: 500,
  responseBody: '{"error":"DEMO-database unavailable"}',
  error: null,
};
const TIMEOUT: Failure = { responseStatus: null, responseBody: null, error: 'TIMEOUT' };

/**
 * Invented deliveries, newest first, created before `today` began. The newest one still fails, and
 * its ten attempts take longer than a day, so the next one is always ahead.
 */
export function demoDeliveries(url: string, today: number, now: number): WebhookDeliveryDetails[] {
  return Array.from({ length: COUNT }, (_, index) => {
    const createdAt = today - (index * 97 + 35) * MINUTE;
    const status: DeliveryStatus =
      index === 0 ? 'PENDING' : index === 22 || index === 30 ? 'DEAD' : 'DELIVERED';
    const failures =
      status === 'DEAD'
        ? 10
        : status === 'PENDING'
          ? attemptsBy(now - createdAt)
          : index % 9 === 4
            ? 2
            : 0;
    const attempts = attemptsOf(index, createdAt, failures, status === 'DELIVERED');
    const failed = index % 6 === 3;
    const eventType = failed ? 'payment.failed' : 'payment.succeeded';
    const paymentId = demoId(createdAt - MINUTE, index);
    const eventId = demoId(createdAt, index + 500);
    return {
      id: demoId(createdAt, index),
      eventId,
      eventType,
      paymentId,
      url,
      status,
      attemptCount: attempts.length,
      createdAt: iso(createdAt),
      nextAttemptAt:
        status === 'PENDING'
          ? iso(
              Date.parse(attempts[attempts.length - 1].startedAt) +
                WAITS[attempts.length - 1] * MINUTE,
            )
          : null,
      payload: JSON.stringify({
        id: eventId,
        type: eventType,
        apiVersion: 'v1',
        createdAt: iso(createdAt),
        data: { paymentId, status: failed ? 'FAILED' : 'SUCCEEDED' },
      }),
      attempts,
    };
  });
}

/** How many attempts have been made after this long. */
function attemptsBy(age: number): number {
  let total = 0;
  return 1 + WAITS.filter((wait) => (total += wait * MINUTE) <= age).length;
}

function attemptsOf(
  index: number,
  createdAt: number,
  failures: number,
  delivered: boolean,
): WebhookAttempt[] {
  let startedAt = createdAt;
  return Array.from({ length: failures + (delivered ? 1 : 0) }, (_, number) => {
    startedAt += number > 0 ? WAITS[number - 1] * MINUTE : 0;
    const failure = number % 3 === 2 ? TIMEOUT : SERVER_ERROR;
    return {
      id: `${index}-${number}`,
      startedAt: iso(startedAt),
      durationMilliseconds:
        number < failures && failure === TIMEOUT ? 10_000 : 90 + ((index * 37 + number * 53) % 240),
      ...(number < failures ? failure : { responseStatus: 200, responseBody: null, error: null }),
    };
  });
}

/** Begins with the creation time, like the identifiers of the API, so sorting by ID sorts by age. */
function demoId(time: number, tail: number): string {
  const digits = time.toString(16).padStart(12, '0');
  return `${digits.slice(0, 8)}-${digits.slice(8)}-7000-8000-${String(tail).padStart(12, '0')}`;
}

function iso(time: number): string {
  return new Date(time).toISOString();
}
