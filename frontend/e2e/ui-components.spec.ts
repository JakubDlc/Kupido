import { expect, test } from '@playwright/test';

test('REQ-UI-01: shared controls and dialog are usable by keyboard at 375 px', async ({ page }) => {
  await page.setViewportSize({ width: 375, height: 750 });
  await page.goto('/dev/ui');
  await expect(page.getByRole('heading', { name: 'Entwicklungsübersicht' })).toBeVisible();
  expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBeLessThanOrEqual(375);

  const title = page.getByRole('textbox', { name: 'Titel' });
  await expect(title).toHaveAttribute('aria-invalid', 'true');
  await title.focus();
  await page.keyboard.type('Fahrrad');
  await expect(title).toHaveAttribute('aria-invalid', 'false');
  await page.getByRole('checkbox', { name: 'Abholung möglich' }).check();
  await page.getByRole('combobox', { name: 'Zustand' }).selectOption('Neuwertig');
  const description = page.getByRole('textbox', { name: 'Beschreibung' });
  await description.fill('Rahmen aus Aluminium');
  await expect(description).toHaveValue('Rahmen aus Aluminium');

  const open = page.getByRole('button', { name: 'Dialog öffnen' });
  await open.focus();
  await page.keyboard.press('Enter');
  const dialog = page.getByRole('dialog', { name: 'Dialogvorschau' });
  await expect(dialog).toBeVisible();
  expect((await dialog.boundingBox())?.width).toBeLessThan(375);
  await page.keyboard.press('Escape');
  await expect(dialog).toBeHidden();
  await expect(open).toBeFocused();

  await page.getByRole('button', { name: 'Meldung zeigen' }).click();
  await expect(page.getByText('Die Meldung ist sichtbar.')).toBeVisible();
  await page.getByRole('button', { name: 'Meldung schließen' }).click();
  await expect(page.getByText('Die Meldung ist sichtbar.')).toBeHidden();
  await expect(page.getByRole('button', { name: 'Meldung zeigen' })).toBeFocused();
  await page.getByRole('button', { name: 'Nächste Seite' }).click();
  await expect(page.getByText('Seite 2 von 4')).toBeVisible();
});

for (const width of [375, 768, 1440]) {
  test(`REQ-UI-01: cards, feedback and pagination fit at ${width} px`, async ({ page }) => {
    await page.setViewportSize({ width, height: 800 });
    await page.goto('/dev/ui');

    const listing = page.locator('ui-listing-card');
    await expect(listing.getByRole('heading', { name: 'Trekkingrad' })).toBeVisible();
    await expect(listing.getByText('Graz')).toBeVisible();
    await expect(listing.getByText('Gebraucht')).toBeVisible();
    await expect(listing.getByText(/€\s*120/)).toBeVisible();
    await expect(listing.getByText('Kein Foto verfügbar')).toBeVisible();
    await expect(page.getByRole('status')).toContainText('Wird geladen');
    await expect(page.getByRole('alert')).toContainText('Bitte überprüfe deine Eingaben');
    await expect(page.getByText('Keine Ergebnisse')).toBeVisible();
    await expect(page.getByText('Beispiel', { exact: true })).toBeVisible();

    await expect(page.getByRole('button', { name: 'Deaktiviert' })).toBeDisabled();
    const busy = page.getByRole('button', { name: 'Wird gelöscht' });
    await expect(busy).toBeDisabled();
    await expect(busy).toHaveAttribute('aria-busy', 'true');
    const pagination = page.getByRole('navigation', { name: 'Seitennavigation' });
    const previous = pagination.getByRole('button', { name: 'Vorherige Seite' });
    const next = pagination.getByRole('button', { name: 'Nächste Seite' });
    await expect(previous).toBeDisabled();
    for (let target = 2; target <= 4; target++) {
      await next.focus();
      await next.press('Enter');
      await expect(pagination.getByText(`Seite ${target} von 4`)).toHaveAttribute('aria-current', 'page');
    }
    await expect(next).toBeDisabled();
    await previous.click();
    await expect(pagination.getByText('Seite 3 von 4')).toBeVisible();
    expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBeLessThanOrEqual(width);
  });
}
