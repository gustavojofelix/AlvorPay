import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import {
  FindingTotal,
  ProvidersGateway,
  ReconciliationBatch,
  ReconciliationGateway,
  ReconciliationItem,
} from '@alvorpay/administration';
import { openPage } from '@alvorpay/applications/testing';
import { Permission } from '@alvorpay/authentication';
import { ApiError } from '@alvorpay/shared/models';
import { OPERATIONS_ROUTES } from './operations.routes';
import { signedInStaff } from './testing';

const BATCH: ReconciliationBatch = {
  id: 'b1',
  provider: 'MOCK',
  day: '2026-03-17',
  isSimulated: true,
  status: 'COMPLETED',
  failureReason: null,
  entries: 10,
  matched: 9,
  discrepancies: 1,
  createdAt: '2026-03-18T01:00:00Z',
  finishedAt: '2026-03-18T01:01:00Z',
};
const TOTAL: FindingTotal = {
  kind: 'COLLECTION',
  finding: 'AMOUNT_MISMATCH',
  count: 1,
  open: 1,
  expected: { amount: 10_005, currency: 'MZN' },
  reported: { amount: 10_000, currency: 'MZN' },
};
const ITEM: ReconciliationItem = {
  id: 'i1',
  batchId: 'b1',
  kind: 'COLLECTION',
  finding: 'AMOUNT_MISMATCH',
  reference: 'REF-1',
  merchantId: 'm1',
  paymentId: 'p1',
  refundId: null,
  expected: TOTAL.expected,
  expectedStatus: 'SUCCEEDED',
  reported: TOTAL.reported,
  isOpen: true,
  resolvedAt: null,
  resolvedBy: null,
  resolution: null,
};
const READER: readonly Permission[] = ['platform:reconciliation:read'];

