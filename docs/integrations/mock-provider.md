# Mock provider

`MockPaymentProvider` is the only provider that works today. It moves no money and does not imitate a real provider. The hosts refuse to start with it in production or where live API keys are accepted, and reconciliation marks its statements as simulated.

## Turning it on

| Setting | Meaning |
|---|---|
| `Providers:EnableMock` | `true` to enable it |
| `Providers:Routes:MPESA`, `Providers:Routes:EMOLA` | `MOCK` to send the method there |
| `Providers:Mock:CallbackUrl` | Where the worker sends callbacks. Without it, results come from status queries |
| `Providers:Mock:CallbackSecret` | Signs callbacks. The API and the worker need the same value |
| `Providers:Mock:CallbackDelay` | How long the simulated customer takes. 3 seconds by default |

## Payments

The last three digits of the phone number choose what happens. The same number always gives the same result.

| Digits | Behaviour | Final status |
|---|---|---|
| 001 | The customer has too little money | `FAILED` |
| 002 | Accepted, then collected | `SUCCEEDED` after a status check |
| 003 | Collected, but the answer is lost | `SUCCEEDED` after a status check |
| 004 | The request never arrives | `FAILED` after a status check |
| 005 | Never gives a clear answer | Stays `PROCESSING`, with a review later |
| 006 | Reports a different amount | Stays `PROCESSING`, with a review |
| 007 | The customer does not respond | `EXPIRED`, or `CANCELLED` if you cancel first |
| 008 | Reports success with a callback | `SUCCEEDED` |
| 009 | The same callback arrives three times | `SUCCEEDED` once |
| 010 | The callback has a wrong signature | `SUCCEEDED` after a status check |
| 011 | Collected, but missing in the statement | `SUCCEEDED` |
| 012 | Collected, and listed twice in the statement | `SUCCEEDED` |
| 013 | Collected, with another amount in the statement | `SUCCEEDED` |
| 014 | Collected, with an unknown reference in the statement | `SUCCEEDED` |
| Any other | Collected at once | `SUCCEEDED` |

## Refunds

The last two digits of the refund's amount in minor units choose what happens.

| Digits | Behaviour | Final status |
|---|---|---|
| 01 | Refused | `FAILED` |
| 02 | Accepted, then given back | `SUCCEEDED` after a status check |
| 03 | Given back, but the answer is lost | `SUCCEEDED` after a status check |
| 05 | Never gives a clear answer | Stays `PROCESSING`, with a review later |
| 06 | Reports a different amount | Stays `PROCESSING`, with a review |
| Any other | Given back at once | `SUCCEEDED` |

## Limits

- **It keeps its records in the memory of one worker.** After a restart, or with a second worker, an unfinished payment is reported as failed, and earlier payments are missing in reconciliation.
- It supports M-Pesa and e-Mola as methods only, not cards.
