import { TestBed } from '@angular/core/testing';
import { SessionStore } from '@alvorpay/authentication';
import { openPage } from '@alvorpay/applications/testing';
import { ApplicationsGateway } from '@alvorpay/applications';
import { of } from 'rxjs';
import { provideDemoMerchant } from '../demo/provide-demo-merchant';
import { MERCHANT_ROUTES } from '../merchant.routes';

describe('merchant administration', () => {
  const open = (url: string) => openPage(MERCHANT_ROUTES, url, provideDemoMerchant({ delay: 0 }));

  async function confirm(view: Awaited<ReturnType<typeof open>>): Promise<void> {
    (view.page.querySelector('dialog[open] button.danger') as HTMLElement).click();
    await view.settle();
  }

  it('invites a person only with a valid address', async () => {
    const view = await open('/team');
    await view.click('Convidar pessoa');
    await view.type('Nome', 'Carla');
    await view.type('Email', 'carla');
    await view.click('Enviar convite');
    expect(view.text()).toContain('endereço de email válido');
    await view.type('Email', 'carla@exemplo.co.mz');
    await view.click('Enviar convite');
    expect(view.page.querySelectorAll('tbody tr')).toHaveLength(3);
  });

  it('explains that the last owner has to stay', async () => {
    const view = await open('/team');
    await view.click('Remover Ana');
    await confirm(view);
    expect(view.text()).toContain('pelo menos um proprietário');
    expect(view.page.querySelectorAll('tbody tr')).toHaveLength(2);
  });

  it('removes a person only after a confirmation', async () => {
    const view = await open('/team');
    await view.click('Remover Rui');
    expect(view.page.querySelectorAll('tbody tr')).toHaveLength(2);
    await confirm(view);
    expect(view.page.querySelectorAll('tbody tr')).toHaveLength(1);
  });

  it('disables an application only after a confirmation', async () => {
    const view = await open('/applications');
    const gateway = TestBed.inject(ApplicationsGateway);
    gateway.changeStatus = vi.fn(() => of(undefined));
    await view.click('Desativar Loja online');
    expect(gateway.changeStatus).not.toHaveBeenCalled();
    await confirm(view);
    expect(gateway.changeStatus).toHaveBeenCalledWith('a', 'a1', 'DISABLED');
  });

  it('creates an application with a name', async () => {
    const view = await open('/applications');
    const gateway = TestBed.inject(ApplicationsGateway);
    gateway.create = vi.fn(() => of('a3'));
    await view.click('Criar aplicação');
    await view.type('Nome', '  Bilheteira ');
    (view.page.querySelector('button[form=application]') as HTMLElement).click();
    await view.settle();
    expect(gateway.create).toHaveBeenCalledWith('a', 'Bilheteira');
  });

  it('shows the subscription and the lines of an invoice', async () => {
    const view = await open('/billing/demo-invoice-1');
    expect(view.text()).toContain('1 740,00 MZN');
    expect(view.text()).toContain('Plano de exemplo');
    expect(TestBed.inject(SessionStore).merchant()?.id).toBe('a');
  });
});
