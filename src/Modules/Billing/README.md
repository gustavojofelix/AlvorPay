# Billing module

**Owns:** what merchants pay Alvor for using AlvorPay: plans, subscriptions and invoices.

**Does not own:** the payments of customers, which belong to [Payments](../Payments/README.md). Billing never reads or changes them.

**Rules to protect**

- The code contains no price and no tax rate. Staff enter both as fixed amounts, so nothing is calculated or rounded.
- An issued invoice cannot change. It can only be paid or cancelled, and it keeps its number.
- Numbers have no gaps within a year: `2026-000001`, `2026-000002`.
- AlvorPay never charges a merchant by itself. A person issues each invoice and confirms that the money arrived.
- Every status change is recorded with the person and an explanation.

## How it works

`BillingRun` in the worker looks every hour for subscriptions whose next period has started, and writes a draft invoice for each. Several workers never write the same one twice. Staff check the draft, add lines if needed and issue it. Merchants see invoices from that moment.

Cancelling a subscription ends it after its last invoiced period.

**An invoice is an internal record, not a certified tax document.** Mozambican invoicing rules and tax treatment need advice before a merchant receives one as such.

[ADR-017](../../../docs/decisions/ADR/ADR-017.md) explains why this is a module.
