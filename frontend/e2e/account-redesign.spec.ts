import { expect, test } from '@playwright/test';

const profile = {
  id: 'user', email: 'anna@example.invalid', name: 'Anna Muster', location: 'Salzburg', phone: '+43 123 456',
};
const listings = [
  { id: '1', title: 'Stadtrad', price: 149.9, category: 'Sport', condition: 'Gut', location: 'Salzburg', imageUrls: [], isSold: false, createdAt: '2026-12-09T10:00:00Z' },
  { id: '2', title: 'Kamera', price: 199, category: 'Elektronik', condition: 'Gebraucht', location: 'Wien', imageUrls: [], isSold: true, createdAt: '2026-12-08T10:00:00Z' },
];

test('REQ-UI-01 REQ-USR-01: profile is responsive and saves unchanged API fields', async ({ page }) => {
  await page.addInitScript(() => localStorage.setItem('kupido.auth.token', 'account-redesign-test'));
  await page.route('**/api/users/me', async route => {
    if (route.request().method() === 'PUT') {
      const body = route.request().postDataJSON();
      expect(body).toEqual({ name: 'Anna Neu', location: 'Salzburg', phone: '+43 123 456' });
      await route.fulfill({ json: { ...profile, ...body } });
    } else {
      await route.fulfill({ json: profile });
    }
  });
  await page.setViewportSize({ width: 1440, height: 900 });
  await page.goto('/profile');
  await expect(page.getByText(profile.email, { exact: true })).toBeVisible();
  await expect(page.getByLabel('Name')).toHaveValue(profile.name);
  await page.getByLabel('Name').fill('A');
  await page.getByRole('button', { name: 'Speichern' }).click();
  await expect(page.getByText('Name muss 2 bis 100 Zeichen enthalten.')).toBeVisible();
  await page.getByLabel('Name').fill('Anna Neu');
  await page.getByRole('button', { name: 'Speichern' }).click();
  await expect(page.getByText('Profil gespeichert.')).toBeVisible();
  await page.getByRole('combobox', { name: 'Erscheinungsbild' }).selectOption('dark');
  await page.setViewportSize({ width: 375, height: 900 });
  await expect(page.getByLabel('Telefon')).toBeVisible();
  expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBe(375);
});

test('REQ-UI-01 REQ-USR-02: my listings show linked cards and status in both themes', async ({ page }) => {
  await page.addInitScript(() => localStorage.setItem('kupido.auth.token', 'account-redesign-test'));
  await page.route('**/api/listings/mine?*', route => route.fulfill({ json: { items: listings, page: 1, pageSize: 20, totalCount: 2 } }));
  await page.goto('/my-listings');
  const grid = page.locator('.listing-grid');
  await expect(grid.locator('article')).toHaveCount(2);
  await expect(grid.getByRole('link', { name: 'Stadtrad', exact: true })).toHaveAttribute('href', '/listings/1');
  await expect(grid.getByText('Aktiv', { exact: true })).toBeVisible();
  await expect(grid.getByText('Verkauft', { exact: true })).toBeVisible();
  await expect(page.getByRole('main').getByRole('link', { name: 'Inserat erstellen' })).toBeVisible();
  for (const [width, columns] of [[1440, 3], [900, 2], [375, 1]]) {
    await page.setViewportSize({ width, height: 900 });
    expect(await grid.evaluate(el => getComputedStyle(el).gridTemplateColumns.split(' ').length)).toBe(columns);
    expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBe(width);
  }
  await page.getByRole('combobox', { name: 'Erscheinungsbild' }).selectOption('dark');
  await expect(grid.getByText('Verkauft', { exact: true })).toBeVisible();
  expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBe(375);
});
