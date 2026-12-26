import { CodeExamples } from '../../article';

function post(path: string, idempotencyKey: string, body: object): CodeExamples {
  const json = JSON.stringify(body, null, 2);
  return {
    curl: `curl "$ALVORPAY_URL${path}" \\
  -H "Authorization: Bearer $ALVORPAY_KEY" \\
  -H "Content-Type: application/json" \\
  -H "Idempotency-Key: ${idempotencyKey}" \\
  -d '${json}'`,
    node: `const response = await fetch(process.env.ALVORPAY_URL + '${path}', {
  method: 'POST',
  headers: {
    Authorization: 'Bearer ' + process.env.ALVORPAY_KEY,
    'Content-Type': 'application/json',
    'Idempotency-Key': '${idempotencyKey}',
  },
  body: JSON.stringify(${json.replaceAll('\n', '\n  ')}),
});
console.log(response.status, await response.json());`,
  };
}

export const CREATE_REFUND = post(
  '/api/v1/payments/0197f3a1-2b8f-7c11-8d42-6e9a1f4c5d30/refunds',
  'order-1042-refund-1',
  { amount: 5000, reason: 'One item was out of stock' },
);

export const CREATE_CHECKOUT = post('/api/v1/checkout-sessions', 'order-1042-checkout-1', {
  merchantReference: 'ORDER-1042',
  amount: 15000,
  currency: 'MZN',
  description: 'Two tickets',
  returnUrl: 'https://shop.example/thanks',
  cancelUrl: 'https://shop.example/basket',
});
