import { TestBed } from '@angular/core/testing';
import { Router, provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { of, throwError } from 'rxjs';
import { AuthenticationGateway, SessionStore } from '@alvorpay/authentication';
import { PaymentsGateway } from '@alvorpay/payments';
import { ApiError } from '@alvorpay/shared/models';
import { PAYMENT, SESSION } from '../testing';
import { TransactionsPage } from './transactions';

describe('TransactionsPage', () => {
  const payments = { list: vi.fn(), get: vi.fn() };
  let harness: RouterTestingHarness;

  beforeEach(async () => {
    localStorage.clear();
    // Three pages, named by their cursor.
    payments.list
      .mockReset()
      .mockImplementation(({ cursor }) =>
        of({ items: [PAYMENT], nextCursor: cursor === 'c2' ? null : cursor ? 'c2' : 'c1' }),
      );
    TestBed.configureTestingModule({
      providers: [
        provideRouter(
          [{ path: 'transactions', component: TransactionsPage }],
          withComponentInputBinding(),
        ),
        { provide: PaymentsGateway, useValue: payments },
        { provide: AuthenticationGateway, useValue: { signIn: () => of(SESSION) } },
      ],
    });
    await TestBed.inject(SessionStore).signIn({ email: '', password: '' });
  });

  async function open(url: string): Promise<void> {
    harness = await RouterTestingHarness.create(url);
    await harness.fixture.whenStable();
  }

  const page = () => harness.routeNativeElement as HTMLElement;
  const text = () => page().textContent?.replace(/\s+/g, ' ') ?? '';
  const url = () => TestBed.inject(Router).url;
  const button = (name: string) =>
    page().querySelector<HTMLButtonElement>(`button[aria-label="${name}"]`);

  async function click(element: HTMLElement | null | undefined): Promise<void> {
    element?.click();
    await harness.fixture.whenStable();
  }

  async function search(reference: string): Promise<void> {
    const input = page().querySelector('input') as HTMLInputElement;
    input.value = reference;
    input.dispatchEvent(new Event('input'));
    await click(page().querySelector<HTMLElement>('button[type=submit]'));
  }

  it('lists payments, each with a link to its details', async () => {
    await open('/transactions');
    expect(payments.list).toHaveBeenCalledWith({ merchantId: 'a', limit: 20 });
    expect(page().querySelector('td a')?.getAttribute('href')).toBe('/transactions/p1');
    expect(text()).toContain('1 250,50 MZN');
  });

  it('goes forward and back through the pages, and keeps them in the address', async () => {
    await open('/transactions');
    expect(button('Página anterior')?.disabled).toBe(true);
    await click(button('Página seguinte'));
    await click(button('Página seguinte'));
    expect(url()).toBe('/transactions?cursor=c1&cursor=c2');
    expect(payments.list).toHaveBeenLastCalledWith(expect.objectContaining({ cursor: 'c2' }));
    expect(text()).toContain('Página 3 · 1 pagamento');
    expect(button('Página seguinte')?.disabled).toBe(true);

    await click(button('Página anterior'));
    expect(url()).toBe('/transactions?cursor=c1');
    expect(payments.list).toHaveBeenLastCalledWith(expect.objectContaining({ cursor: 'c1' }));
  });

  it('searches for a reference from the first page', async () => {
    await open('/transactions?cursor=c1');
    payments.list.mockReturnValue(of({ items: [], nextCursor: null }));
    await search('  FT/10 ');
    expect(url()).toBe('/transactions?reference=FT%2F10');
    expect(payments.list).toHaveBeenLastCalledWith({
      merchantId: 'a',
      limit: 20,
      cursor: undefined,
      merchantReference: 'FT/10',
    });
    expect(text()).toContain('Nenhum pagamento com esta referência');

    await click(page().querySelector<HTMLElement>('.results a'));
    expect(url()).toBe('/transactions');
    expect(page().querySelector('input')?.value).toBe('');
  });

  it('filters by status, method and days from the address', async () => {
    await open('/transactions?status=FAILED&method=MPESA&from=2026-03-01&to=2026-03-02');
    expect(payments.list).toHaveBeenCalledWith({
      merchantId: 'a',
      limit: 20,
      status: 'FAILED',
      method: 'MPESA',
      from: '2026-03-01',
      to: '2026-03-02',
    });
  });

  it('ignores a filter that does not exist', async () => {
    await open('/transactions?status=NONSENSE');
    expect(payments.list).toHaveBeenCalledWith({ merchantId: 'a', limit: 20 });
  });

  it('starts again when another merchant is chosen', async () => {
    await open('/transactions?reference=FT-1&cursor=c1');
    TestBed.inject(SessionStore).chooseMerchant('b');
    await harness.fixture.whenStable();
    expect(url()).toBe('/transactions');
    expect(payments.list).toHaveBeenLastCalledWith({ merchantId: 'b', limit: 20 });
  });

  it('explains a failure and can try again', async () => {
    payments.list.mockReturnValue(throwError(() => new ApiError('unavailable')));
    await open('/transactions');
    expect(page().querySelector('[role=alert]')?.textContent).toContain('temporariamente');
    payments.list.mockReturnValue(of({ items: [PAYMENT], nextCursor: null }));
    await click(page().querySelector<HTMLElement>('[role=alert] button'));
    expect(text()).toContain('FT-1042');
  });
});
