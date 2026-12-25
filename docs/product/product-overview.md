# Product overview

## Problem

An application that collects payments in Mozambique has to integrate each payment provider separately. Every provider has its own authentication, statuses, failure behaviour and reporting. Each Alvor product would otherwise repeat that work, and so would every external merchant.

## What AlvorPay provides

One API and one set of payment statuses across M-Pesa, e-Mola, Visa and Mastercard, with:

- payment collection from customers (C2B) and status tracking
- refunds and reversals where the provider supports them
- signed webhook notifications
- reconciliation against provider records
- a merchant portal
- separate sandbox and production environments

SDKs follow once the API is stable.

## Who uses it

| User | Needs |
|---|---|
| Application developer | A predictable API, a sandbox and clear errors |
| Merchant finance staff | Accurate transactions, refunds and reconciliation |
| Merchant administrator | Control over applications, credentials and staff access |
| Alvor operations | Onboarding, support, discrepancy handling and an audit trail |
| Paying customer | A clear prompt, one charge and a traceable reference |

## First applications

FleetOpsMZ, ISPC Fácil and VumaBook are the first integrations. They use the public API like any external merchant, with no private shortcuts, so they also test the product.

VukaSave is excluded for now. Savings and pooled contributions raise separate regulatory questions (OD-R3 in [open decisions](../decisions/open-decisions.md)).

## Outside the initial scope

- Holding customer balances, wallets or stored value
- Settling funds to merchants from accounts controlled by AlvorPay
- Payouts
- Recurring or stored-card payments
- Countries other than Mozambique, and currencies other than MZN

Each of these needs its own product decision and, for the first three, a regulatory one.

## Measures to define

Targets for payment success rate, time to a final status, unresolved discrepancies and availability will be set once provider agreements and pilot volumes are known. No target has been agreed yet.
