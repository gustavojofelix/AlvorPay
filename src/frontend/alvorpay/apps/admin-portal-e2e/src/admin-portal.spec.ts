import { Page, expect, test } from '@playwright/test';
import { openSignedIn } from './sign-in';

const PAGES = [
  '/dashboard',
  '/merchants',
  '/merchants/demo-merchant-1',
  '/applications',
  '/transactions',
  '/reviews',
  '/providers',
  '/audit-logs',
  '/reconciliation',
  '/reconciliation/batch-0005',
  '/reconciliation/items',
  '/reconciliation/report',
  '/webhook-deliveries',
  '/users',
  '/billing',
  '/billing/invoices/demo-invoice-1',
  '/billing/subscriptions',
  '/billing/plans',
];

/** Follows a link inside the portal. Reloading would forget the changes of the demonstration. */
async function openAuditLogOfMerchant(page: Page): Promise<void> {
  await page.getByRole('link', { name: 'Ver registo de auditoria' }).click();
  await expect(page.getByRole('heading', { level: 1, name: 'Registo de auditoria' })).toBeVisible();
}

test('needs a session, and offers no registration', async ({ page }) => {
  await page.goto('/audit-logs?merchant=demo-merchant-1');
  await expect(page).toHaveURL(/\/login\?returnUrl=%2Faudit-logs%3Fmerchant%3Ddemo-merchant-1$/);
  await expect(page.getByText('Acesso reservado à equipa da Alvor.')).toBeVisible();
  await expect(page.getByRole('link', { name: 'Criar conta' })).toHaveCount(0);
});

test('registers a merchant, enables a method, and records both', async ({ page }) => {
  await openSignedIn(page, '/merchants', 'Comerciantes');
  await page.getByRole('button', { name: 'Registar comerciante' }).click();
  const dialog = page.getByRole('dialog', { name: 'Registar comerciante' });
  await dialog.getByLabel('Nome').fill('Livraria Exemplo');
  await dialog.getByRole('button', { name: 'Registar comerciante' }).click();
  await expect(page.getByRole('heading', { level: 1, name: 'Livraria Exemplo' })).toBeVisible();
  await page.getByRole('button', { name: 'Ativar M-Pesa' }).click();
  await expect(page.getByRole('button', { name: 'Desativar M-Pesa' })).toBeVisible();
  await openAuditLogOfMerchant(page);
  await expect(page.getByText('Método ativado: M-Pesa')).toBeVisible();
  await expect(
    page.getByRole('table').getByText('Comerciante registado', { exact: true }),
  ).toBeVisible();
});

test('suspends a merchant only after confirming', async ({ page }) => {
  await openSignedIn(page, '/merchants/demo-merchant-1', 'Loja Exemplo');
  await page.getByRole('button', { name: 'Suspender' }).click();
  const dialog = page.getByRole('dialog', { name: 'Suspender Loja Exemplo?' });
  await dialog.getByRole('button', { name: 'Cancelar' }).click();
  await expect(page.getByText('Suspenso', { exact: true })).toHaveCount(0);
  await page.getByRole('button', { name: 'Suspender' }).click();
  await dialog.getByRole('button', { name: 'Suspender' }).click();
  await expect(page.getByText('Suspenso', { exact: true })).toBeVisible();
  await expect(page.getByRole('button', { name: 'Registar aplicação' })).toHaveCount(0);
  await openAuditLogOfMerchant(page);
  await expect(
    page.getByRole('table').getByText('Comerciante suspenso', { exact: true }),
  ).toBeVisible();
});

test('closes the review of a finished payment', async ({ page }) => {
  await openSignedIn(page, '/reviews', 'Revisões');
  await page.getByRole('row', { name: 'Expirado' }).first().getByRole('link').click();
  await page.getByLabel('Conclusão').fill('O cliente foi reembolsado.');
  await page.getByRole('button', { name: 'Fechar revisão' }).click();
  await expect(page.getByText('Fechada em')).toBeVisible();
  await expect(page.getByText('O cliente foi reembolsado.')).toBeVisible();
});

test('narrows transactions to a status, and keeps it when going back', async ({ page }) => {
  await openSignedIn(page, '/transactions', 'Transações');
  await page.getByRole('combobox', { name: 'Estado' }).selectOption({ label: 'Falhado' });
  await expect(page).toHaveURL(/\/transactions\?status=FAILED$/);
  await expect(page.getByRole('table').getByText('Pago', { exact: true })).toHaveCount(0);
  await page.getByRole('table').getByRole('link').first().click();
  await expect(page.getByText('Informação do pagamento')).toBeVisible();
  await page.goBack();
  await expect(page).toHaveURL(/\/transactions\?status=FAILED$/);
});

