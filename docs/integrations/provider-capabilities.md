# Provider capabilities

This register separates what is confirmed from what is assumed. An operation can be enabled only when its state is **Verified**.

- **Unknown:** no official information found.
- **Published:** official material mentions it, but we have not tested it.
- **Verified:** tested in the named environment and covered by our agreement.

No capability is verified yet. Last reviewed on 25 December 2026.

| Capability | M-Pesa | e-Mola | Cards |
|---|---|---|---|
| Collection (C2B) | Published | Unknown | Unknown |
| Status query | Published | Unknown | Unknown |
| Reversal | Published | Unknown | Unknown |
| Partial refund | Unknown | Unknown | Unknown |
| Callback | Published, as asynchronous responses | Unknown | Unknown |
| Callback authentication | Unknown | Unknown | Unknown |
| Safe repeat of a submission | Unknown | Unknown | Unknown |
| Statement or settlement file | Unknown | Unknown | Unknown |

## M-Pesa

Source: the public [Vodacom M-Pesa developer documentation](https://developer.mpesa.vm.co.mz/documentation/). Detailed endpoint pages require an account and have not been reviewed.

The public page states that:

- the exposed endpoints cover C2B, reversals and transaction status queries
- authentication uses a bearer token, made by encrypting the API key with the portal's RSA public key
- the APIs are synchronous by default
- registering an asynchronous response URL switches **all** APIs on the account to asynchronous mode
- the asynchronous URL must use HTTPS on a port from **11000 to 19000**

This affects the design in two ways:

1. **Callback port.** Hosting, firewall and TLS must support a public endpoint in that range. Port 443 will not receive callbacks. Many managed hosting platforms expose only 80 and 443, so check this before choosing one (OD-T8).
2. **Callback authenticity.** The public page does not explain how to verify that a callback came from M-Pesa. Until Vodacom confirms a method, treat callbacks as prompts to run a status query, not as proof (OD-P4).

Still needed from Vodacom: the detailed specification, result codes, time limits, reversal conditions, duplicate-reference behaviour, statement access and go-live requirements.

## e-Mola

A search found no public merchant API documentation. Contact Movitel for its specification, sandbox and commercial terms (OD-P2). Do not start the adapter from community libraries.

## Cards

No acquirer has been selected, so nothing can be recorded. The acquirer must offer hosted checkout for Visa and Mastercard, support MZN, verify callbacks and provide settlement records (OD-P3).

## Updating this register

Change a state only with evidence: link the official document or test record, and note the date and environment. A sandbox result must say so, because production can differ.

Decision IDs refer to [open decisions](../decisions/open-decisions.md).
