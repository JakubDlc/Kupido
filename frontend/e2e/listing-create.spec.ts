import { expect, test } from '@playwright/test';

const tokenKey = 'kupido.auth.token';
const password = 'passwort123';

function uniqueEmail(): string {
  return `e2e-listing-${Date.now()}-${Math.random().toString(16).slice(2)}@example.invalid`;
}

test('REQ-INS-01 REQ-INS-05: Inserat im Browser anlegen, Bild hochladen und auf der Detailseite anzeigen', async ({ page, request }) => {
  const email = uniqueEmail();

  const registration = await request.post('/api/auth/register', { data: { email, password } });
  expect(registration.status()).toBe(201);

  const login = await request.post('/api/auth/login', { data: { email, password } });
  expect(login.ok()).toBe(true);
  const { token } = await login.json();
  expect(token).toBeTruthy();

  await page.addInitScript(
    ({ key, value }) => localStorage.setItem(key, value),
    { key: tokenKey, value: token },
  );

  const browserProblems: string[] = [];
  page.on('pageerror', (error) => browserProblems.push(`pageerror: ${error.message}`));
  page.on('console', (message) => {
    if (message.type() === 'error') {
      browserProblems.push(`console: ${message.text()}`);
    }
  });

  await page.goto('/listings/create');
  await expect(page.getByRole('heading', { name: 'Inserat erstellen', exact: true })).toBeVisible();

  const title = `E2E-Testrad ${Date.now()}`;
  const imageUrl = await page.evaluate(() => `${location.origin}/favicon.svg`);

  await page.locator('#create-title').fill(title);
  await page.locator('#create-price').fill('123.45');
  await page.locator('#create-category').fill('Sport');
  await page.locator('#create-condition').fill('Gebraucht');
  await page.locator('#create-location').fill('Wien');
  await page.locator('#create-description').fill('Im Browser angelegtes Testinserat.');

  await page.getByRole('button', { name: 'Bild-URL hinzufügen' }).click();
  await page.locator('#create-image-0').fill(imageUrl);

  // Kleines gültiges PNG als Upload-Datei (REQ-INS-05).
  const pngBytes = Buffer.from(
    'iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==',
    'base64',
  );
  await page.locator('#create-image-files').setInputFiles({
    name: 'foto.png',
    mimeType: 'image/png',
    buffer: pngBytes,
  });
  await expect(page.getByRole('img', { name: 'Vorschau Bild 1' })).toBeVisible();

  await page.getByRole('button', { name: 'Inserat veröffentlichen' }).click();

  await expect(page).toHaveURL(
    /\/listings\/[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/,
  );
  await expect(page.getByText('Inserat erstellt.')).toBeVisible();

  const detail = page.locator('main.page-container').last();
  await expect(detail.getByRole('heading', { name: title, exact: true })).toBeVisible();
  for (const expected of ['123,45', 'Sport', 'Wien', 'Gebraucht', 'Im Browser angelegtes Testinserat.']) {
    await expect(detail).toContainText(expected);
  }
  await expect(detail.getByRole('img', { name: `${title} – Bild 2` })).toBeVisible();

  const listingId = new URL(page.url()).pathname.split('/').pop();
  const detailResponse = await request.get(`/api/listings/${listingId}`);
  expect(detailResponse.ok()).toBe(true);
  const stored = await detailResponse.json();
  expect(stored.title).toBe(title);
  expect(stored.price).toBe(123.45);
  expect(stored.imageUrls).toContainEqual(expect.stringMatching(/^\/api\/images\/[0-9a-f]{32}\.png$/));

  expect(browserProblems).toEqual([]);
});
