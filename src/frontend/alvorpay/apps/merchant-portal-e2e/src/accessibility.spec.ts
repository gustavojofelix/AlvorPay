import { AxeBuilder } from '@axe-core/playwright';
import { Page, expect, test } from '@playwright/test';
import { signIn } from './sign-in';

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

    for (const path of ['/login', '/register', '/design-system']) {
      test(`${path} has no violations`, async ({ page }) => {
        await page.goto(path);
        await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
        await expectNoViolations(page);
      });
    }

    test('the dashboard has no violations', async ({ page }) => {
      await signIn(page);
      await expect(page.getByRole('slider')).toBeVisible();
      await expectNoViolations(page);
    });

    test('the transactions and a payment have no violations', async ({ page }) => {
      await signIn(page);
      await page.goto('/transactions');
      const payment = page.getByRole('table', { name: 'Transações' }).getByRole('link').first();
      await expect(payment).toBeVisible();
      await expectNoViolations(page);
      await payment.click();
      await expect(page.getByText('ID do pagamento')).toBeVisible();
      await expectNoViolations(page);
    });

    for (const [path, title] of [
      ['/refunds', 'Reembolsos'],
      ['/reports', 'Relatórios'],
      ['/applications', 'Aplicações'],
      ['/team', 'Equipa'],
      ['/billing', 'Faturação'],
      ['/billing/demo-invoice-1', ''],
    ]) {
      test(`${path} has no violations`, async ({ page }) => {
        await signIn(page);
        await page.goto(path);
        await expect(page.getByRole('heading', { level: 1, name: title })).toBeVisible();
        await expect(page.locator('ds-skeleton')).toHaveCount(0);
        await expectNoViolations(page);
        const width = await page.evaluate(
          () => document.documentElement.scrollWidth - document.documentElement.clientWidth,
        );
        expect(width).toBe(0);
      });
    }

    test('the settings have no violations', async ({ page }) => {
      await signIn(page);
      await page.goto('/settings');
      await expect(page.getByRole('radio').first()).toBeVisible();
      await expectNoViolations(page);
    });
  });
}
