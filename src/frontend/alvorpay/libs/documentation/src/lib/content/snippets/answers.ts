export const APPLICATION_ANSWER = `{
  "id": "0197f39e-51d0-7a3c-9b1f-2c4d6e8f0a12",
  "name": "Loja online",
  "merchant": {
    "id": "0197f39d-08b2-7e64-8c5a-1b3d5f7a9c0e",
    "name": "Loja Exemplo",
    "status": "ACTIVE",
    "paymentMethods": ["MPESA", "EMOLA"]
  }
}`;

export const PAYMENT_ANSWER = `{
  "id": "0197f3a1-2b8f-7c11-8d42-6e9a1f4c5d30",
  "merchantReference": "ORDER-1042",
  "amount": 15000,
  "currency": "MZN",
  "method": "MPESA",
  "status": "PENDING",
  "failureReason": null,
  "providerReference": null,
  "customerPhoneNumber": "*********000",
  "createdAt": "2026-01-15T09:29:10Z",
  "updatedAt": "2026-01-15T09:29:10Z"
}`;

export const PAGE_ANSWER = `{
  "items": [
    ${PAYMENT_ANSWER.replaceAll('\n', '\n    ')}
  ],
  "nextCursor": null
}`;

export const ERROR_ANSWER = `{
  "title": "The request is invalid.",
  "status": 400,
  "code": "VALIDATION_FAILED",
  "traceId": "4bf92f3577b34da6a3ce929d0e0e4736",
  "errors": { "amount": ["Must be greater than zero."] }
}`;

export const EVENT = `{
  "id": "0197f3a2-6c1e-7b4d-9a55-3f0c8e2d1b76",
  "type": "payment.succeeded",
  "apiVersion": "v1",
  "createdAt": "2026-01-15T09:30:00Z",
  "data": {
    "paymentId": "0197f3a1-2b8f-7c11-8d42-6e9a1f4c5d30",
    "status": "SUCCEEDED"
  }
}`;

export const TEST_SIGNATURE = `AlvorPay-Timestamp: 1767261600
AlvorPay-Signature: v1=0f65c88a9f4b97fde6989c5e644d682daf513f4103e018bf51d3170cded1e794

{"id":"1"}`;
