import { Page, expect, test } from '@playwright/test';
import { ADDRESSES } from './support/addresses';
import { sessionOf, world } from './support/world';

// `acceptance.spec.ts` runs first and leaves payments, a refund and webhooks to look at.
test.use({ storageState: sessionOf('staff') });

const open = (page: Page, path: string) => page.goto(`${ADDRESSES.admin}${path}`);

test('staff register a merchant, enable a method and invite its owner', async ({ page }) => {
  const name = `Padaria ${Date.now()}`;
  await open(page, '/merchants');
  await page.getByRole('button', { name: 'Registar comerciante' }).click();
  const register = page.getByRole('dialog', { name: 'Registar comerciante' });
  await register.getByLabel('Nome').fill(name);
  await register.getByRole('button', { name: 'Registar comerciante' }).click();
  await expect(page.getByRole('heading', { level: 1, name })).toBeVisible();

  await page.getByRole('button', { name: 'Ativar M-Pesa' }).click();
  await expect(page.getByRole('button', { name: 'Desativar M-Pesa' })).toBeVisible();
  await page.reload();
  await expect(page.getByRole('button', { name: 'Desativar M-Pesa' })).toBeVisible();

  const email = `padaria-${Date.now()}@example.com`;
  await page.getByRole('button', { name: 'Convidar proprietário' }).click();
  const invite = page.getByRole('dialog', { name: 'Convidar proprietário' });
  await invite.getByLabel('Nome').fill('Dona da padaria');
  await invite.getByLabel('Email').fill(email);
  await invite.getByRole('button', { name: 'Enviar convite' }).click();
  await expect(page.getByText('Convite registado.', { exact: false })).toBeVisible();
  await expect(page.getByText(email)).toBeVisible();
});

test('staff see the payments of a merchant, and the figures of the platform', async ({ page }) => {
  await open(page, '/dashboard');
  await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
  await expect(page.locator('main')).toContainText('MZN');
  await expect(page.locator('sh-error-state')).toHaveCount(0);

  await open(page, `/transactions?merchant=${world().merchant.id}`);
  const row = page.getByRole('row', { name: /ENCOMENDA-\d+(?!-)/ }).filter({
    hasText: 'Pago',
  });
  await expect(row.first()).toContainText('1 250,50');
  await row.first().getByRole('link').first().click();
  await expect(page.locator('main')).toContainText('1 250,50 MZN');
  await expect(page.locator('main')).toContainText('MOCK');
  await expect(page.locator('main')).not.toContainText('258841234567');
});

test('only the simulated provider is offered', async ({ page }) => {
  await open(page, '/providers');
  await expect(page.locator('main')).toContainText('MOCK');
  await expect(page.locator('main')).toContainText(/simulado/i);
});

test('staff find the payment in the statement of the simulated provider', async ({ page }) => {
  await open(page, '/reconciliation');
  await page.getByRole('button', { name: 'Comparar um dia' }).click();
  const dialog = page.getByRole('dialog', { name: 'Comparar um dia' });
  await dialog.getByLabel('Operador').selectOption('MOCK');
  // A simulated day can be compared before it is over. Days are those of Mozambique.
  const today = new Date(Date.now() + 2 * 60 * 60 * 1000).toISOString().slice(0, 10);
  await dialog.getByLabel('Dia').fill(today);
  await dialog.getByRole('button', { name: 'Comparar', exact: true }).click();
  await expect(page.getByText('Comparação pedida.')).toBeVisible();
  const newest = page.getByRole('table').getByRole('row').nth(1);
  await expect(async () => {
    await page.getByRole('button', { name: 'Atualizar' }).click();
    await expect(newest).toContainText('Concluída', { timeout: 1_000 });
  }).toPass();

  await newest.getByRole('link').click();
  await page.getByRole('link', { name: 'Ver linhas' }).click();
  await expect(page).toHaveURL(/reconciliation\/items\?/);
  const matched = page.getByRole('row', { name: /1 250,50/ }).filter({ hasText: 'Confere' });
  await matched.first().getByRole('link').click();
  await expect(page.locator('main')).toContainText(/ENCOMENDA-\d+/);
});

test('the audit log names the operations, without their secrets', async ({ page }) => {
  await open(page, '/audit-logs');
  await page.getByRole('button', { name: /^Comerciante/ }).click();
  const picker = page.getByRole('dialog', { name: 'Escolher comerciante' });
  await picker.getByRole('searchbox').fill(world().merchant.name);
  await picker.getByRole('button', { name: 'Pesquisar' }).click();
  await picker.getByRole('button', { name: world().merchant.name }).click();
  await expect(page.getByRole('table')).toContainText(/reembolso/i);
  await expect(page.getByRole('table')).toContainText(/chave/i);
  await expect(page.locator('main')).not.toContainText(/alvp_sandbox_\w+_|whsec_/);
});

test('every other page of the administration reads the real API', async ({ page }) => {
  for (const path of [
    '/applications',
    '/reviews',
    '/webhook-deliveries',
    '/reconciliation/items',
    '/reconciliation/report',
    '/billing',
    '/billing/subscriptions',
    '/billing/plans',
    '/users',
    '/users/roles',
    '/settings',
  ]) {
    await open(page, path);
    await expect(page.getByRole('heading', { level: 1 }), path).toBeVisible();
    await expect(page.locator('ds-skeleton'), path).toHaveCount(0);
    await expect(page.locator('sh-error-state'), path).toHaveCount(0);
  }
});
