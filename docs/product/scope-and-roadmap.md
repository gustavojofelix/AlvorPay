# Scope and roadmap

Phases run in order of dependency. Dates are not set, because several phases depend on external agreements. Progress is recorded in the [implementation tracker](../IMPLEMENTATION_TRACKER.md); decision IDs refer to [open decisions](../decisions/open-decisions.md).

| Phase | Outcome | Must be settled first |
|---|---|---|
| 0. Initialisation | Structure, documentation and decision log | None |
| 1. Foundation | Solution, hosts, local dependencies, CI and architecture tests | Settled |
| 2. Merchants and access | Merchants, applications and API credentials with proven tenant isolation | OD-R5 for onboarding design |
| 3. Payment core | Complete payment lifecycle with the mock provider | OD-T5, OD-T7, OD-T11 |
| 4. Merchant webhooks | Signed delivery, retries and dead letters | None |
| 5. M-Pesa sandbox | First real adapter, passing contract tests | OD-P1, OD-P4, OD-P5 |
| 6. Refunds | Refund lifecycle where capabilities are verified | Verified refund capability |
| 7. Reconciliation | Statement import, matching and discrepancy handling | Provider statement access |
| 8. Portal | Merchant and administration interface | Settled for sign-in; OD-R5 for registration |
| 9. e-Mola and cards | Remaining adapters | OD-P2, OD-P3, OD-R6 |
| 10. Production readiness | Pilot with one internal application | OD-R1, OD-R2, OD-R4, OD-R5, OD-T8 |

The portal can start after Phase 3 in parallel with Phases 4 to 7.

On 26 December 2026 the project owner asked for the complete backend with the mock provider. Refunds, reconciliation and the portal's endpoints were therefore built before a provider was available. Phases 5, 6, 7 and 9 stay open for the real providers.

## Why OD-R1 should start now

OD-R1, whether AlvorPay needs its own authorisation, only blocks Phase 10 on paper. In practice it could change who contracts with merchants and how money flows, which affects the merchant model and provider credentials in Phases 2 and 5. Legal advice should begin during Phase 1.

## Production gate

Passing local or sandbox tests does not make the platform ready for production. Phase 10 also requires:

- the regulatory position confirmed in writing
- signed provider agreements and verified production capabilities
- a security review with findings resolved
- a tested restore from backup
- reconciliation running against real provider records
- monitoring, alerting and an incident process with named owners
