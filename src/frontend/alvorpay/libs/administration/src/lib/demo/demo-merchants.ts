import { PaymentMethod } from '@alvorpay/payments';
import {
  Merchant,
  MerchantApplication,
  MerchantMember,
  VerificationStatus,
} from '../merchants/merchant';

const DAY = 86_400_000;
export const DEMO_CURRENCY = 'MZN';

interface Example {
  readonly name: string;
  /** Days since the registration. */
  readonly age: number;
  readonly methods: readonly PaymentMethod[];
  readonly applications: readonly string[];
  readonly suspendedDaysAgo?: number;
  readonly verification: VerificationStatus;
}

/** The first two are those of the merchant portal. Every name says that it is an example. */
const EXAMPLES: readonly Example[] = [
  {
    name: 'Loja Exemplo',
    verification: 'VERIFIED',
    age: 210,
    methods: ['MPESA', 'EMOLA'],
    applications: ['Loja online', 'Aplicação móvel'],
  },
  {
    name: 'Transportes Exemplo',
    verification: 'VERIFIED',
    age: 184,
    methods: ['MPESA'],
    applications: ['Loja online', 'Aplicação móvel'],
  },
  {
    name: 'Farmácia Exemplo',
    verification: 'SUBMITTED',
    age: 142,
    methods: ['MPESA', 'EMOLA'],
    applications: ['Balcão'],
  },
  {
    name: 'Escola Exemplo',
    verification: 'VERIFIED',
    age: 96,
    methods: ['MPESA', 'EMOLA'],
    applications: ['Propinas'],
  },
  {
    name: 'Eventos Exemplo',
    verification: 'REJECTED',
    age: 71,
    methods: ['EMOLA'],
    applications: ['Bilheteira'],
    suspendedDaysAgo: 3,
  },
  {
    name: 'Restaurante Exemplo',
    verification: 'SUBMITTED',
    age: 38,
    methods: ['MPESA'],
    applications: ['Encomendas'],
  },
  { name: 'Ginásio Exemplo', verification: 'NOT_SUBMITTED', age: 1, methods: [], applications: [] },
];

export interface DemoMerchant {
  readonly merchant: Merchant;
  readonly suspendedAt: number | null;
  readonly applications: readonly MerchantApplication[];
  readonly members: readonly (MerchantMember & { readonly merchantId: string })[];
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
        verification: example.verification,
        verificationNote:
          example.verification === 'REJECTED' ? 'O NUIT de exemplo não corresponde ao nome.' : null,
        paymentMethods: example.methods,
        currencies: [DEMO_CURRENCY],
        profile: profileOf(example),
        limits: {
          minAmount: null,
          // Only the first one has limits, to show both cases.
          maxAmount: index === 0 ? { amount: 5_000_000, currency: DEMO_CURRENCY } : null,
          dailyAmount: index === 0 ? { amount: 50_000_000, currency: DEMO_CURRENCY } : null,
        },
        createdAt: iso(createdAt),
        updatedAt: iso(suspendedAt ?? createdAt + 3_600_000),
      },
      suspendedAt,
      applications: example.applications.map((name, position) => ({
        id: `${id}-application-${position + 1}`,
        merchantId: id,
        merchantName: example.name,
        name,
        description: null,
        status: 'ACTIVE' as const,
        paymentMethods: [],
        activeKeys: position === 0 ? 1 : 0,
        createdAt: iso(createdAt + (position + 2) * 3_600_000),
      })),
      members:
        example.verification === 'NOT_SUBMITTED'
          ? []
          : [
              {
                id: `demo-member-${index + 1}`,
                merchantId: id,
                name: 'Proprietário Exemplo',
                email: `proprietario${index + 1}@exemplo.co.mz`,
                role: 'OWNER',
                status: 'ACTIVE' as const,
                addedAt: iso(createdAt + 3_600_000),
              },
            ],
    };
  });
}

function profileOf({ name, verification }: Example): Merchant['profile'] {
  const isComplete = verification !== 'NOT_SUBMITTED';
  return {
    legalName: isComplete ? `${name}, Lda` : null,
    taxNumber: isComplete ? '000000000' : null,
    address: isComplete ? 'Avenida Exemplo, Maputo' : null,
    website: null,
    contactName: isComplete ? 'Contacto Exemplo' : null,
    contactEmail: isComplete ? 'contacto@exemplo.co.mz' : null,
    contactPhone: isComplete ? '+258 80 000 0000' : null,
    isComplete,
  };
}

function iso(time: number): string {
  return new Date(time).toISOString();
}
