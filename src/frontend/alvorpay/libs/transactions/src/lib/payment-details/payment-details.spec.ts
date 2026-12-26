import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { AuthenticationGateway, SessionStore } from '@alvorpay/authentication';
import {
  OPEN_STATUSES,
  PAYMENT_STATUSES,
  PaymentDetails,
  PaymentsGateway,
} from '@alvorpay/payments';
import { ApiError } from '@alvorpay/shared/models';
import { DETAILS, REFUND, SESSION } from '../testing';
import { PaymentDetailsPage } from './payment-details';

const WARNING = 'Não volte a cobrar';

describe('PaymentDetailsPage', () => {
  const payments = {
    get: vi.fn(),
    events: vi.fn(),
    refundsOf: vi.fn(),
    refund: vi.fn(),
    cancel: vi.fn(),
  };
  let fixture: ComponentFixture<PaymentDetailsPage>;

  beforeEach(async () => {
    localStorage.clear();
    HTMLDialogElement.prototype.showModal ??= function (this: HTMLDialogElement) {
      this.open = true;
    };
    HTMLDialogElement.prototype.close ??= function (this: HTMLDialogElement) {
      this.open = false;
    };
    payments.events
      .mockReset()
      .mockReturnValue(
        of([
          { status: 'SUCCEEDED', source: 'CALLBACK', reason: null, occurredAt: DETAILS.updatedAt },
        ]),
      );
    payments.refundsOf.mockReset().mockReturnValue(of([REFUND]));
    payments.refund.mockReset().mockReturnValue(of(REFUND));
    payments.cancel.mockReset().mockReturnValue(of(DETAILS));
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: PaymentsGateway, useValue: payments },
        { provide: AuthenticationGateway, useValue: { signIn: () => of(SESSION) } },
      ],
    });
    await TestBed.inject(SessionStore).signIn({ email: '', password: '' });
  });

  async function render(change: Partial<PaymentDetails> = {}): Promise<string> {
    payments.get.mockReset().mockReturnValue(of({ ...DETAILS, ...change }));
    return show();
  }

  async function show(): Promise<string> {
    fixture = TestBed.createComponent(PaymentDetailsPage);
    fixture.componentRef.setInput('id', 'p1');
    await fixture.whenStable();
    return text();
  }

  const text = () => fixture.nativeElement.textContent.replace(/\s+/g, ' ');

  it('shows the payment', async () => {
    const shown = await render();
    expect(payments.get).toHaveBeenCalledWith('a', 'p1');
    expect(fixture.nativeElement.querySelector('h1').textContent).toContain('FT-1042');
    for (const value of ['1 250,50 MZN', 'Pago', 'M-Pesa', '*********567', 'REF-1', 'p1']) {
      expect(shown).toContain(value);
    }
    // The customer paid, but the merchant may not have the money yet.
    expect(shown).toContain('não significa que já recebeu');
  });

  it.each(PAYMENT_STATUSES)('warns against charging again only while open: %s', async (status) => {
    const shown = await render({ status });
    expect(shown.includes(WARNING)).toBe(OPEN_STATUSES.includes(status));
  });

  it.each([
    ['INSUFFICIENT_FUNDS', 'saldo suficiente'],
    ['SOMETHING_NEW', 'Motivo indicado: SOMETHING_NEW.'],
    ['constructor', 'Motivo indicado: constructor.'],
  ])('explains the failure %s', async (failureReason, expected) => {
    expect(await render({ status: 'FAILED', failureReason })).toContain(expected);
  });

  it('follows a payment to its final status', async () => {
    expect(await render({ status: 'PROCESSING' })).toContain(WARNING);
    payments.get.mockReturnValue(of(DETAILS));
    button('Atualizar').click();
    await fixture.whenStable();
    expect(text()).not.toContain(WARNING);
  });

  it('never shows the payment of one merchant under another', async () => {
    await render();
    payments.get.mockReturnValue(throwError(() => new ApiError('not-found')));
    TestBed.inject(SessionStore).chooseMerchant('b');
    await fixture.whenStable();
    expect(payments.get).toHaveBeenLastCalledWith('b', 'p1');
    expect(text()).not.toContain('FT-1042');
    expect(text()).toContain('Não encontrámos');
    expect(fixture.nativeElement.querySelector('ds-card a').getAttribute('href')).toBe(
      '/transactions',
    );
  });

  const button = (name: string) =>
    Array.from<HTMLButtonElement>(fixture.nativeElement.querySelectorAll('button')).find(
      (candidate) => candidate.textContent?.trim() === name,
    ) as HTMLButtonElement;
  async function type(selector: string, value: string): Promise<void> {
    const control = fixture.nativeElement.querySelector(`#refund ${selector}`);
    control.value = value;
    control.dispatchEvent(new Event('input'));
    await fixture.whenStable();
  }

  it('says what caused each change', async () => {
    expect(await render()).toContain('Aviso do operador');
  });

  it('refunds at most what is left, in exact centavos', async () => {
    expect(await render()).toContain('Artigo esgotado');
    button('Reembolsar').click();
    await fixture.whenStable();
    expect(fixture.nativeElement.querySelector('#refund input').value).toBe('1000.00');
    await type('textarea', 'Devolução');
    await type('input', '1000,01');
    button('Reembolsar cliente').click();
    await fixture.whenStable();
    expect(payments.refund).not.toHaveBeenCalled();

    await type('input', '999,99');
    button('Reembolsar cliente').click();
    await fixture.whenStable();
    expect(payments.refund).toHaveBeenCalledWith(
      'a',
      'p1',
      { amount: 99_999, reason: 'Devolução' },
      expect.stringMatching(/^[0-9a-f-]{36}$/),
    );
  });

  it('repeats a refund that got no answer with the same key', async () => {
    await render();
    button('Reembolsar').click();
    await fixture.whenStable();
    await type('textarea', 'Devolução');
    payments.refund.mockReturnValue(throwError(() => new ApiError('unavailable')));
    button('Reembolsar cliente').click();
    await fixture.whenStable();
    button('Reembolsar cliente').click();
    await fixture.whenStable();
    const [first, second] = payments.refund.mock.calls;
    expect(second[3]).toBe(first[3]);
  });

  it('offers cancellation only while the payment is open, and asks first', async () => {
    await render();
    expect(button('Cancelar pagamento')).toBeUndefined();
    await render({ status: 'PROCESSING' });
    button('Cancelar pagamento').click();
    await fixture.whenStable();
    expect(payments.cancel).not.toHaveBeenCalled();
    button('Pedir cancelamento').click();
    await fixture.whenStable();
    expect(payments.cancel).toHaveBeenCalledWith('a', 'p1');
  });

  it('offers no change to someone who may only read', async () => {
    const permissions = ['payments:read', 'refunds:read'];
    TestBed.inject(AuthenticationGateway).signIn = () =>
      of({ ...SESSION, merchants: [{ ...SESSION.merchants[0], permissions }] });
    await TestBed.inject(SessionStore).signIn({ email: '', password: '' });
    await render();
    expect(button('Reembolsar')).toBeUndefined();
    await render({ status: 'PROCESSING' });
    expect(button('Cancelar pagamento')).toBeUndefined();
  });
});
