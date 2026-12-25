import { AxeBuilder } from '@axe-core/playwright';
import { Page, expect, test } from '@playwright/test';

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

    for (const [session, text] of [
      ['demo', 'Como quer pagar?'],
      ['demo-none', 'não tem nenhum meio de pagamento'],
      ['demo-closed', 'já não está disponível'],
      ['demo-pending', 'À espera da confirmação'],
      ['demo-paid', 'foi confirmado'],
      ['demo-failed', 'O saldo não é suficiente'],
      ['unknown', 'Não encontrámos o que procura'],
    ]) {
      test(`${session} has no violations`, async ({ page }) => {
        await page.goto(`/checkout/${session}`);
        await expect(page.getByText(text)).toBeVisible();
        await expectNoViolations(page);
      });
    }

    test('a wrong number has no violations', async ({ page }) => {
      await page.goto('/checkout/demo');
      await page.getByRole('button', { name: 'Pagar' }).click();
      await expect(page.getByText('Escreva um número de telemóvel')).toBeVisible();
      await expectNoViolations(page);
    });

    test('a card has no violations', async ({ page }) => {
      await page.goto('/checkout/demo');
      await page.getByRole('radio', { name: 'Visa' }).check();
      await expect(page.getByText('ainda não está disponível')).toBeVisible();
      await expectNoViolations(page);
    });
  });
}
