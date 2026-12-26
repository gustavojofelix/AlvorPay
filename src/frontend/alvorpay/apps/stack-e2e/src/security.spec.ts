import { Page, expect, test } from '@playwright/test';
import { ADDRESSES } from './support/addresses';
import { callApi } from './support/browser-api';
import { acceptInvitation, enterPassword, signIn } from './support/person';
import { sessionOf, world } from './support/world';

const merchantPath = (who: 'merchant' | 'stranger') => `/portal/merchants/${world()[who].id}`;

test.describe('signing in', () => {
  test('refuses a wrong password without saying which part was wrong', async ({ page }) => {
    await page.goto(`${ADDRESSES.merchant}/login`);
    await enterPassword(page, world().merchant.owner.email, 'não é esta frase');
    await expect(page.getByText('Email ou palavra-passe incorretos.')).toBeVisible();
    await enterPassword(page, 'ninguem@example.com', 'não é esta frase');
    await expect(page.getByText('Email ou palavra-passe incorretos.')).toBeVisible();
  });

  test('ends a session on the server, not only in the browser', async ({ page }) => {
    await signIn(page, world().stranger.owner, ADDRESSES.merchant);
    expect((await callApi(page, 'GET', '/auth/session')).status).toBe(200);
    const cookies = await page.context().cookies();
    await page.getByRole('button', { name: /conta|Dona da/i }).click();
    await page.getByRole('menuitem', { name: 'Terminar sessão' }).click();
    await expect(page).toHaveURL(/\/login/);
    // Even a stolen copy of the cookie is worthless now.
    await page.context().addCookies(cookies);
    expect((await callApi(page, 'GET', '/auth/session')).status).toBe(401);
  });

  test('sends people to sign in once their session has expired', async ({ browser }) => {
    const context = await browser.newContext({ storageState: sessionOf('merchant') });
    const page = await context.newPage();
    await page.goto(`${ADDRESSES.merchant}/settings`);
    await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
    await context.clearCookies();
    await page.getByRole('link', { name: 'Transações' }).first().click();
    await expect(page).toHaveURL(/\/login\?returnUrl=%2Ftransactions/);
    await context.close();
  });
});

test.describe('a merchant', () => {
  test.use({ storageState: sessionOf('merchant') });

  test('cannot reach anything of another merchant', async ({ page }) => {
    await page.goto(`${ADDRESSES.merchant}/settings`);
    expect((await callApi(page, 'GET', merchantPath('merchant'))).status).toBe(200);
    for (const path of ['', '/payments', '/refunds', '/applications', '/webhooks', '/members']) {
      const answer = await callApi(page, 'GET', `${merchantPath('stranger')}${path}`);
      expect(answer.status, path).toBe(404);
    }
    const change = { name: 'Nova' };
    expect(
      (await callApi(page, 'POST', `${merchantPath('stranger')}/applications`, change)).status,
    ).toBe(404);
  });

  test('cannot reach the administration', async ({ page }) => {
    await page.goto(`${ADDRESSES.admin}/`);
    await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
    await expect(page.getByRole('link', { name: 'Comerciantes' })).toHaveCount(0);
    for (const path of ['merchants', 'payments', 'audit-entries', 'users', 'providers']) {
      expect((await callApi(page, 'GET', `/admin/${path}`)).status, path).toBe(403);
    }
  });

  test('changes nothing without the token against forged requests', async ({ page }) => {
    await page.goto(`${ADDRESSES.merchant}/settings`);
    const path = `${merchantPath('merchant')}/applications`;
    const answer = await callApi(page, 'POST', path, { name: 'X' }, { 'X-XSRF-TOKEN': '' });
    expect([400, 403]).toContain(answer.status);
  });

  test('leaves no secret in the browser', async ({ page }) => {
    await page.goto(`${ADDRESSES.merchant}/transactions`);
    await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
    const kept = await page.evaluate(() =>
      JSON.stringify([{ ...localStorage }, { ...sessionStorage }, document.cookie]),
    );
    expect(kept).not.toMatch(/alvp_|whsec_|alvorpay-session|password|example\.com/);
  });
});

test('someone who may only read cannot refund, in the page or past it', async ({ browser }) => {
  const owner = await browser.newContext({ storageState: sessionOf('merchant') });
  const team = await owner.newPage();
  const email = `leitura-${Date.now()}@example.com`;
  await team.goto(`${ADDRESSES.merchant}/team`);
  await team.getByRole('button', { name: 'Convidar pessoa' }).click();
  const dialog = team.getByRole('dialog');
  await dialog.getByLabel('Nome').fill('Só leitura');
  await dialog.getByLabel('Email').fill(email);
  await dialog.getByLabel('Função').selectOption('VIEWER');
  await dialog.getByRole('button', { name: 'Enviar convite' }).click();
  await expect(team.getByText(`Convite enviado para ${email}.`)).toBeVisible();

  const viewer = await browser.newContext();
  const page = await viewer.newPage();
  await acceptInvitation(page, email, ADDRESSES.merchant);
  const paid = await firstPaid(page);
  await page.goto(`${ADDRESSES.merchant}/transactions/${paid}`);
  await expect(page.getByText('ID do pagamento')).toBeVisible();
  await expect(page.getByRole('button', { name: 'Reembolsar', exact: true })).toHaveCount(0);
  const refund = { amount: 100, reason: 'x' };
  const path = `${merchantPath('merchant')}/payments/${paid}/refunds`;
  const headers = { 'Idempotency-Key': crypto.randomUUID() };
  expect((await callApi(page, 'POST', path, refund, headers)).status).toBe(403);
  await page.goto(`${ADDRESSES.merchant}/api-keys`);
  await expect(page).toHaveURL(/\/no-access$/);
  await owner.close();
  await viewer.close();
});

/** `acceptance.spec.ts` runs first and leaves one. */
async function firstPaid(page: Page): Promise<string> {
  const path = `${merchantPath('merchant')}/payments?status=SUCCEEDED`;
  const { body } = await callApi(page, 'GET', path);
  return (body as { items: { id: string }[] }).items[0].id;
}
