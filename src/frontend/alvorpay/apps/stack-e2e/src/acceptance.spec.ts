import { APIRequestContext, Page, expect, test } from '@playwright/test';
import { ADDRESSES } from './support/addresses';
import { sessionOf, world } from './support/world';

// One payment through the whole platform. Each test continues where the previous one stopped.
test.describe.configure({ mode: 'serial' });

const REFERENCE = `ENCOMENDA-${Date.now()}`;
let page: Page;
let key = '';
let paymentId = '';

test.beforeAll(async ({ browser }) => {
  const context = await browser.newContext({ storageState: sessionOf('merchant') });
  page = await context.newPage();
});
test.afterAll(() => page.context().close());

const merchantUrl = (path: string) => `${ADDRESSES.merchant}${path}`;

async function createPayment(request: APIRequestContext, reference: string, phone: string) {
  const answer = await request.post(`${ADDRESSES.api}/api/v1/payments`, {
    headers: { Authorization: `Bearer ${key}`, 'Idempotency-Key': reference },
    data: {
      merchantReference: reference,
      amount: 125_050,
      currency: 'MZN',
      method: 'MPESA',
      customerPhoneNumber: phone,
    },
  });
  expect(answer.status(), await answer.text()).toBe(201);
  const payment = (await answer.json()) as { id: string; status: string };
  expect(payment.status).toBe('PENDING');
  return payment.id;
}

/** The list is not live, and an event arrives a moment after its payment. */
async function findEvent(type: string) {
  await page.goto(merchantUrl('/webhooks'));
  const event = page.getByRole('link', { name: type }).first();
  await expect(async () => {
    await page.getByRole('button', { name: 'Atualizar' }).click();
    await expect(event).toBeVisible({ timeout: 1_000 });
  }).toPass({ timeout: 30_000 });
  return event;
}

test('the merchant sees that payments are simulated', async () => {
  await page.goto(merchantUrl('/'));
  await expect(page).toHaveURL(/\/dashboard$/);
  await expect(page.getByText(world().merchant.name).first()).toBeVisible();
  await expect(page.getByText(/os pagamentos são simulados/)).toBeVisible();
});

test('the merchant creates an application', async () => {
  await page.goto(merchantUrl('/applications'));
  await page.getByRole('button', { name: 'Criar aplicação' }).first().click();
  const dialog = page.getByRole('dialog');
  await dialog.getByLabel('Nome').fill('Loja online');
  await dialog.getByRole('button', { name: 'Criar', exact: true }).click();
  await expect(page.getByText('Aplicação criada.', { exact: false })).toBeVisible();
  await expect(page.getByRole('table').getByText('Loja online').first()).toBeVisible();
});

test('the merchant creates an API key that is shown once', async () => {
  await page.goto(merchantUrl('/api-keys'));
  await page.getByRole('button', { name: 'Criar chave' }).click();
  await page.getByRole('button', { name: 'Criar com estas permissões' }).click();
  const shown = page.getByRole('region', { name: 'Chave de API' });
  await expect(shown).toContainText('alvp_sandbox_');
  key = ((await shown.textContent()) ?? '').trim();
  await page.getByRole('button', { name: 'Já guardei o valor' }).click();
  await page.reload();
  await expect(page.getByRole('table')).toBeVisible();
  expect(await page.content()).not.toContain(key);
});

test('the merchant registers a webhook and chooses its events', async () => {
  await page.goto(merchantUrl('/webhooks'));
  // The name never resolves, so nobody receives it. The API's own tests check a received signature.
  await page.getByLabel('Endereço do seu servidor').fill('https://hooks.example.com/alvorpay');
  await page.getByRole('checkbox', { name: 'refund.succeeded' }).check();
  await page.getByRole('button', { name: 'Registar endereço' }).click();
  await expect(page.getByRole('region', { name: 'Segredo de assinatura' })).toContainText('whsec_');
  await page.getByRole('button', { name: 'Já guardei o valor' }).click();
  await expect(page.getByText('whsec_')).toHaveCount(0);
});