describe('reconciliation pages', () => {
  const gateway = {
    batches: vi.fn(),
    batch: vi.fn(),
    requestBatch: vi.fn(),
    items: vi.fn(),
    resolveItem: vi.fn(),
    report: vi.fn(),
  };
  const providers = { providers: vi.fn() };
  const open = (url: string, permissions?: readonly Permission[]) =>
    openPage(OPERATIONS_ROUTES, url, [
      signedInStaff(permissions),
      { provide: ReconciliationGateway, useValue: gateway },
      { provide: ProvidersGateway, useValue: providers },
    ]);
  /** A date picker takes the value once the browser reports a change. */
  const chooseDay = async (
    opened: Awaited<ReturnType<typeof open>>,
    label: string,
    day: string,
  ) => {
    await opened.type(label, day);
    opened.page
      .querySelectorAll('input[type=date]')
      .forEach((control) => control.dispatchEvent(new Event('change')));
    await opened.settle();
  };
  const submit = async ({ page, settle }: Awaited<ReturnType<typeof open>>) => {
    page
      .querySelector('dialog[open] form')
      ?.dispatchEvent(new Event('submit', { cancelable: true }));
    await settle();
  };

  beforeEach(() => {
    gateway.batches.mockReset().mockReturnValue(of({ items: [BATCH], nextCursor: null }));
    gateway.batch.mockReset().mockReturnValue(of({ batch: BATCH, totals: [TOTAL] }));
    gateway.requestBatch.mockReset().mockReturnValue(of(BATCH));
    gateway.items.mockReset().mockReturnValue(of({ items: [ITEM], nextCursor: null }));
    gateway.resolveItem.mockReset().mockReturnValue(of(undefined));
    gateway.report
      .mockReset()
      .mockReturnValue(of({ containsSimulatedMoney: true, batches: [BATCH], totals: [TOTAL] }));
    providers.providers.mockReset().mockReturnValue(
      of([
        { code: 'MOCK', name: 'Mock', isConfigured: true, capabilities: { statements: true } },
        { code: 'MPESA', name: 'M-Pesa', isConfigured: false, capabilities: null },
      ]),
    );
  });

  it('lists the days, and says when they are simulated', async () => {
    const { text } = await open('/reconciliation?status=COMPLETED&provider=MOCK');
    expect(gateway.batches).toHaveBeenCalledWith({
      status: 'COMPLETED',
      provider: 'MOCK',
      limit: 20,
    });
    expect(text()).toContain('Nenhum dinheiro real foi comparado');
  });

  it('requests a day only from a provider with statements', async () => {
    const opened = await open('/reconciliation');
    await opened.click('Comparar um dia');
    const options = Array.from(opened.page.querySelectorAll('dialog[open] option'));
    expect(options.map((option) => option.textContent?.trim())).not.toContain('M-Pesa');
    await submit(opened);
    expect(gateway.requestBatch).not.toHaveBeenCalled();

    const select = opened.page.querySelector<HTMLSelectElement>('dialog[open] select');
    if (select) {
      select.value = 'MOCK';
      select.dispatchEvent(new Event('change'));
    }
    await chooseDay(opened, 'Dia', '2026-03-10');
    await submit(opened);
    expect(gateway.requestBatch).toHaveBeenCalledWith('MOCK', '2026-03-10');
    expect(gateway.batches).toHaveBeenCalledTimes(2);
  });

  it('lets a reader neither request nor resolve', async () => {
    const list = await open('/reconciliation', READER);
    expect(list.button('Comparar um dia')).toBeUndefined();
    expect(providers.providers).not.toHaveBeenCalled();
    TestBed.resetTestingModule();
    const items = await open('/reconciliation/items', READER);
    expect(items.text()).toContain('Por resolver');
    expect(items.button('Resolver REF-1')).toBeUndefined();
    expect(items.link('REF-1')).toBeUndefined();
  });

  it('shows the totals of a day, and why it failed', async () => {
    const { text } = await open('/reconciliation/b1');
    expect(text()).toContain('Valor diferente');
    expect(text()).toContain('100,05 MZN');
    TestBed.resetTestingModule();
    gateway.batch.mockReturnValue(
      of({
        batch: { ...BATCH, status: 'FAILED', failureReason: 'STATEMENT_UNAVAILABLE' },
        totals: [],
      }),
    );
    expect((await open('/reconciliation/b1')).text()).toContain('não forneceu o extrato');
  });

  it('shows open discrepancies first, and every line when asked', async () => {
    await open('/reconciliation/items');
    expect(gateway.items).toHaveBeenCalledWith({ openOnly: true, limit: 20 });
    TestBed.resetTestingModule();
    await open('/reconciliation/items?show=all&batch=b1&finding=DUPLICATE');
    expect(gateway.items).toHaveBeenLastCalledWith({
      openOnly: false,
      batch: 'b1',
      finding: 'DUPLICATE',
      limit: 20,
    });
  });

  it('resolves a discrepancy with an explanation, and shows a refusal', async () => {
    gateway.resolveItem.mockReturnValueOnce(throwError(() => new ApiError('conflict')));
    const opened = await open('/reconciliation/items');
    await opened.click('Resolver REF-1');
    expect(opened.text()).toContain('Não altera o pagamento');
    await submit(opened);
    expect(gateway.resolveItem).not.toHaveBeenCalled();
    await opened.type('Explicação', ' Taxa do operador ');
    await submit(opened);
    expect(gateway.resolveItem).toHaveBeenCalledWith('i1', 'Taxa do operador');
    expect(opened.text()).toContain('Os dados foram alterados entretanto');
    await submit(opened);
    expect(opened.page.querySelector('dialog[open]')).toBeNull();
    expect(TestBed.inject(Router).url).toBe('/reconciliation/items');
  });

  it('reports on a period, and asks for nothing when it is too long', async () => {
    const opened = await open('/reconciliation/report');
    const { text } = opened;
    expect(text()).toContain('Nenhum dinheiro real foi comparado');
    expect(gateway.report).toHaveBeenCalledTimes(1);
    await chooseDay(opened, 'Desde', '2020-01-01');
    expect(text()).toContain('de até 92 dias');
    expect(gateway.report).toHaveBeenCalledTimes(1);
  });
});
