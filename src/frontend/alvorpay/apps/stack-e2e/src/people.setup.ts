import { Browser, Page, expect, test as setup } from '@playwright/test';
import { ADDRESSES } from './support/addresses';
import { callApi } from './support/browser-api';
import { acceptInvitation } from './support/person';
import { Merchant, World, saveWorld, sessionOf } from './support/world';

const STAFF_EMAIL = process.env['STACK_STAFF_EMAIL'];

setup('people accept their invitations', async ({ browser }) => {
  setup.setTimeout(240_000);
  if (!STAFF_EMAIL) {
    throw new Error('Set STACK_STAFF_EMAIL to the address that `invite-staff` was used with.');
  }
  const run = Date.now().toString(36);
  const staffPage = await newPage(browser);
  const staff = await acceptInvitation(staffPage, STAFF_EMAIL, ADDRESSES.admin);

  const world: World = {
    staff,
    merchant: await openMerchant(browser, staffPage, 'merchant', `Loja ${run}`),
    stranger: await openMerchant(browser, staffPage, 'stranger', `Outra ${run}`),
  };
  await staffPage.context().storageState({ path: sessionOf('staff') });
  saveWorld(world);
});

/** As Alvor staff do it in the portal; `administration.spec.ts` tests their pages. */
async function openMerchant(
  browser: Browser,
  staff: Page,
  who: 'merchant' | 'stranger',
  name: string,
): Promise<Merchant> {
  const { status, body } = await callApi(staff, 'POST', '/admin/merchants', { name });
  expect(status).toBe(200);
  const { id } = body as { id: string };
  for (const method of ['MPESA', 'EMOLA']) {
    const path = `/admin/merchants/${id}/payment-methods/${method}`;
    expect((await callApi(staff, 'PUT', path, { isEnabled: true })).status).toBe(204);
  }
  const email = `${who}-${id}@example.com`;
  const invitation = { name: `Dona da ${name}`, email };
  expect((await callApi(staff, 'POST', `/admin/merchants/${id}/owners`, invitation)).status).toBe(
    200,
  );
  const page = await newPage(browser);
  const owner = await acceptInvitation(page, email, ADDRESSES.merchant);
  await page.context().storageState({ path: sessionOf(who) });
  return { id, name, owner };
}

const newPage = async (browser: Browser) => (await browser.newContext()).newPage();
