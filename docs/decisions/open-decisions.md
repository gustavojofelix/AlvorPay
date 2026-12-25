# Open decisions

Unresolved questions that affect the design, delivery or legality of the platform. Close one by recording the outcome here and, for architecture, in an [ADR](README.md). Last updated on 25 December 2026.

**Start first:** OD-R1, OD-P1, OD-P2 and OD-P3. They depend on outside parties and will take the longest.

Owners are roles; assign named people when work begins.

## Regulatory

Background: [regulatory considerations](../product/regulatory-considerations.md).

| ID | Question | Impact | Owner | Needed by |
|---|---|---|---|---|
| OD-R1 | Does AlvorPay need Banco de Moçambique authorisation as a payment aggregator, or can it operate under a licensed partner? | Could prevent launch or change the business model | Legal | Advice during Phase 1; blocks Phase 10 |
| OD-R2 | Who contracts with merchants, and whose accounts receive the funds? | Shapes the merchant model, provider accounts and settlement | Business, Legal | Phase 5; blocks Phase 10 |
| OD-R3 | Which rules apply to VukaSave? | VukaSave stays excluded | Legal | Before any VukaSave work |
| OD-R4 | Which data protection, location, retention and cybersecurity duties apply? | Affects hosting, retention and incident handling | Legal, Security | Hosting choice; blocks Phase 10 |
| OD-R5 | Which merchant due-diligence duties apply, and who performs them? | Shapes onboarding data and approval steps | Legal, Operations | Phase 2 design; blocks Phase 10 |
| OD-R6 | Do the *Rede Única Nacional* rules affect card processing? | Limits the choice of acquirer | Legal, Business | Phase 9 |

## Providers

Background: [provider capabilities](../integrations/provider-capabilities.md).

| ID | Question | Impact | Owner | Needed by |
|---|---|---|---|---|
| OD-P1 | Obtain the M-Pesa agreement, detailed specification and sandbox access | Blocks the first real adapter | Business | Phase 5 |
| OD-P2 | Does e-Mola offer a merchant API, and on what terms? No public documentation was found | May delay or remove e-Mola | Business | Phase 9 |
| OD-P3 | Which acquirer will provide hosted Visa and Mastercard checkout in MZN? | Blocks cards and defines PCI DSS scope | Business, Security | Phase 9 |
| OD-P4 | How are M-Pesa callbacks authenticated? The public page does not say | Decides whether a callback can be trusted as evidence | Engineering | Phase 5 |
| OD-P5 | Do merchants use their own provider accounts or one belonging to AlvorPay? | Affects credentials, funds and authorisation; follows OD-R2 | Business, Engineering | Phase 5 |

## Technical

| ID | Question | Recommendation | Owner | Needed by |
|---|---|---|---|---|
| OD-T5 | How long are idempotency keys kept? [ADR-007](ADR/ADR-007.md) sets a minimum of 24 hours | Seven days, to cover a weekend outage on the client side | Project owner | Phase 3 |
| OD-T7 | Are the payment transitions right, and what happens when success arrives after a final status? | Keep the final status and raise a discrepancy. [Payment lifecycle](../architecture/payment-lifecycle.md) | Project owner | Phase 3 |
| OD-T8 | Where is the platform hosted, and which secrets manager is used? | Choose after OD-R4. Must allow M-Pesa callback ports from 11000 to 19000 | Engineering, Security | Phase 5 for callbacks; blocks Phase 10 |
| OD-T9 | How do portal users sign in? | Use an established identity product with multi-factor authentication | Engineering, Security | Phase 8 |
| OD-T11 | Does payment creation wait for the provider? | Save, return `PENDING` and submit in the background. Merchants then follow status or webhooks | Project owner | Phase 3 |

## Closed

All closed on 25 December 2026.

| ID | Outcome |
|---|---|
| OD-T1 | Use the RabbitMQ client directly. [ADR-009](ADR/ADR-009.md) |
| OD-T2 | Use Angular 22 |
| OD-T3 | Seven modules. [ADR-002](ADR/ADR-002.md) |
| OD-T4 | Integer minor units. [ADR-005](ADR/ADR-005.md) |
| OD-T6 | One schema per module; row-level security is evaluated in Phase 2. [ADR-004](ADR/ADR-004.md) |
| OD-T10 | Separate worker from the same codebase. Adopted as recommended when Phase 1 began |
