// REQ-INS-05, REQ-NF-04. Run against an isolated, freshly seeded Compose project.
import { chromium, expect } from '@playwright/test';
import { readFileSync } from 'node:fs';
import assert from 'node:assert/strict';

const baseURL = 'http://127.0.0.1:' + (process.env.KUPIDO_PORT || '8080');
const template = JSON.parse(readFileSync(new URL('../demo/kupido-demo.json', import.meta.url)));
const { items } = await (await fetch(baseURL + '/api/listings?pageSize=50')).json();
assert.equal(items.length, template.listings.length);
const browser = await chromium.launch({ executablePath: process.env.PLAYWRIGHT_CHROMIUM_EXECUTABLE });
try {
  for (const width of [1440, 375]) {
    const page = await browser.newPage({ baseURL, viewport: { width, height: 960 } });
    await page.route('**/*', route => route.request().url().startsWith(baseURL + '/') ? route.continue() : route.abort());
    await page.goto('/');
    await expect(page.locator('ui-listing-card')).toHaveCount(20);
    const cards = page.locator('ui-listing-card img');
    await expect(cards).toHaveCount(items.slice(0, 20).filter(item => item.imageUrls.length).length);
    for (const card of await cards.all()) {
      await card.scrollIntoViewIfNeeded();
      await card.evaluate(img => img.decode());
    }
    await page.evaluate(() => window.scrollTo(0, 0));
    if (width === 1440) await page.screenshot({path: '../docs/screenshots/demo-overview.jpg', fullPage: true});
    for (const item of items) {
      const expected = template.listings.find(entry => entry.title === item.title);
      assert.equal(item.imageUrls.length, expected.images.length);
      await page.goto('/listings/' + item.id);
      const gallery = page.locator('.gallery');
      await expect(gallery).toBeVisible();
      await expect(gallery.locator('img')).toHaveCount(item.imageUrls.length);
      for (const [index, url] of item.imageUrls.entries()) {
        const image = gallery.locator('img').nth(index);
        await expect(image).toHaveAttribute('src', url);
        await expect(image).toHaveAttribute('alt', item.title + ' – Bild ' + (index + 1));
        await expect(image).toHaveCSS('object-fit', 'contain');
        await image.evaluate(img => img.decode());
      }
      assert.ok(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth), item.title);
      if ((width === 1440 && expected.key.endsWith('-klappfahrrad')) ||
          (width === 375 && expected.key.endsWith('-kopfhoerer'))) {
        await page.screenshot({path: '../docs/screenshots/' + expected.key + '.jpg', fullPage: true});
      }
    }
    console.log(width, items.length, 'Inserate geprüft');
    await page.close();
  }
} finally {
  await browser.close();
}