test('says that no real provider is connected', async ({ page }) => {
  await openSignedIn(page, '/providers', 'Operadores');
  await expect(page.getByText('Nenhum operador real está ligado')).toBeVisible();
});

test('resolves a discrepancy with an explanation', async ({ page }) => {
  await openSignedIn(page, '/reconciliation/items', 'Discrepâncias');
  const buttons = page.getByRole('table').getByRole('button', { name: /^Resolver / });
  const before = await buttons.count();
  expect(before).toBeGreaterThan(0);
  await buttons.first().click();
  const dialog = page.getByRole('dialog', { name: /^Resolver / });
  await dialog.getByLabel('Explicação').fill('Taxa do operador.');
  await dialog.getByRole('button', { name: 'Resolver' }).click();
  await expect(page.getByText('Discrepância resolvida.')).toBeVisible();
  await expect(buttons).toHaveCount(before - 1);
});

test('takes an invoice from a draft to paid, without rounding', async ({ page }) => {
  await openSignedIn(page, '/billing', 'Faturação');
  await page.getByRole('button', { name: 'Criar fatura' }).click();
  const draft = page.getByRole('dialog', { name: 'Criar fatura' });
  await draft.getByRole('button', { name: 'Comerciante: Escolher' }).click();
  await page
    .getByRole('dialog', { name: 'Escolher comerciante' })
    .getByRole('button', { name: 'Loja Exemplo' })
    .click();
  await draft.getByLabel('Primeiro dia do período').fill('2026-03-01');
  await draft.getByLabel('Último dia do período').fill('2026-03-31');
  await draft.getByRole('button', { name: 'Criar rascunho' }).click();
  await expect(page.getByRole('heading', { level: 1, name: 'Rascunho de fatura' })).toBeVisible();

  await page.getByRole('button', { name: 'Juntar linha' }).first().click();
  const line = page.getByRole('dialog', { name: 'Juntar linha' });
  await line.getByLabel('Descrição').fill('Apoio');
  await line.getByLabel('Quantidade').fill('3');
  await line.getByLabel('Preço unitário').fill('10,05');
  await line.getByLabel('Imposto da linha inteira').fill('0,07');
  await line.getByRole('button', { name: 'Juntar linha à fatura' }).click();
  await expect(page.getByText(/30,22\sMZN/)).toBeVisible();

  await page.getByRole('button', { name: 'Emitir', exact: true }).click();
  await page.getByRole('dialog').getByRole('button', { name: 'Emitir' }).click();
  await expect(page.getByRole('heading', { level: 1, name: /^Fatura DEMO-/ })).toBeVisible();
  await page.getByRole('button', { name: 'Marcar como paga' }).click();
  const payment = page.getByRole('dialog', { name: 'Marcar esta fatura como paga?' });
  await payment.getByLabel('Como foi paga').fill('Transferência 12');
  await payment.getByRole('button', { name: 'Marcar como paga' }).click();
  await expect(page.getByText('Transferência 12')).toBeVisible();
  await expect(page.getByRole('button', { name: 'Anular fatura' })).toHaveCount(0);
});

test('disables an account only after confirming', async ({ page }) => {
  await openSignedIn(page, '/users', 'Utilizadores');
  await page.getByRole('button', { name: 'Gerir Finanças Exemplo' }).click();
  await page.getByRole('button', { name: 'Desativar conta' }).click();
  const dialog = page.getByRole('dialog', { name: 'Desativar a conta de Finanças Exemplo?' });
  await dialog.getByRole('button', { name: 'Desativar conta' }).click();
  await expect(page.getByRole('table').getByText('Desativado', { exact: true })).toBeVisible();
});

test('lets nothing simulated pass for real', async ({ page }) => {
  await openSignedIn(page, '/reconciliation', 'Reconciliação');
  await expect(page.getByText('Nenhum dinheiro real foi comparado aqui.')).toBeVisible();
  await page.goto('/billing');
  await expect(page.getByText('O AlvorPay não cobra este dinheiro nem o movimenta.')).toBeVisible();
});

for (const width of [390, 768, 1100]) {
  test(`fits everything in a width of ${width}`, async ({ page }) => {
    await page.setViewportSize({ width, height: 800 });
    await openSignedIn(page, '/dashboard', 'Painel');
    for (const path of PAGES) {
      await page.goto(path);
      await expect(page.getByRole('table').first()).toBeVisible();
      await expect(page.locator('ds-skeleton')).toHaveCount(0);
      const tooWide = await page.evaluate(() => {
        const tables = Array.from(document.querySelectorAll('ds-data-table'));
        return (
          document.documentElement.scrollWidth > document.documentElement.clientWidth ||
          tables.some((table) => table.scrollWidth > table.clientWidth)
        );
      });
      expect(tooWide, path).toBe(false);
    }
  });
}
