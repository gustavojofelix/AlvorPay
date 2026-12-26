# Checkout sessions

A checkout session lets a customer pay on a page of AlvorPay, so that the merchant's site needs no payment form. The merchant's server decides everything except the method and phone number.

1. Your server creates a session with its API key and an `Idempotency-Key`:

   ```http
   POST /api/v1/checkout-sessions

   {
     "merchantReference": "ORDER-1042",
     "amount": 15000,
     "currency": "MZN",
     "description": "Two tickets",
     "returnUrl": "https://shop.example/thanks",
     "cancelUrl": "https://shop.example/basket"
   }
   ```

2. Send the customer to the `url` of the answer.
3. The page reads `GET /api/v1/checkout/sessions/{id}`, and pays with `POST /api/v1/checkout/sessions/{id}/payments`, which takes an `Idempotency-Key`, a `method` and a `customerPhoneNumber`.
4. Wait for the [webhook](webhooks.md), or read the session. **The customer's return to `returnUrl` proves nothing**, because anyone can open that address.

## Rules

- `methods` limits what is offered. Without it, the customer sees every method that the application may use.
- `expiresInMinutes` limits when the customer can start to pay: 1 to 1440, and 60 by default. A payment that already started can still finish.
- A session has at most one payment without a final result. A second attempt answers 409 `CHECKOUT_PAYMENT_IN_PROGRESS`, even from another browser tab.
- After a failed payment the customer can try again, with the same merchant reference. After a successful one the answer is 409 `CHECKOUT_SESSION_PAID`.
- Return addresses need https. They are not approved in advance.
- The page can be read for seven days after the session expired, because a result can take hours.

Anyone with the address can read the session. It therefore contains nothing about the customer.

Paying is limited to ten requests a minute from one network address, because each one sends a prompt to a phone. Customers who share an address, for example behind a mobile operator's gateway, share that limit. Raise `RateLimits:StrictRequestsPerAddress` if real traffic shows a problem; it also applies to sign-in.
