import { Page, expect, test } from '@playwright/test';

async function pay(page: Page, phone: string): Promise<void> {
  await page.goto('/checkout/demo');
  await page.getByLabel('Número M-Pesa').fill(phone);
  await page.getByRole('button', { name: 'Pagar' }).click();
}

const title = (page: Page, name: string) => page.getByRole('heading', { level: 1, name });

test('pays, waits and confirms', async ({ page }) => {
  await pay(page, '84 123 4567');
  await expect(page).toHaveURL(/\/checkout\/demo\/pending$/);
  await expect(title(page, 'Pagamento concluído')).toBeFocused({ timeout: 15_000 });
  await expect(page).toHaveURL(/\/checkout\/demo\/success$/);
  await expect(page).toHaveTitle('Pagamento concluído · AlvorPay');
  await expect(page.getByRole('link', { name: 'Voltar a Loja Exemplo' })).toHaveAttribute(
    'href',
    'https://example.com/',
  );
});

test('explains a failure, and lets the customer try again', async ({ page }) => {
  await pay(page, '841234001');
  await expect(title(page, 'O pagamento não foi concluído')).toBeVisible({ timeout: 15_000 });
  await expect(page).toHaveURL(/\/failed$/);
  await page.getByRole('button', { name: 'Tentar novamente' }).click();
  await expect(page).toHaveURL(/\/checkout\/demo$/);
  await expect(page.getByLabel('Número M-Pesa')).toBeVisible();
});

test('finds a payment whose answer was lost', async ({ page }) => {
  await pay(page, '841234003');
  await expect(page).toHaveURL(/\/pending$/);
});

test('never shows success because of the address', async ({ page }) => {
  await page.goto('/checkout/demo/success');
  await expect(title(page, 'Como quer pagar?')).toBeVisible();
  await expect(page).toHaveURL(/\/checkout\/demo$/);
});

test('has no field for a card', async ({ page }) => {
  await page.goto('/checkout/demo');
  await page.getByRole('radio', { name: 'Mastercard' }).check();
  await expect(page.getByText('ainda não está disponível')).toBeVisible();
  await expect(page.getByRole('textbox')).toHaveCount(0);
  await expect(page.getByRole('button', { name: 'Pagar' })).toHaveCount(0);
});

test('speaks English too', async ({ page }) => {
  await page.goto('/checkout/demo');
  await page.getByRole('button', { name: /^Idioma/ }).click();
  await page.getByRole('menuitemradio', { name: 'English' }).click();
  await expect(title(page, 'How do you want to pay?')).toBeVisible();
});

for (const width of [320, 768, 1280]) {
  test(`fits a screen of ${width} pixels`, async ({ page }) => {
    await page.setViewportSize({ width, height: 800 });
    for (const session of ['demo', 'demo-pending', 'demo-paid', 'demo-failed']) {
      await page.goto(`/checkout/${session}`);
      await expect(page.getByRole('heading', { level: 1 })).toBeVisible();
      const overflow = await page.evaluate(
        () => document.documentElement.scrollWidth - document.documentElement.clientWidth,
      );
      expect(overflow).toBe(0);
    }
  });
}
