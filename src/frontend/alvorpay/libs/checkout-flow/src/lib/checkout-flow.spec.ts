import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { Observable, Subject, of, throwError } from 'rxjs';
import { ApiError } from '@alvorpay/shared/models';
import { APP_CONFIG, Clock } from '@alvorpay/shared/services';
import { CheckoutGateway } from './checkout-gateway';
import { CHECKOUT_ROUTES } from './checkout-routes';
import { CheckoutPayment, CheckoutSession } from './checkout-session';
import { STATUS_CHECK_PACE } from './status-check-pace';

const SESSION: CheckoutSession = {
  id: 's1',
  merchantName: 'Loja',
  merchantReference: 'ORDER-1',
  description: null,
  amount: { amount: 125_000, currency: 'MZN' },
  methods: ['MPESA', 'EMOLA'],
  acceptsPayment: true,
  returnUrl: 'https://loja.example/fim',
  cancelUrl: 'https://loja.example/cancelar',
  expiresAt: '2026-03-18T10:00:00Z',
  payment: null,
};

function withPayment(payment: Partial<CheckoutPayment>, acceptsPayment = false): CheckoutSession {
  return {
    ...SESSION,
    acceptsPayment,
    payment: {
      id: 'p1',
      method: 'MPESA',
      status: 'PENDING',
      failureReason: null,
      updatedAt: '2026-12-25T10:00:00Z',
      ...payment,
    },
  };
}

