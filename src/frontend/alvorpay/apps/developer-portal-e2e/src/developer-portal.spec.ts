import { Page, expect, test } from '@playwright/test';
import { openSignedIn } from './sign-in';

const overflow = (page: Page) =>
  page.evaluate(() => document.documentElement.scrollWidth - document.documentElement.clientWidth);

test('opens the documentation without signing in, and tools only after', async ({ page }) => {
  await page.goto('/');
  await expect(page).toHaveURL(/\/docs$/);
  await expect(page.getByRole('heading', { level: 1, name: 'Documentação' })).toBeVisible();
  await page.goto('/logs?errors=true');
  await expect(page).toHaveURL(/\/login\?returnUrl=%2Flogs%3Ferrors%3Dtrue$/);
});

test('opens a section without hiding its heading', async ({ page }) => {
  await page.goto('/api-reference#errors');
  const heading = page.getByRole('heading', { level: 2, name: 'Erros' });
  await expect(heading).toBeInViewport();
  const top = page.getByRole('banner').first();
  await expect
    .poll(async () => {
      const [headingBox, topBox] = [await heading.boundingBox(), await top.boundingBox()];
      return (headingBox?.y ?? 0) - ((topBox?.y ?? 0) + (topBox?.height ?? 0));
    })
    .toBeGreaterThanOrEqual(0);
});

test('lists the sections of a page beside it, on a wide screen', async ({ page, isMobile }) => {
  // eslint-disable-next-line playwright/no-skipped-test -- a phone has no room for the list
  test.skip(isMobile);
  await page.goto('/api-reference');
  await page.getByRole('navigation', { name: 'Nesta página' }).getByText('Erros').click();
  await expect(page).toHaveURL(/\/api-reference#errors$/);
  await expect(page.getByRole('heading', { level: 2, name: 'Erros' })).toBeInViewport();
});

test('copies an example', async ({ page, context }) => {
  await context.grantPermissions(['clipboard-read', 'clipboard-write']);
  await page.goto('/docs/authentication');
  await page.getByRole('button', { name: 'Copiar: Cabeçalho' }).click();
  await expect(page.getByText('Copiado')).toBeVisible();
  expect(await page.evaluate(() => navigator.clipboard.readText())).toBe(
    'Authorization: Bearer {key}',
  );
});

test('creates a test payment and follows it to its result', async ({ page }) => {
  await openSignedIn(page, '/sandbox', 'Ambiente de testes');
  await page.getByLabel('Resultado simulado').selectOption({ label: 'Pago' });
  await page.getByRole('button', { name: 'Enviar pedido' }).click();
  await expect(page.getByRole('region', { name: 'Resposta', exact: true })).toContainText(
    'HTTP 201',
  );
  await page.getByRole('link', { name: 'Acompanhar este pagamento' }).click();
  await expect(page.getByRole('heading', { level: 1, name: 'ORDER-1042' })).toBeVisible();
  await expect(async () => {
    await page.getByRole('button', { name: 'Ler novamente' }).click();
    await expect(page.getByRole('region', { name: 'Resposta', exact: true })).toContainText(
      '"SUCCEEDED"',
      {
        timeout: 500,
      },
    );
  }).toPass();
});

test('shows a new key once, and never stores it', async ({ page }) => {
  await openSignedIn(page, '/api-keys', 'Chaves de API');
  await page.getByRole('button', { name: 'Criar chave' }).click();
  await page.getByRole('button', { name: 'Criar com estas permissões' }).click();
  const dialog = page.getByRole('dialog', { name: 'Nova chave de API' });
  await expect(dialog.getByText('alvp_sandbox_')).toBeVisible();
  const stored = await page.evaluate(() =>
    JSON.stringify([{ ...localStorage }, { ...sessionStorage }]),
  );
  expect(stored).not.toContain('alvp_');
  await page.keyboard.press('Escape');
  await expect(dialog).toBeHidden();
  await expect(page.getByText('alvp_sandbox_')).toHaveCount(0);
});

test('sends an event again after it was given up', async ({ page }) => {
  await openSignedIn(page, '/webhooks', 'Webhooks');
  await page.getByRole('combobox', { name: 'Estado' }).selectOption({ label: 'Não entregue' });
  await page.getByRole('table').getByRole('link').first().click();
  await page.getByRole('button', { name: 'Enviar novamente' }).click();
  await expect(page.getByText('O seu servidor aceitou este evento.')).toBeVisible();
  await page.goBack();
  await expect(page).toHaveURL(/\/webhooks\?status=DEAD$/);
});

test('never scrolls sideways', async ({ page }) => {
  await openSignedIn(page, '/sandbox', 'Ambiente de testes');
  await page.getByRole('button', { name: 'Enviar pedido' }).click();
  await expect(page.getByRole('region', { name: 'Resposta', exact: true })).toBeVisible();
  expect(await overflow(page)).toBe(0);
  for (const path of ['/docs', '/docs/webhooks', '/api-reference', '/logs', '/webhooks']) {
    await page.goto(path);
    await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
    await expect(page.locator('ds-skeleton')).toHaveCount(0);
    expect(await overflow(page), path).toBe(0);
  }
});
