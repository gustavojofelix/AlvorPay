import { Injectable, InjectionToken, inject } from '@angular/core';
import { Observable, defer, delay, of } from 'rxjs';
import { ApiError, CursorPage } from '@alvorpay/shared/models';
import { Clock } from '@alvorpay/shared/services';
import { addDays } from '@alvorpay/shared/utilities';
import { BillingGateway } from '../billing/billing-gateway';
import { Invoice, InvoiceDetails, Subscription } from '../billing/invoice';
import { Business } from '../business/business';
import { BusinessChange, BusinessGateway } from '../business/business-gateway';
import { Member, MemberRole } from '../team/member';
import { Invitation, TeamGateway } from '../team/team-gateway';

export const DEMO_MERCHANT_DELAY = new InjectionToken<number>('DEMO_MERCHANT_DELAY');

interface DemoState {
  business: Business;
  members: readonly Member[];
}

const mzn = (amount: number) => ({ amount, currency: 'MZN' });

/** One invented business for each merchant. Changes last until the page is reloaded. */
@Injectable()
export class DemoMerchant implements BusinessGateway, TeamGateway, BillingGateway {
  private readonly delay = inject(DEMO_MERCHANT_DELAY);
  private readonly clock = inject(Clock);
  private readonly states = new Map<string, DemoState>();

  get(merchantId: string): Observable<Business> {
    return this.answer(() => this.stateOf(merchantId).business);
  }

  update(merchantId: string, { name, ...profile }: BusinessChange): Observable<void> {
    return this.answer(() => {
      const state = this.stateOf(merchantId);
      const isComplete = Object.values({ ...profile, website: 'optional' }).every(Boolean);
      state.business = { ...state.business, name, profile, isComplete };
    });
  }

  requestVerification(merchantId: string): Observable<void> {
    return this.answer(() => {
      const state = this.stateOf(merchantId);
      if (!state.business.isComplete) {
        throw new ApiError('invalid', 'PROFILE_INCOMPLETE');
      }
      state.business = { ...state.business, verification: 'SUBMITTED' };
    });
  }

  members(merchantId: string): Observable<readonly Member[]> {
    return this.answer(() => this.stateOf(merchantId).members);
  }

  invite(merchantId: string, { name, email, role }: Invitation): Observable<void> {
    return this.answer(() => {
      const state = this.stateOf(merchantId);
      if (state.members.some((member) => member.email === email)) {
        throw new ApiError('conflict', 'ALREADY_MEMBER');
      }
      const id = `demo-member-${state.members.length + 1}`;
      const addedAt = this.clock.now().toISOString();
      state.members = [...state.members, { id, name, email, role, status: 'INVITED', addedAt }];
    });
  }

  changeRole(merchantId: string, memberId: string, role: MemberRole): Observable<void> {
    return this.answer(() => {
      const state = this.stateOf(merchantId);
      this.keepAnOwner(state, memberId, role);
      state.members = state.members.map((member) =>
        member.id === memberId ? { ...member, role } : member,
      );
    });
  }

  remove(merchantId: string, memberId: string): Observable<void> {
    return this.answer(() => {
      const state = this.stateOf(merchantId);
      this.keepAnOwner(state, memberId, null);
      state.members = state.members.filter(({ id }) => id !== memberId);
    });
  }

  subscription(): Observable<Subscription> {
    return this.answer(() => ({
      planName: 'Plano de exemplo',
      interval: 'MONTHLY',
      price: mzn(150_000),
      tax: mzn(24_000),
      startsOn: addDays(this.clock.today(), -70),
      nextInvoiceOn: addDays(this.clock.today(), 20),
      endsOn: null,
    }));
  }

  invoices(): Observable<CursorPage<Invoice>> {
    return this.answer(() => ({
      items: this.demoInvoices().map(({ lines: _lines, ...invoice }) => invoice),
      nextCursor: null,
    }));
  }

  invoice(_merchantId: string, id: string): Observable<InvoiceDetails> {
    return this.answer(() => {
      const invoice = this.demoInvoices().find((candidate) => candidate.id === id);
      if (!invoice) {
        throw new ApiError('not-found');
      }
      return invoice;
    });
  }

  private demoInvoices(): InvoiceDetails[] {
    const today = this.clock.today();
    return (['ISSUED', 'PAID'] as const).map((status, index) => ({
      id: `demo-invoice-${index + 1}`,
      number: `DEMO-${2 - index}`,
      status,
      periodStart: addDays(today, -10 - index * 30),
      periodEnd: addDays(today, 19 - index * 30),
      dueOn: addDays(today, 5 - index * 30),
      net: mzn(150_000),
      tax: mzn(24_000),
      total: mzn(174_000),
      lines: [
        {
          description: 'Plano de exemplo',
          quantity: 1,
          unitPrice: mzn(150_000),
          net: mzn(150_000),
          tax: mzn(24_000),
        },
      ],
    }));
  }

  private keepAnOwner({ members }: DemoState, changedId: string, role: MemberRole | null): void {
    const owners = members.filter((member) =>
      member.id === changedId ? role === 'OWNER' : member.role === 'OWNER',
    );
    if (owners.length === 0) {
      throw new ApiError('invalid', 'LAST_OWNER');
    }
  }

  private stateOf(merchantId: string): DemoState {
    const known = this.states.get(merchantId) ?? this.invent(merchantId);
    this.states.set(merchantId, known);
    return known;
  }

  private invent(merchantId: string): DemoState {
    const addedAt = this.clock.now().toISOString();
    return {
      business: {
        id: merchantId,
        name: 'Loja Exemplo',
        status: 'ACTIVE',
        verification: 'NOT_SUBMITTED',
        verificationNote: null,
        paymentMethods: ['MPESA', 'EMOLA'],
        profile: {
          legalName: 'Loja Exemplo, Lda',
          taxNumber: '400000000',
          address: null,
          website: null,
          contactName: null,
          contactEmail: null,
          contactPhone: null,
        },
        isComplete: false,
      },
      members: [
        {
          id: 'demo-member-1',
          name: 'Ana Macuácua',
          email: 'ana@exemplo.co.mz',
          role: 'OWNER',
          status: 'ACTIVE',
          addedAt,
        },
        {
          id: 'demo-member-2',
          name: 'Rui Tembe',
          email: 'rui@exemplo.co.mz',
          role: 'DEVELOPER',
          status: 'INVITED',
          addedAt,
        },
      ],
    };
  }

  private answer<T>(create: () => T): Observable<T> {
    const answer = defer(() => of(create()));
    return this.delay > 0 ? answer.pipe(delay(this.delay)) : answer;
  }
}