test('an application creates a payment, and the simulated provider confirms it', async ({
  request,
}) => {
  paymentId = await createPayment(request, REFERENCE, '258841234567');
  // The same request again must not create another payment.
  expect(await createPayment(request, REFERENCE, '258841234567')).toBe(paymentId);

  await page.goto(merchantUrl(`/transactions?reference=${REFERENCE}`));
  await page.getByRole('table').getByRole('link').first().click();
  await expect(page).toHaveURL(new RegExp(paymentId));
  // Nobody reloads the page: it asks again by itself while the payment is open.
  await expect(page.getByText('O operador confirmou que o cliente pagou.')).toBeVisible();
  await expect(page.locator('main')).toContainText('1 250,50 MZN');
  await expect(page.locator('main')).not.toContainText('258841234567');
});

test('the payment is announced with a webhook', async () => {
  await (await findEvent('payment.succeeded')).click();
  await expect(page.getByRole('region', { name: 'Corpo do pedido' })).toContainText(paymentId);
  await expect(async () => {
    await page.getByRole('button', { name: 'Atualizar' }).click();
    await expect(page.getByText('Não foi possível ligar ao seu servidor')).toBeVisible({
      timeout: 1_000,
    });
  }).toPass();
});

test('the developer portal shows the payment', async () => {
  await page.goto(`${ADDRESSES.developer}/sandbox/transactions`);
  await expect(page.getByRole('link', { name: REFERENCE })).toBeVisible();
});

test('the merchant refunds a part, and sees the result', async () => {
  await page.goto(merchantUrl(`/transactions/${paymentId}`));
  await page.getByRole('button', { name: 'Reembolsar', exact: true }).click();
  const dialog = page.getByRole('dialog');
  await expect(dialog.getByLabel('Valor')).toHaveValue('1250.50');
  await dialog.getByLabel('Valor').fill('1250,51');
  await dialog.getByLabel('Motivo').fill('Um artigo esgotado');
  await dialog.getByRole('button', { name: 'Reembolsar cliente' }).click();
  await expect(dialog.getByText('Escreva um valor até')).toBeVisible();
  await dialog.getByLabel('Valor').fill('250,50');
  await dialog.getByRole('button', { name: 'Reembolsar cliente' }).click();
  await expect(page.getByText('Reembolso registado.', { exact: false })).toBeVisible();

  await page.goto(merchantUrl('/refunds'));
  await expect(async () => {
    await page.getByRole('button', { name: 'Atualizar' }).click();
    await expect(page.getByRole('row', { name: /Um artigo esgotado/ })).toContainText(
      /Reembolsado|Concluído/,
      { timeout: 1_000 },
    );
  }).toPass();
  await expect(await findEvent('refund.succeeded')).toBeVisible();
});

test('a failed payment says why, and one without an answer stays open', async ({ request }) => {
  const failed = await createPayment(request, `${REFERENCE}-F`, '258841234001');
  const open = await createPayment(request, `${REFERENCE}-P`, '258841234005');
  await page.goto(merchantUrl(`/transactions/${failed}`));
  await expect(page.getByText('O cliente não tinha saldo suficiente.')).toBeVisible();
  await page.goto(merchantUrl(`/transactions/${open}`));
  await expect(page.getByText('O operador ainda não confirmou o resultado')).toBeVisible();
  await expect(page.getByText('Não volte a cobrar')).toBeVisible();
  await expect(page.getByRole('button', { name: 'Reembolsar', exact: true })).toHaveCount(0);
});

test('the dashboard and the reports count what the server recorded', async () => {
  for (const path of ['/dashboard', '/reports']) {
    await page.goto(merchantUrl(path));
    await expect(page.locator('main')).toContainText('1 250,50 MZN');
  }
  await expect(page.locator('main')).toContainText('250,50 MZN');
});
