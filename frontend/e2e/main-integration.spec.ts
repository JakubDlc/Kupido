import { expect, test } from '@playwright/test';

test('REQ-FAV-01 REQ-MSG-01 REQ-MSG-02 REQ-UI-01: favorites and messages work in the redesigned marketplace', async ({ page, request }) => {
  const unique = Date.now() + '-' + Math.random().toString(16).slice(2);
  const password = 'passwort123';
  async function createAccount(role: string): Promise<string> {
    const email = `e2e-merge-${role}-${unique}@example.invalid`;
    expect((await request.post('/api/auth/register', { data: { email, password } })).status()).toBe(201);
    const login = await request.post('/api/auth/login', { data: { email, password } });
    expect(login.ok()).toBe(true);
    return (await login.json()).token;
  }
  const sellerToken = await createAccount('seller');
  const buyerToken = await createAccount('buyer');
  const title = `E2E-Abgleich ${unique}`;
  const created = await request.post('/api/listings', {
    headers: { Authorization: `Bearer ${sellerToken}` },
    data: { title, price: 42, category: 'Sport', location: 'Wien', condition: 'Gut', description: 'Testinserat', imageUrls: [] },
  });
  expect(created.ok()).toBe(true);
  const listing = await created.json();

  await page.addInitScript(token => {
    localStorage.setItem('kupido.auth.token', token);
    localStorage.setItem('kupido-theme', 'dark');
  }, buyerToken);
  await page.setViewportSize({ width: 375, height: 900 });
  await page.goto('/');
  const card = page.locator('ui-listing-card').filter({ has: page.getByRole('link', { name: title, exact: true }) });
  await expect(card.getByRole('button', { name: 'Merken' })).toBeEnabled();
  // The UI updates optimistically; wait for persistence before reloading the page.
  const [saved] = await Promise.all([
    page.waitForResponse(response =>
      new URL(response.url()).pathname === `/api/favorites/${listing.id}` &&
      response.request().method() === 'PUT'),
    card.getByRole('button', { name: 'Merken' }).click(),
  ]);
  expect(saved.status()).toBe(204);
  await expect(card.getByRole('button', { name: 'Gemerkt' })).toBeEnabled();
  await expect(card.getByRole('button', { name: 'Gemerkt' })).toHaveAttribute('aria-pressed', 'true');
  await expect(page).toHaveURL('/');

  await page.goto('/favorites');
  await expect(page.getByRole('link', { name: title, exact: true })).toBeVisible();
  expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBe(375);
  await page.getByRole('link', { name: title, exact: true }).click();
  await expect(page).toHaveURL(`/listings/${listing.id}`);
  await expect(page.getByRole('button', { name: 'Gemerkt' })).toBeVisible();
  await page.getByLabel('Deine Nachricht an den Verkäufer').fill('Hallo, ist der Artikel noch verfügbar?');
  await page.getByRole('button', { name: 'Nachricht senden' }).click();
  await expect(page).toHaveURL(/\/messages\/[0-9a-f-]+$/);
  await expect(page.getByText('Hallo, ist der Artikel noch verfügbar?')).toBeVisible();
  expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBe(375);
  await page.goto('/messages');
  await expect(page.getByRole('link', { name: title, exact: true })).toBeVisible();
  expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBe(375);
});
