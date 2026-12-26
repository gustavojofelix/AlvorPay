# Reconciliation module

**Owns:** imported provider statements, their comparison with payments and refunds, and the explanations of differences.

**Does not own:** payment state. It never changes a payment, and nothing is marked as settled by it.

**Rules to protect**

- Imported lines are kept unaltered.
- Comparing a day again replaces the earlier comparison, which stays visible as `SUPERSEDED`. Explanations carry over when the same difference is found again.
- A difference stays open until a person explains it.
- A statement from the mock provider is always marked as simulated.

## How it works

A comparison covers one provider and one Mozambican day. `DailyReconciliation` in the worker requests the previous day by itself, and staff can request any other. `ReconciliationProcessor` then fetches the statement through `IProviderStatements`, stores its lines and matches them with `StatementMatcher`.

| Finding | Meaning |
|---|---|
| `MATCHED` | Reference, amount and currency agree |
| `MISSING_AT_PROVIDER` | AlvorPay recorded a success that the statement lacks |
| `UNEXPECTED` | The statement has a reference that AlvorPay does not know |
| `DUPLICATE` | The statement lists a reference more than once |
| `AMOUNT_MISMATCH` | The amounts differ |
| `STATUS_MISMATCH` | Money moved for something that did not succeed in AlvorPay |

A payment near midnight can appear on another day in the statement. Records up to one hour outside the day are therefore used for matching, but not reported.

The matcher knows only `StatementLine`. An adapter for a real provider turns its own format into that, once the format is known (OD-P1 to OD-P3 in [open decisions](../../../docs/decisions/open-decisions.md)).

**Not built:** the settlement of money to merchants. No partner's settlement records are available, and OD-R2 decides who receives the funds. Every successful payment therefore keeps the settlement status `AWAITING`.

The [runbook](../../../docs/operations/runbooks.md#discrepancies-in-reconciliation) says what to do with each finding.
