import { PaymentMethod } from '@alvorpay/payments';
import { Merchant, MerchantApplication } from '../merchants/merchant';

const DAY = 86_400_000;

interface Example {
  readonly name: string;
  /** Days since the registration. */
  readonly age: number;
  readonly methods: readonly PaymentMethod[];
  readonly applications: readonly string[];
  readonly suspendedDaysAgo?: number;
}

/** The first two are those of the merchant portal. Every name says that it is an example. */
const EXAMPLES: readonly Example[] = [
  {
    name: 'Loja Exemplo',
    age: 210,
    methods: ['MPESA', 'EMOLA'],
    applications: ['Loja online', 'Aplicação móvel'],
  },
  {
    name: 'Transportes Exemplo',
    age: 184,
    methods: ['MPESA'],
    applications: ['Loja online', 'Aplicação móvel'],
  },
  { name: 'Farmácia Exemplo', age: 142, methods: ['MPESA', 'EMOLA'], applications: ['Balcão'] },
  { name: 'Escola Exemplo', age: 96, methods: ['MPESA', 'EMOLA'], applications: ['Propinas'] },
  {
    name: 'Eventos Exemplo',
    age: 71,
    methods: ['EMOLA'],
    applications: ['Bilheteira'],
    suspendedDaysAgo: 3,
  },
  { name: 'Restaurante Exemplo', age: 38, methods: ['MPESA'], applications: ['Encomendas'] },
  { name: 'Ginásio Exemplo', age: 1, methods: [], applications: [] },
];

export interface DemoMerchant {
  readonly merchant: Merchant;
  readonly suspendedAt: number | null;
  readonly applications: readonly MerchantApplication[];
}

/** Oldest first. `today` is the start of the day, so that times do not move while someone looks. */
export function demoMerchants(today: number): DemoMerchant[] {
  return EXAMPLES.map((example, index) => {
    const id = `demo-merchant-${index + 1}`;
    const createdAt = today - example.age * DAY + (9 * 60 + index * 17) * 60_000;
    const suspendedAt = example.suspendedDaysAgo
      ? today - example.suspendedDaysAgo * DAY + 15 * 3_600_000
      : null;
    return {
      merchant: {
        id,
        name: example.name,
        status: suspendedAt ? 'SUSPENDED' : 'ACTIVE',
        paymentMethods: example.methods,
        createdAt: iso(createdAt),
        updatedAt: iso(suspendedAt ?? createdAt + 3_600_000),
      },
      suspendedAt,
      applications: example.applications.map((name, position) => ({
        id: `${id}-application-${position + 1}`,
        merchantId: id,
        merchantName: example.name,
        name,
        activeKeys: position === 0 ? 1 : 0,
        createdAt: iso(createdAt + (position + 2) * 3_600_000),
      })),
    };
  });
}

function iso(time: number): string {
  return new Date(time).toISOString();
}
