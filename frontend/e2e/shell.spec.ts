import { expect, test } from '@playwright/test';

for (const width of [375, 390, 768, 1024, 1440, 1920]) {
  test(`REQ-UI-01: responsive shell is usable at ${width}px`, async ({ page }) => {
    await page.setViewportSize({ width, height: 900 });
    const pageErrors: Error[] = [];
    page.on('pageerror', (error) => pageErrors.push(error));

    await page.goto('/');
    await expect(page.getByRole('main')).toBeVisible();
    await expect(page.getByRole('contentinfo')).toBeVisible();
    const menu = page.getByRole('button', { name: 'Menü' });
    if (await menu.isVisible()) {
      await menu.click();
      await expect(menu).toHaveAttribute('aria-expanded', 'true');
    }
    await expect(page.getByRole('navigation', { name: 'Hauptnavigation' })).toBeVisible();
    await expect(page.getByRole('link', { name: 'Nachrichten' })).toBeVisible();
    expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBe(width);
    expect(pageErrors).toEqual([]);
  });
}

test('REQ-UI-01: mobile menu supports keyboard navigation and Escape', async ({ page }) => {
  await page.setViewportSize({ width: 375, height: 900 });
  await page.goto('/');
  await page.keyboard.press('Tab');
  await expect(page.getByRole('link', { name: 'Zum Inhalt springen' })).toBeFocused();
  const menu = page.getByRole('button', { name: 'Menü' });
  await menu.focus();
  await page.keyboard.press('Enter');
  await expect(menu).toHaveAttribute('aria-expanded', 'true');
  await page.keyboard.press('Tab');
  await expect(page.getByRole('link', { name: 'Entdecken' })).toBeFocused();
  await page.keyboard.press('Escape');
  await expect(menu).toBeFocused();
  await expect(menu).toHaveAttribute('aria-expanded', 'false');
  await expect(page.getByRole('navigation', { name: 'Hauptnavigation' })).toBeHidden();
});

test('REQ-UI-01: feature routes and fallback resolve on direct navigation', async ({ page }) => {
  for (const [path, title] of Object.entries({ '/login': 'Anmelden', '/register': 'Registrieren' })) {
    await page.goto(path);
    await expect(page.getByRole('heading', { name: title, exact: true })).toBeVisible();
  }

  await page.goto('/profile');
  await expect(page).toHaveURL('/login?returnUrl=%2Fprofile');
  await page.addInitScript(() => localStorage.setItem('kupido.auth.token', 'shell-test-token'));

  const routes = {
    '/profile': 'Profil',
    '/my-listings': 'Meine Inserate',
    '/listings/create': 'Inserat erstellen',
    '/listings/42': 'Inserat',
    '/listings/42/edit': 'Inserat bearbeiten',
    '/messages': 'Nachrichten',
    '/messages/42': 'Konversation',
    '/favorites': 'Merkliste',
    '/unbekannt': 'Seite nicht gefunden',
  };
  for (const [path, title] of Object.entries(routes)) {
    await page.goto(path);
    await expect(page.getByRole('heading', { name: title, exact: true })).toBeVisible();
  }
  await page.getByRole('link', { name: 'Zur Startseite' }).click();
  await expect(page).toHaveURL('/');
});
