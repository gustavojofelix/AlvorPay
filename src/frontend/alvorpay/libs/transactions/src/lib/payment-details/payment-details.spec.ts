import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { AuthenticationGateway, SessionStore } from '@alvorpay/authentication';
import { OPEN_STATUSES, PAYMENT_STATUSES, Payment, PaymentsGateway } from '@alvorpay/payments';
import { ApiError } from '@alvorpay/shared/models';
import { PAYMENT, SESSION } from '../testing';
import { PaymentDetailsPage } from './payment-details';

const WARNING = 'Não volte a cobrar';

describe('PaymentDetailsPage', () => {
  const payments = { list: vi.fn(), get: vi.fn() };
  let fixture: ComponentFixture<PaymentDetailsPage>;

  beforeEach(async () => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: PaymentsGateway, useValue: payments },
        { provide: AuthenticationGateway, useValue: { signIn: () => of(SESSION) } },
      ],
    });
    await TestBed.inject(SessionStore).signIn({ email: '', password: '' });
  });

  async function render(change: Partial<Payment> = {}): Promise<string> {
    payments.get.mockReset().mockReturnValue(of({ ...PAYMENT, ...change }));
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
    payments.get.mockReturnValue(of(PAYMENT));
    fixture.nativeElement.querySelector('ds-page-header button').click();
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
});
