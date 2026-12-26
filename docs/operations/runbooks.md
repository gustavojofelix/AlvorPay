# Runbooks

What to do when something goes wrong. Paths are under `/api/v1`, and commands belong to `AlvorPay.Admin`.

**Never change a payment in the database.** A status without evidence hides money that is missing.

## Provider outage

*Signs:* `GET admin/providers` shows `DEGRADED` or `DOWN`; `alvorpay.payments.provider_results` shows many unknown results.

1. Turn the provider off for new payments: `PUT admin/providers/{code}/availability` with a note. Merchants then get `PAYMENT_METHOD_NOT_AVAILABLE`, which is better than payments without a result.
2. Leave payments under way alone. The worker keeps asking for their status, at most every hour.
3. Tell merchants not to charge the same customers again.
4. When the provider answers again, turn it on and watch `alvorpay.payments.most_overdue` fall.
5. Compare the affected days in reconciliation.

## Payments with an unknown outcome

*Signs:* `alvorpay.payments.open_reviews` rises.

1. Open `GET admin/reviews`, oldest first. The payment's page shows each attempt, status change and reference.
2. Ask the provider about the reference. Write down who confirmed it and when.
3. If the provider's own systems now answer correctly, the next status check finishes the payment. Then close the review with an explanation.
4. If the provider confirms a result that its status query does not show, **AlvorPay has no way to set it by hand yet**. Leave the review open and tell the merchant.

## Success reported after a final status

*Signs:* a review with the reason that a final status is contradicted.

The customer was charged for a payment that the merchant sees as failed or expired.

1. Confirm with the provider that the money was collected.
2. Tell the merchant. AlvorPay cannot refund this payment, because only a succeeded one can be refunded, so the money goes back outside AlvorPay.
3. Close the review and state the provider's reference and how the money was returned.

## Leaked credential

| Credential | Action |
|---|---|
| API key | Revoke it: `revoke-credential`, or the portal. It stops at once. Then look at the payments and refunds since the leak |
| Webhook secret | Add a second secret, let the merchant switch, then revoke the first |
| Portal password or session | `PUT admin/users/{userId}/status` disables the user and ends every session. Check the audit log for that user |
| Password of the application's database account | Change it in PostgreSQL, then in the settings, and restart the hosts |
| Encryption key | Add a new key, make it the active one, and replace every secret that the old one protected |
| Provider credential | Turn the provider off, ask it for new credentials, then turn it on |

Write down what was exposed and for how long. OD-R4 decides who must be told, and when.

## Webhooks that were given up

*Signs:* `alvorpay.webhooks.dead` rises.

1. `GET admin/webhook-deliveries?status=DEAD` shows the merchant and the last answer.
2. Ask the merchant to repair its server.
3. Send each one again with `POST admin/webhook-deliveries/{id}/retry`. Members with the right role can do this in the portal.

## Dead letters

*Signs:* `alvorpay.consumer.messages` with the outcome `dead_lettered`, or messages in a queue that ends in `.dead`.

1. Find the cause in the logs with the message's trace ID, and repair it first.
2. Move the messages back to their queue in the RabbitMQ console. A repeat is harmless for 90 days, while the inbox remembers it.
3. Never empty the queue without knowing what was in it.

## Events that do not leave the outbox

*Signs:* `alvorpay.outbox.oldest_pending_age` rises.

1. Check RabbitMQ: disk space, memory alarms and the password.
2. Restart the worker if the broker is healthy. Nothing is lost while events wait.

## Discrepancies in reconciliation

| Finding | Likely meaning | Next step |
|---|---|---|
| `MISSING_AT_PROVIDER` | AlvorPay says paid, the provider does not list it | The most serious one. Ask the provider before the merchant delivers more |
| `UNEXPECTED` | The provider lists money that AlvorPay does not know | Look for a wrong reference, or a payment lost in a restore |
| `AMOUNT_MISMATCH` | Different amounts | Ask the provider, and compare its fee rules |
| `STATUS_MISMATCH` | The provider moved money for a payment without success | Open the payment's review |
| `DUPLICATE` | The provider lists the same reference twice | The customer may have been charged twice |

Record the explanation with `POST admin/reconciliation/items/{id}/resolution`. It changes no payment.
