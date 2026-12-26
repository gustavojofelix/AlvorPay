import { Page, expect, test } from '@playwright/test';
import { ADDRESSES } from './support/addresses';
import { callApi } from './support/browser-api';
import { sessionOf, world } from './support/world';

let key = '';

test.beforeAll(async ({ browser }) => {
  // A merchant of its own, so that it does not depend on the other scenarios.
  const context = await browser.newContext({ storageState: sessionOf('stranger') });
  const page = await context.newPage();
  await page.goto(`${ADDRESSES.merchant}/settings`);
  const merchant = `/portal/merchants/${world().stranger.id}`;
  const application = await callApi(page, 'POST', `${merchant}/applications`, { name: 'Bilhetes' });
  const { id } = application.body as { id: string };
  const issued = await callApi(page, 'POST', `${merchant}/applications/${id}/keys`, {
    scopes: ['checkout:write'],
  });
  ({ key } = issued.body as { key: string });
  await context.close();
});

async function openSession(page: Page, order: object = {}): Promise<string> {
  const answer = await page.request.post(`${ADDRESSES.api}/api/v1/checkout-sessions`, {
    headers: { Authorization: `Bearer ${key}`, 'Idempotency-Key': crypto.randomUUID() },
    data: {
      merchantReference: 'BILHETE-7',
      amount: 15_000,
      currency: 'MZN',
      description: 'Dois bilhetes',
      returnUrl: 'https://shop.example.com/obrigado',
      cancelUrl: 'https://shop.example.com/cesto',
      ...order,
    },
  });
  expect(answer.status(), await answer.text()).toBe(201);
  const { id, url } = (await answer.json()) as { id: string; url: string };
  expect(url).toMatch(/\/checkout\/[^/]+$/);
  await page.goto(`${ADDRESSES.checkout}/checkout/${url.split('/').at(-1)}`);
  return id;
}

async function pay(page: Page, phone: string): Promise<void> {
  await page.getByRole('radio', { name: /M-Pesa/ }).check();
  await page.getByLabel('Número M-Pesa').fill(phone);
  await page.getByRole('button', { name: /^Pagar/ }).click();
}

test('a customer pays, and only the server decides that it worked', async ({ page }) => {
  await openSession(page);
  await expect(page.getByText('150,00 MZN').first()).toBeVisible();
  await expect(page.getByText(/os pagamentos são simulados/)).toBeVisible();
  await expect(page.getByRole('link', { name: /Voltar a/ })).toHaveAttribute('href', /cesto$/);
  // The address claims success, which the server knows nothing about.
  await page.goto(`${page.url()}/success`);
  await expect(page.getByRole('heading', { name: 'Como quer pagar?' })).toBeVisible();

  await pay(page, '841234567');
  await expect(page.getByRole('heading', { name: 'Pagamento concluído' })).toBeVisible();
  await expect(page).toHaveURL(/\/success$/);
  await expect(page.getByRole('link', { name: /Voltar a/ })).toHaveAttribute('href', /obrigado$/);
  await page.reload();
  await expect(page.getByRole('heading', { name: 'Pagamento concluído' })).toBeVisible();
});

test('a customer without money can try again', async ({ page }) => {
  await openSession(page);
  await pay(page, '841234001');
  await expect(page.getByRole('heading', { name: 'O pagamento não foi concluído' })).toBeVisible();
  await page.getByRole('button', { name: 'Tentar novamente' }).click();
  await pay(page, '841234567');
  await expect(page.getByRole('heading', { name: 'Pagamento concluído' })).toBeVisible();
});

test('a payment without an answer stays pending, and cannot be paid twice', async ({ page }) => {
  let started = 0;
  page.on('request', (request) => {
    started += request.method() === 'POST' ? 1 : 0;
  });
  await openSession(page);
  await page.getByRole('radio', { name: /M-Pesa/ }).check();
  await page.getByLabel('Número M-Pesa').fill('841234005');
  await page.getByRole('button', { name: /^Pagar/ }).dblclick();
  await expect(page).toHaveURL(/\/pending$/);

  // It keeps asking for the status, and never for another payment.
  await page.waitForResponse((answer) => answer.url().includes('/checkout/sessions/'));
  await page.waitForResponse((answer) => answer.url().includes('/checkout/sessions/'));
  await page.reload();
  await expect(page).toHaveURL(/\/pending$/);
  await expect(page.getByRole('button', { name: /^Pagar/ })).toHaveCount(0);
  expect(started).toBe(1);
});

test('stops asking once the customer has the result', async ({ page }) => {
  await openSession(page);
  await pay(page, '841234567');
  await expect(page).toHaveURL(/\/success$/);
  let asked = 0;
  page.on('request', () => asked++);
  // eslint-disable-next-line playwright/no-wait-for-timeout -- silence can only be observed by waiting
  await page.waitForTimeout(7_000);
  expect(asked).toBe(0);
});

test('an unknown session explains itself', async ({ page }) => {
  await page.goto(`${ADDRESSES.checkout}/checkout/${crypto.randomUUID()}`);
  await expect(page.getByText('Não encontrámos')).toBeVisible();
});
