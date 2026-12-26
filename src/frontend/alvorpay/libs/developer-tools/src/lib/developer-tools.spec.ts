import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { ApplicationStore } from '@alvorpay/applications';
import { openPage } from '@alvorpay/applications/testing';
import { Clock } from '@alvorpay/shared/services';
import { API_KEY_ROUTES, SANDBOX_ROUTES } from './developer-tools.routes';
import { provideDemoDeveloperTools } from './demo/provide-demo-developer-tools';
import { RequestLogsGateway } from './request-logs-gateway';
import { UnavailableRequestLogs } from './unavailable-request-logs';

describe('developer tools', () => {
  let now: number;
  beforeEach(() => (now = Date.parse('2026-03-18T10:00:00Z')));

  const open = (url: string, providers = provideDemoDeveloperTools({ delay: 0 })) =>
    openPage([...API_KEY_ROUTES, ...SANDBOX_ROUTES], url, [
      providers,
      { provide: Clock, useValue: { now: () => new Date(now), today: () => '2026-03-18' } },
    ]);
  const url = () => TestBed.inject(Router).url;

  describe('API keys', () => {
    it('shows a new key once, and allows two active ones', async () => {
      const view = await open('/api-keys');
      expect(view.page.querySelectorAll('tbody tr')).toHaveLength(2);
      await view.click('Criar chave');
      await view.click('Criar com estas permissões');
      expect(view.text()).toMatch(/alvp_sandbox_de00\d{12}_DEMO-/);
      await view.click('Já guardei o valor');
      expect(view.text()).not.toContain('alvp_sandbox_');
      expect(view.page.querySelector('ds-page-header button')).toBeNull();
      expect(view.text()).toContain('Já existem duas chaves ativas');
    });

    it('revokes a key only after a confirmation', async () => {
      const view = await open('/api-keys');
      await view.click('Revogar a chave de00aa0000000002');
      expect(view.text()).toContain('A chave de00aa0000000002 deixa de funcionar');
      expect(view.page.querySelectorAll('ds-badge.success')).toHaveLength(1);
      (view.page.querySelector('dialog[open] button.danger') as HTMLElement).click();
      await view.settle();
      expect(view.page.querySelectorAll('ds-badge.success')).toHaveLength(0);
    });

    it('forgets a new key when another application is chosen', async () => {
      const view = await open('/api-keys');
      await view.click('Criar chave');
      await view.click('Criar com estas permissões');
      TestBed.inject(ApplicationStore).choose('a2');
      await view.settle();
      expect(view.text()).not.toContain('alvp_sandbox_');
      expect(view.text()).toContain('ainda não tem chaves');
    });

    it('replaces a key, and leaves the old one working', async () => {
      const view = await open('/api-keys');
      await view.click('Substituir a chave');
      await view.click('Criar chave nova');
      expect(view.text()).toContain('alvp_sandbox_');
      expect(view.page.querySelectorAll('ds-badge.success')).toHaveLength(2);
    });
  });

  describe('sandbox', () => {
    it('creates a payment, and a repeated request creates no second one', async () => {
      const view = await open('/sandbox');
      TestBed.inject(ApplicationStore).choose('a2');
      await view.settle();
      expect(view.text()).toContain('O cliente paga 150,00 MZN');
      await view.click('Enviar pedido');
      expect(view.text()).toContain('HTTP 201');
      expect(view.text()).toContain('"status": "PENDING"');
      expect(view.text()).toContain('Authorization: Bearer ***');
      expect(view.page.querySelector('dt-exchange')?.textContent).not.toContain('258841234000');
      const payment = view.link('Acompanhar este pagamento')?.getAttribute('href');

      await view.click('Enviar pedido');
      expect(view.text()).toContain('Idempotency-Replayed: true');
      expect(view.link('Acompanhar este pagamento')?.getAttribute('href')).toBe(payment);

      await view.type('Referência', 'ORDER-2');
      await view.click('Enviar pedido');
      expect(view.text()).toContain('IDEMPOTENCY_KEY_REUSED');
      await view.click('Gerar nova chave');
      await view.click('Enviar pedido');
      expect(view.link('Acompanhar este pagamento')?.getAttribute('href')).not.toBe(payment);
    });

    it('sends wrong values, so that the errors of the API can be seen', async () => {
      const view = await open('/sandbox');
      await view.type('Valor em centavos', '0');
      await view.type('Telefone do cliente', '841234567');
      await view.click('Enviar pedido');
      expect(view.text()).toContain('HTTP 400');
      expect(view.text()).toContain('Must be greater than zero.');
      expect(view.text()).toContain('Must be a Mozambican mobile number');
      await view.type('Valor em centavos', '150');
      await view.type('Telefone do cliente', '258841234000');
      await view.type('Método', 'VISA');
      await view.click('Enviar pedido');
      expect(view.text()).toContain('PAYMENT_METHOD_NOT_AVAILABLE');
    });

    it('sends nothing for an amount that is not a whole number', async () => {
      const view = await open('/sandbox');
      await view.type('Valor em centavos', '150,50');
      await view.click('Enviar pedido');
      expect(view.text()).toContain('Escreva um número inteiro de centavos');
      expect(view.text()).toContain('Ainda não enviou nenhum pedido');
    });

    it('follows a payment to the simulated result, and logs the requests', async () => {
      const view = await open('/sandbox');
      await view.type('Resultado simulado', 'insufficientFunds');
      await view.click('Enviar pedido');
      const address = view.link('Acompanhar este pagamento')?.getAttribute('href') ?? '';
      now += 60_000;
      await TestBed.inject(Router).navigateByUrl(address);
      await view.settle();
      const payment = document.querySelector('dt-sandbox-payment-page');
      expect(payment?.textContent).toContain('"failureReason": "INSUFFICIENT_FUNDS"');
      expect(payment?.querySelector('pay-status-badge')?.textContent).toContain('Falhado');

      await TestBed.inject(Router).navigateByUrl('/logs');
      await view.settle();
      const rows = document.querySelectorAll('dt-logs-page tbody a');
      expect(rows[0].textContent).toContain(`GET /api/v1/payments/${address.split('/').at(-1)}`);
      expect(rows[1].textContent).toContain('POST /api/v1/payments');
    });

    it('does not show a payment of another application', async () => {
      const view = await open('/sandbox/transactions');
      const address = view.page.querySelector('tbody a')?.getAttribute('href') ?? '';
      TestBed.inject(ApplicationStore).choose('a2');
      await TestBed.inject(Router).navigateByUrl(address);
      await view.settle();
      const page = document.querySelector('dt-sandbox-payment-page');
      expect(page?.textContent).toContain('PAYMENT_NOT_FOUND');
      expect(page?.querySelector('select')).not.toBeNull();
    });
  });

  it('shows only errors in the log, and keeps the choice in the address', async () => {
    const view = await open('/logs');
    expect(view.text()).toContain('Página 1 · 20 pedidos');
    await view.click('Página seguinte');
    expect(url()).toMatch(/^\/logs\?cursor=/);
    const filter = view.page.querySelector('.filter select') as HTMLSelectElement;
    filter.value = 'true';
    filter.dispatchEvent(new Event('change'));
    await view.settle();
    expect(url()).toBe('/logs?errors=true');
    const statuses = Array.from(view.page.querySelectorAll('tbody ds-badge'), (badge) =>
      Number(badge.textContent),
    );
    expect(statuses.length).toBeGreaterThan(0);
    expect(statuses.every((status) => status >= 400)).toBe(true);
  });

  it('says so where the backend keeps no log', async () => {
    const view = await open('/logs', [
      ...provideDemoDeveloperTools({ delay: 0 }),
      { provide: RequestLogsGateway, useClass: UnavailableRequestLogs },
    ]);
    expect(view.text()).toContain('ainda não está ligada ao serviço');
  });

  it('opens a logged request from its address', async () => {
    const list = await open('/logs');
    const address = list.page.querySelector('tbody a')?.getAttribute('href') ?? '';
    TestBed.resetTestingModule();
    const view = await open(address);
    expect(view.text()).toContain('ID de rastreio');
    expect(view.text()).toContain('Bearer ***');
  });
});
