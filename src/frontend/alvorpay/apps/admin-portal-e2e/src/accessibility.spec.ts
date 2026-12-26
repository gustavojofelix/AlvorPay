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

    test('the sign-in page has no violations', async ({ page }) => {
      await page.goto('/login');
      await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
      await expectNoViolations(page);
    });

    for (const [path, heading] of [
      ['/dashboard', 'Painel'],
      ['/merchants', 'Comerciantes'],
      ['/merchants/demo-merchant-5', 'Eventos Exemplo'],
      ['/applications', 'Aplicações'],
      ['/transactions?merchant=demo-merchant-1', 'Transações'],
      ['/reviews', 'Revisões'],
      ['/providers', 'Operadores'],
      ['/audit-logs', 'Registo de auditoria'],
      ['/reconciliation', 'Reconciliação'],
      ['/reconciliation/items', 'Discrepâncias'],
      ['/reconciliation/report', 'Relatório de reconciliação'],
      ['/webhook-deliveries', 'Entregas de webhooks'],
      ['/users', 'Utilizadores'],
      ['/users/roles', 'Funções e permissões'],
      ['/billing', 'Faturação'],
      ['/billing/invoices/demo-invoice-1', 'Fatura DEMO-0001'],
      ['/billing/subscriptions', 'Subscrições'],
      ['/billing/plans', 'Planos'],
    ]) {
      test(`${path} has no violations`, async ({ page }) => {
        await openSignedIn(page, path, heading);
        await expect(page.locator('ds-skeleton')).toHaveCount(0);
        await expectNoViolations(page);
      });
    }

    test('a review has no violations', async ({ page }) => {
      await openSignedIn(page, '/reviews', 'Revisões');
      await page.getByRole('row', { name: 'Expirado' }).first().getByRole('link').click();
      await page.getByRole('button', { name: 'Fechar revisão' }).click();
      await expect(page.getByText('Escreva entre 1 e 1000 caracteres.')).toBeVisible();
      await expectNoViolations(page);
    });

    test('the form of a plan has no violations', async ({ page }) => {
      await openSignedIn(page, '/billing/plans', 'Planos');
      await page.getByRole('button', { name: 'Criar plano' }).click();
      const dialog = page.getByRole('dialog', { name: 'Criar plano' });
      await dialog.getByRole('button', { name: 'Criar', exact: true }).click();
      await expect(dialog.getByText('Escreva um valor exato').first()).toBeVisible();
      await expectNoViolations(page);
    });

    test('the registration dialog has no violations', async ({ page }) => {
      await openSignedIn(page, '/merchants', 'Comerciantes');
      await page.getByRole('button', { name: 'Registar comerciante' }).click();
      await expect(page.getByRole('dialog', { name: 'Registar comerciante' })).toBeVisible();
      await expectNoViolations(page);
    });
  });
}
