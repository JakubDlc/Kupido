import { expect, test } from '@playwright/test';

test('REQ-UI-02: login 401 shows one safe inline error at 375 px', async ({ page }) => {
  await page.setViewportSize({ width: 375, height: 800 });
  await page.route('**/api/auth/login', async route => {
    expect(route.request().method()).toBe('POST');
    expect(route.request().headers()['authorization']).toBeUndefined();
    await route.fulfill({ status: 401, json: { detail: 'Internal upstream detail' } });
  });

  await page.goto('/login');
  await page.getByLabel('E-Mail-Adresse').fill('person@example.com');
  await page.getByLabel('Passwort').fill('password');
  await page.getByRole('button', { name: 'Anmelden' }).click();

  await expect(page.getByRole('alert')).toHaveText('E-Mail-Adresse oder Passwort ist ungültig.');
  await expect(page.locator('ui-toast')).toHaveCount(0);
  await expect(page.getByText('Internal upstream detail')).toHaveCount(0);
  await expect(page).toHaveURL('/login');
});