describe('checkout', () => {
  const session = vi.fn<CheckoutGateway['session']>();
  const pay = vi.fn<CheckoutGateway['pay']>();
  let now: number;

  beforeEach(() => {
    localStorage.clear();
    session.mockReset().mockReturnValue(of(SESSION));
    pay.mockReset();
    now = Date.parse('2026-12-25T10:00:00Z');
  });

  async function open(url = '/checkout/s1') {
    TestBed.configureTestingModule({
      providers: [
        provideRouter(CHECKOUT_ROUTES),
        { provide: CheckoutGateway, useValue: { session, pay } },
        { provide: STATUS_CHECK_PACE, useValue: () => 5 },
        { provide: Clock, useValue: { now: () => new Date(now) } },
        {
          provide: APP_CONFIG,
          useValue: { environment: 'testing', apiBaseUrl: '', demonstration: false },
        },
      ],
    });
    const harness = await RouterTestingHarness.create(url);
    const page = harness.routeNativeElement as HTMLElement;
    const text = () => page.textContent?.replace(/\s+/g, ' ') ?? '';
    const button = (name: string) =>
      Array.from(page.querySelectorAll('button')).find((one) => one.textContent?.includes(name));
    return {
      page,
      text,
      button,
      url: () => TestBed.inject(Router).url,
      shows: (expected: string) => vi.waitFor(() => expect(text()).toContain(expected)),
      type(value: string) {
        const input = page.querySelector<HTMLInputElement>('input[type=tel]');
        if (!input) {
          throw new Error('There is no phone field.');
        }
        input.value = value;
        input.dispatchEvent(new Event('input'));
      },
      submit: () => page.querySelector('form')?.dispatchEvent(new Event('submit')),
    };
  }

  describe('the address', () => {
    it.each([
      ['/checkout/s1/success', SESSION, '/checkout/s1', 'Como quer pagar?'],
      ['/checkout/s1/success', withPayment({}), '/checkout/s1/pending', 'A enviar o seu pedido'],
      [
        '/checkout/s1/success',
        withPayment({ status: 'FAILED' }, true),
        '/checkout/s1/failed',
        'O pagamento não foi concluído',
      ],
      [
        '/checkout/s1',
        withPayment({ status: 'SUCCEEDED' }),
        '/checkout/s1/success',
        'Pagamento concluído',
      ],
    ])('%s never decides the result', async (address, answer, corrected, heading) => {
      session.mockReturnValue(of(answer));
      const { page, url } = await open(address);
      await vi.waitFor(() => expect(url()).toBe(corrected));
      await vi.waitFor(() => expect(page.querySelector('h1')?.textContent).toBe(heading));
    });
  });

  describe('paying', () => {
    it('offers only the methods of the session', async () => {
      session.mockReturnValue(of({ ...SESSION, methods: ['EMOLA'] }));
      const { page, text } = await open();
      expect(page.querySelectorAll('input[type=radio]')).toHaveLength(1);
      expect(text()).toContain('e-Mola');
      expect(text()).not.toContain('M-Pesa');
    });

    it('says when there is no method', async () => {
      session.mockReturnValue(of({ ...SESSION, methods: [] }));
      const { page, text } = await open();
      expect(text()).toContain('não tem nenhum meio de pagamento');
      expect(page.querySelector('form')).toBeNull();
    });

    it('never asks for the details of a card', async () => {
      session.mockReturnValue(of({ ...SESSION, methods: ['VISA'] }));
      const { page, text, submit } = await open();
      expect(text()).toContain('ainda não está disponível');
      expect(page.querySelectorAll('input:not([type=radio])')).toHaveLength(0);
      submit();
      expect(pay).not.toHaveBeenCalled();
    });

    it('refuses a wrong number', async () => {
      const { type, submit, shows } = await open();
      type('21 123 456');
      submit();
      await shows('Escreva um número de telemóvel moçambicano');
      expect(pay).not.toHaveBeenCalled();
    });

    it('sends the number as the API expects it, once', async () => {
      const answer = new Subject<CheckoutSession>();
      pay.mockReturnValue(answer);
      const { type, submit, shows, url } = await open();
      type('84 123 4567');
      submit();
      submit();
      expect(pay).toHaveBeenCalledTimes(1);
      expect(pay).toHaveBeenCalledWith(
        's1',
        { method: 'MPESA', customerPhoneNumber: '258841234567' },
        expect.stringMatching(/^[\x21-\x7e]{1,100}$/),
      );
      session.mockReturnValue(of(withPayment({})));
      answer.next(withPayment({}));
      answer.complete();
      await shows('A enviar o seu pedido');
      expect(url()).toBe('/checkout/s1/pending');
    });

    it('repeats an unanswered request with the same key, and other details with a new one', async () => {
      pay.mockReturnValue(throwError(() => new ApiError('offline')));
      const { type, submit, shows, button } = await open();
      const attempt = async (number: string, calls: number) => {
        type(number);
        submit();
        await vi.waitFor(() => expect(pay).toHaveBeenCalledTimes(calls));
        await vi.waitFor(() => expect(button('Pagar')?.ariaBusy ?? null).toBeNull());
        await shows('Não recebemos resposta');
      };
      await attempt('841234567', 1);
      await attempt('+258 841234567', 2);
      await attempt('851234567', 3);
      const [first, second, third] = pay.mock.calls.map(([, , key]) => key);
      expect(second).toBe(first);
      expect(third).not.toBe(first);
    });

    it('finds the payment when only its answer was lost', async () => {
      const { type, submit, shows, text } = await open();
      pay.mockImplementation(() => {
        session.mockReturnValue(of(withPayment({ status: 'PROCESSING' })));
        return throwError(() => new ApiError('offline'));
      });
      type('841234567');
      submit();
      await shows('À espera da confirmação');
      expect(text()).not.toContain('Não recebemos resposta');
    });

    it.each([
      [new ApiError('invalid', 'PAYMENT_METHOD_NOT_ENABLED'), 'Este meio de pagamento não está'],
      [new ApiError('forbidden', 'MERCHANT_SUSPENDED'), 'Contacte o comerciante'],
    ])('explains a refusal', async (error, message) => {
      pay.mockReturnValue(throwError(() => error));
      const { type, submit, shows } = await open();
      type('841234567');
      submit();
      await shows(message);
    });
  });

  describe('waiting', () => {
    it('asks until there is a result', async () => {
      session
        .mockReturnValueOnce(of(withPayment({})))
        .mockReturnValueOnce(of(withPayment({ status: 'PROCESSING' })))
        .mockReturnValue(of(withPayment({ status: 'SUCCEEDED' })));
      const { shows, url, text } = await open();
      await shows('foi confirmado');
      expect(text()).toContain('Pagamento concluído');
      expect(url()).toBe('/checkout/s1/success');
      const calls = session.mock.calls.length;
      await new Promise((resolve) => setTimeout(resolve, 40));
      expect(session).toHaveBeenCalledTimes(calls);
    });

    it('keeps the state and goes on when the connection drops', async () => {
      const answers: Observable<CheckoutSession>[] = [of(withPayment({ status: 'PROCESSING' }))];
      session.mockImplementation(
        () => answers.shift() ?? throwError(() => new ApiError('offline')),
      );
      const { shows, text } = await open();
      await shows('Continuamos a tentar');
      expect(text()).toContain('À espera da confirmação');
      session.mockReturnValue(of(withPayment({ status: 'SUCCEEDED' })));
      await shows('Pagamento concluído');
    });

    it('never offers to pay again, even after a long time', async () => {
      session.mockReturnValue(of(withPayment({ status: 'PROCESSING' })));
      const { shows, page } = await open();
      await shows('À espera da confirmação');
      now += 120_000;
      await shows('Está a demorar mais do que o habitual');
      await shows('não pague outra vez');
      expect(page.querySelector('ds-radio-group, form, [type=submit]')).toBeNull();
    });
  });

  describe('a failure', () => {
    it.each([
      [{ status: 'FAILED', failureReason: 'INSUFFICIENT_FUNDS' }, 'O saldo não é suficiente'],
      [{ status: 'FAILED', failureReason: 'SOMETHING_NEW' }, 'não indicou o motivo'],
      [{ status: 'EXPIRED' }, 'não foi confirmado a tempo'],
      [{ status: 'CANCELLED' }, 'foi cancelado'],
    ] as const)('gives the reason of %o', async (payment, reason) => {
      session.mockReturnValue(of(withPayment(payment)));
      const { shows, button } = await open();
      await shows(reason);
      expect(button('Tentar novamente')).toBeUndefined();
    });

    it('can be tried again, with a new key', async () => {
      session.mockReturnValue(of(withPayment({ status: 'FAILED' }, true)));
      pay.mockReturnValue(of(withPayment({ id: 'p2', status: 'FAILED' }, true)));
      const { shows, button, type, submit, url } = await open();
      await shows('O pagamento não foi concluído');
      for (const calls of [1, 2]) {
        button('Tentar novamente')?.click();
        await shows('Como quer pagar?');
        type('841234567');
        submit();
        await vi.waitFor(() => expect(pay).toHaveBeenCalledTimes(calls));
        if (calls === 1) {
          await shows('O pagamento não foi concluído');
          expect(url()).toBe('/checkout/s1/failed');
          pay.mockReturnValue(of(withPayment({ id: 'p3', status: 'FAILED' }, true)));
        }
      }
      expect(pay.mock.calls[0][2]).not.toBe(pay.mock.calls[1][2]);
    });
  });

  describe('the session', () => {
    it('can be closed', async () => {
      session.mockReturnValue(of({ ...SESSION, acceptsPayment: false }));
      const { page, text } = await open();
      expect(text()).toContain('já não está disponível');
      expect(page.querySelector('form')).toBeNull();
    });

    it.each([
      ['not-found', 'Não encontrámos'],
      ['not-integrated', 'ainda não está ligada'],
    ] as const)('explains %s', async (kind, message) => {
      session.mockReturnValue(throwError(() => new ApiError(kind)));
      const { text } = await open();
      expect(text()).toContain(message);
    });

    it('can be loaded again after a lost connection', async () => {
      session.mockReturnValueOnce(throwError(() => new ApiError('offline')));
      const { button, shows } = await open();
      button('Tentar novamente')?.click();
      await shows('Como quer pagar?');
    });

    it.each([
      ['https://loja.example/fim', 1],
      ['http://loja.example/', 0],
      ['javascript:alert(1)', 0],
      ['/relative', 0],
      [null, 0],
    ])('links back to %s: %i', async (address, links) => {
      session.mockReturnValue(of({ ...SESSION, returnUrl: address, cancelUrl: address }));
      const { page } = await open();
      expect(page.querySelectorAll('.return')).toHaveLength(links);
    });

    it('leaves by the cancel address until a payment may succeed', async () => {
      const unpaid = await open();
      expect(unpaid.page.querySelector('.return')?.getAttribute('href')).toBe(SESSION.cancelUrl);
      expect(unpaid.text()).toContain('Pague até');
      TestBed.resetTestingModule();
      session.mockReturnValue(of(withPayment({ status: 'SUCCEEDED' })));
      const paid = await open('/checkout/s1/success');
      await paid.shows('Pagamento concluído');
      expect(paid.page.querySelector('.return')?.getAttribute('href')).toBe(SESSION.returnUrl);
      expect(paid.text()).not.toContain('Pague até');
    });
  });
});
