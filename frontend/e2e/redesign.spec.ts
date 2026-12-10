import { expect, test } from '@playwright/test';

const listing = {
  id: '42', title: 'Stadtrad', description: 'Gut erhaltenes Fahrrad', price: 149.9,
  category: 'Sport', location: 'Wien', condition: 'Gut', imageUrls: [],
  createdAt: '2026-12-09T10:00:00Z', sellerId: 'seller', sellerName: 'Anna', isSold: false,
};

test('REQ-UI-01: responsive marketplace and persistent themes', async ({ page }) => {
  await page.route('**/api/listings?*', route => route.fulfill({ json: {
    items: Array.from({ length: 6 }, (_, i) => ({ ...listing, id: String(42 + i) })),
    page: 1, pageSize: 20, totalCount: 6, totalPages: 1,
  } }));
  await page.emulateMedia({ colorScheme: 'dark' });
  await page.setViewportSize({ width: 1440, height: 1000 });
  await page.goto('/');
  await expect(page.locator('.listing-grid ui-listing-card')).toHaveCount(6);
  const colors = () => page.evaluate(() => getComputedStyle(document.body).backgroundColor);
  expect(await colors()).toBe('rgb(17, 24, 39)');
  const theme = page.getByRole('combobox', { name: 'Erscheinungsbild' });
  await theme.selectOption('light');
  expect(await colors()).toBe('rgb(248, 249, 252)');
  await page.reload();
  await expect(theme).toHaveValue('light');
  await theme.selectOption('dark');
  expect(await colors()).toBe('rgb(17, 24, 39)');
  await theme.selectOption('system');
  expect(await colors()).toBe('rgb(17, 24, 39)');

  for (const [width, columns] of [[1440, 3], [900, 2], [375, 1]]) {
    await page.setViewportSize({ width, height: 1000 });
    const grid = page.locator('.listing-grid');
    expect(await grid.evaluate(el => getComputedStyle(el).gridTemplateColumns.split(' ').length)).toBe(columns);
    expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBe(width);
  }
  const filterToggle = page.getByRole('button', { name: 'Filter anzeigen' });
  await expect(filterToggle).toBeVisible();
  await filterToggle.click();
  await expect(page.getByRole('button', { name: 'Filter ausblenden' })).toHaveAttribute('aria-expanded', 'true');
  await expect(page.getByRole('textbox', { name: 'Kategorie' })).toBeVisible();
});

test('REQ-UI-01: detail and create layouts fit mobile', async ({ page }) => {
  await page.addInitScript(() => localStorage.setItem('kupido.auth.token', 'redesign-test-token'));
  await page.route('**/api/listings/42', route => route.fulfill({ json: listing }));
  await page.setViewportSize({ width: 375, height: 900 });
  await page.goto('/listings/42');
  await expect(page.getByRole('heading', { name: 'Stadtrad' })).toBeVisible();
  expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBe(375);
  await page.goto('/listings/create');
  await expect(page.getByRole('heading', { name: 'Inserat erstellen' })).toBeVisible();
  await page.getByRole('button', { name: 'Bild-URL hinzufügen' }).click();
  await expect(page.getByLabel('Bild 1 (URL)')).toBeVisible();
  expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBe(375);
});
