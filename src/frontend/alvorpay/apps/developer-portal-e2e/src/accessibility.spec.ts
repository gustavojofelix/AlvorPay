import { AxeBuilder } from '@axe-core/playwright';
import { Page, expect, test } from '@playwright/test';
import { openSignedIn } from './sign-in';

const RULES = ['wcag2a', 'wcag2aa', 'wcag21a', 'wcag21aa', 'wcag22aa'];

async function expectNoViolations(page: Page): Promise<void> {
  const { violations } = await new AxeBuilder({ page }).withTags(RULES).analyze();
  expect(
    violations.map(({ id, nodes }) => `${id}: ${nodes.map((node) => node.html).join(' | ')}`),
  ).toEqual([]);
}

for (const theme of ['light', 'dark'] as const) {
  test.describe(`${theme} theme`, () => {
    test.use({ colorScheme: theme });

    for (const path of [
      '/docs',
      '/docs/quickstart',
      '/docs/authentication',
      '/docs/payments',
      '/docs/webhooks',
      '/api-reference',
    ]) {
      test(`${path} has no violations`, async ({ page }) => {
        await page.goto(path);
        await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
        await expectNoViolations(page);
      });
    }

    test('the sandbox has no violations', async ({ page }) => {
      await openSignedIn(page, '/sandbox', 'Ambiente de testes');
      await page.getByRole('button', { name: 'Enviar pedido' }).click();
      await expect(page.getByRole('region', { name: 'Resposta', exact: true })).toBeVisible();
      await expectNoViolations(page);
    });

    for (const [path, heading] of [
      ['/sandbox/transactions', 'Transações de teste'],
      ['/logs', 'Registo de pedidos'],
    ]) {
      test(`${path} and its details have no violations`, async ({ page }) => {
        await openSignedIn(page, path, heading);
        const link = page.getByRole('table').getByRole('link').first();
        await expect(link).toBeVisible();
        await expectNoViolations(page);
        await link.click();
        await expect(page.getByRole('region', { name: 'Resposta', exact: true })).toBeVisible();
        await expectNoViolations(page);
      });
    }

    test('keys and webhooks have no violations', async ({ page }) => {
      await openSignedIn(page, '/api-keys', 'Chaves de API');
      await page.getByRole('button', { name: 'Criar chave' }).click();
      await expect(page.getByRole('button', { name: 'Criar com estas permissões' })).toBeVisible();
      await expectNoViolations(page);
      await page.getByRole('button', { name: 'Criar com estas permissões' }).click();
      await expect(page.getByRole('dialog', { name: 'Nova chave de API' })).toBeVisible();
      await expectNoViolations(page);
      await page.goto('/webhooks?status=DEAD');
      const link = page.getByRole('table').getByRole('link').first();
      await expect(link).toBeVisible();
      await expectNoViolations(page);
      await link.click();
      await expect(page.getByRole('heading', { name: 'Tentativas' })).toBeVisible();
      await expectNoViolations(page);
    });
  });
}
