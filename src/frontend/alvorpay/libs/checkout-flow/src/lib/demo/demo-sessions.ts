import { CheckoutPayment, CheckoutSession } from '../checkout-session';

/** One for each state, so that every page can be opened directly. Nothing here is a real order. */
export function demoSessions(now: string): CheckoutSession[] {
  const paid = (id: string, payment: Partial<CheckoutPayment>, acceptsPayment = false) =>
    session(id, {
      acceptsPayment,
      payment: {
        id: `demo-payment-${id}`,
        method: 'MPESA',
        status: 'SUCCEEDED',
        failureReason: null,
        updatedAt: now,
        ...payment,
      },
    });
  return [
    session('demo', { methods: ['MPESA', 'EMOLA', 'VISA', 'MASTERCARD'] }),
    session('demo-single', { methods: ['EMOLA'], description: null, returnUrl: null }),
    session('demo-none', { methods: [] }),
    session('demo-closed', { acceptsPayment: false }),
    paid('demo-paid', {}),
    paid('demo-pending', { status: 'PROCESSING' }),
    paid('demo-failed', { status: 'FAILED', failureReason: 'INSUFFICIENT_FUNDS' }, true),
    paid('demo-expired', { status: 'EXPIRED' }),
  ];
}

function session(id: string, own: Partial<CheckoutSession>): CheckoutSession {
  return {
    id,
    merchantName: 'Loja Exemplo',
    merchantReference: 'DEMO-1042',
    description: 'Duas capulanas e entrega em Maputo',
    amount: { amount: 125_000, currency: 'MZN' },
    methods: ['MPESA', 'EMOLA'],
    acceptsPayment: true,
    returnUrl: 'https://example.com/',
    cancelUrl: 'https://example.com/',
    expiresAt: new Date(Date.now() + 30 * 60_000).toISOString(),
    payment: null,
    ...own,
  };
}
