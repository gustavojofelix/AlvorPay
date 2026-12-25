import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { throwError } from 'rxjs';
import { ApplicationStore } from '@alvorpay/applications';
import { openPage } from '@alvorpay/applications/testing';
import { ApiError } from '@alvorpay/shared/models';
import { Clock } from '@alvorpay/shared/services';
import { provideDemoWebhooks } from './demo/provide-demo-webhooks';
import { WEBHOOK_ROUTES } from './webhooks.routes';
import { WebhooksGateway } from './webhooks-gateway';

const NOON = new Date('2026-03-18T10:00:00Z');

describe('webhooks', () => {
  const open = (url: string) =>
    openPage(WEBHOOK_ROUTES, url, [
      provideDemoWebhooks({ delay: 0 }),
      { provide: Clock, useValue: { now: () => NOON, today: () => '2026-03-18' } },
    ]);
  const url = () => TestBed.inject(Router).url;

  it('refuses a wrong address, then registers one and shows the secret once', async () => {
    const view = await open('/webhooks');
    TestBed.inject(ApplicationStore).choose('a2');
    await view.settle();
    expect(view.text()).toContain('ainda não recebe webhooks');

    await view.type('Endereço do seu servidor', 'http://loja.example');
    await view.click('Registar endereço');
    expect(view.text()).toContain('Use um endereço https');
    expect(view.text()).not.toContain('whsec_');

    await view.type('Endereço do seu servidor', ' https://loja.example/eventos ');
    await view.click('Registar endereço');
    expect(view.text()).toContain('whsec_DEMO-');
    expect(view.text()).toContain('https://loja.example/eventos');
    await view.click('Já guardei o valor');
    expect(view.text()).not.toContain('whsec_');
  });

  it('replaces a secret without ever leaving the application without one', async () => {
    const view = await open('/webhooks');
    expect(view.button('Revogar segredo 1')).toBeUndefined();
    await view.click('Criar segundo segredo');
    await view.click('Já guardei o valor');
    expect(view.button('Criar segundo segredo')).toBeUndefined();
    expect(view.text()).toContain('Os dois segredos assinam');

    await view.click('Revogar segredo 1');
    (view.page.querySelector('dialog[open] button.danger') as HTMLElement).click();
    await view.settle();
    expect(view.button('Revogar segredo 1')).toBeUndefined();
    expect(view.button('Criar segundo segredo')).toBeDefined();
  });

  it('forgets a new secret when another application is chosen', async () => {
    const view = await open('/webhooks');
    await view.click('Criar segundo segredo');
    expect(view.text()).toContain('whsec_');
    TestBed.inject(ApplicationStore).choose('a2');
    await view.settle();
    expect(view.text()).not.toContain('whsec_');
  });

  it('removes the address only after a confirmation, and cancels what was waiting', async () => {
    const view = await open('/webhooks');
    expect(view.text()).toContain('A tentar');
    await view.click('Remover endereço');
    expect(view.text()).not.toContain('ainda não recebe webhooks');
    (view.page.querySelector('dialog[open] button.danger') as HTMLElement).click();
    await view.settle();
    expect(view.text()).toContain('ainda não recebe webhooks');
    expect(view.page.querySelector('tbody')?.textContent).toContain('Cancelada');
  });

  it('filters and pages through the history, and starts again for another application', async () => {
    const view = await open('/webhooks');
    await view.click('Página seguinte');
    expect(url()).toMatch(/^\/webhooks\?cursor=/);
    expect(view.text()).toContain('Página 2 · 10 eventos');

    const filter = view.page.querySelector('wh-deliveries select') as HTMLSelectElement;
    filter.value = 'DEAD';
    filter.dispatchEvent(new Event('change'));
    await view.settle();
    expect(url()).toBe('/webhooks?status=DEAD');
    expect(view.page.querySelectorAll('tbody tr')).toHaveLength(2);

    TestBed.inject(ApplicationStore).choose('a2');
    await view.settle();
    expect(url()).toBe('/webhooks');
    expect(view.text()).toContain('Nenhum evento');
  });

  it('shows every attempt of a delivery that was given up, and sends it again', async () => {
    const view = await open('/webhooks?status=DEAD');
    await TestBed.inject(Router).navigateByUrl(
      view.page.querySelector('tbody a')?.getAttribute('href') ?? '',
    );
    await view.settle();
    const page = () => document.querySelector('wh-delivery-page') as HTMLElement;
    expect(page().querySelectorAll('.attempt')).toHaveLength(10);
    expect(page().textContent).toContain('deixou de tentar depois de dez falhas');
    expect(page().textContent).toContain('não respondeu em dez segundos');
    expect(page().textContent).toContain('"apiVersion": "v1"');

    const again = Array.from(page().querySelectorAll('button')).find((button) =>
      button.textContent?.includes('Enviar novamente'),
    );
    again?.click();
    await view.settle();
    expect(page().querySelectorAll('.attempt')).toHaveLength(11);
    expect(page().textContent).toContain('O seu servidor aceitou este evento');
    expect(page().textContent).not.toContain('Enviar novamente');
  });

  it('always has the next attempt of a waiting delivery ahead', async () => {
    const view = await open('/webhooks');
    const gateway = TestBed.inject(WebhooksGateway);
    const id = view.page.querySelector('tbody a')?.getAttribute('href')?.split('/').at(-1) ?? '';
    gateway.delivery('a1', id).subscribe(({ status, nextAttemptAt, attempts }) => {
      expect(status).toBe('PENDING');
      expect(Date.parse(nextAttemptAt ?? '')).toBeGreaterThan(NOON.getTime());
      expect(Date.parse(attempts.at(-1)?.startedAt ?? '')).toBeLessThanOrEqual(NOON.getTime());
    });
    expect.assertions(3);
  });

  it('says so when an action fails, and stays usable', async () => {
    const view = await open('/webhooks');
    vi.spyOn(TestBed.inject(WebhooksGateway), 'addSecret').mockReturnValue(
      throwError(() => new ApiError('conflict')),
    );
    await view.click('Criar segundo segredo');
    expect(view.page.querySelector('[role=alert]')?.textContent).toContain('foram alterados');
    expect(view.button('Criar segundo segredo')?.classList).not.toContain('loading');
  });
});
