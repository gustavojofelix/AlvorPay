# Glossary

Use these terms in code, APIs and documentation.

| Term | Meaning |
|---|---|
| Acquirer | Licensed institution that processes card payments for merchants |
| Adapter | Code that translates between AlvorPay and one provider |
| Application | A merchant's system that calls the API. A merchant can have several |
| Callback | Message a provider sends to AlvorPay |
| Capability | An operation that a provider is verified to support |
| C2B | Customer-to-business payment |
| Discrepancy | A difference between AlvorPay's records and a provider's |
| Idempotency key | Client-supplied value that makes a repeated request safe |
| Merchant | Business that collects payments through AlvorPay |
| Merchant reference | The merchant's own identifier for a payment, such as an order number |
| Minor unit | Smallest unit of a currency. One metical is 100 centavos |
| Outbox | Table that stores messages in the same transaction as the data change |
| Payment attempt | One submission of a payment to a provider |
| Provider | External party that executes payments, such as M-Pesa or a card acquirer |
| Provider reference | The provider's identifier for a transaction |
| Refund | Return of all or part of a successful payment, with its own lifecycle |
| Reversal | A provider operation that undoes a transaction. Its exact meaning varies by provider |
| Settlement | Movement of collected funds to the merchant, tracked separately from payment status |
| Webhook | Signed message AlvorPay sends to a merchant |
