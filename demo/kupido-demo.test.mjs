import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';

const data = JSON.parse(readFileSync(new URL('./kupido-demo.json', import.meta.url), 'utf8'));

test('REQ-NF-04: Austrian listings ready for a demo', () => {
  assert.equal(data.version, 1);
  assert.equal(data.purpose, 'development-demo');
  assert.equal(data.currency, 'EUR');
  assert.equal(data.accounts.length, 10);
  assert.ok(data.categories.length >= 6 && data.categories.length <= 8);
  assert.ok(data.listings.length >= 40 && data.listings.length <= 60);
  assert.deepEqual(new Set(data.listings.map(({ location }) => location)), new Set([
    'Salzburg', 'Wien', 'Graz', 'Linz', 'Innsbruck', 'St. Johann im Pongau', 'Schladming',
  ]));
  assert.deepEqual(new Set(data.listings.map(({ condition }) => condition)), new Set([
    'like-new', 'very-good', 'good', 'fair',
  ]));
  assert.equal(new Set(data.listings.map(({ title }) => title)).size, data.listings.length);
  assert.equal(new Set(data.listings.map(({ categoryKey }) => categoryKey)).size, data.categories.length);
  assert.equal(new Set(data.listings.map(({ sellerKey }) => sellerKey)).size, data.accounts.length);
  for (const { title, description, priceCents, image } of data.listings) {
    assert.ok(title.trim().length > 0);
    assert.ok(description.trim().length > 0);
    assert.ok(Number.isSafeInteger(priceCents) && priceCents >= 0);
    assert.equal(image, null);
  }
  assert.ok(new Set(data.listings.map(({ priceCents }) => priceCents)).size > 10);
});

test('REQ-NF-04: unique integration keys, valid references and fictional accounts', () => {
  for (const collection of [data.accounts, data.categories, data.listings]) {
    const keys = collection.map(({ key }) => key);
    assert.equal(new Set(keys).size, collection.length);
    for (const key of keys) {
      assert.match(key, /^demo-[a-z0-9]+(?:-[a-z0-9]+)*$/);
    }
  }

  const accountKeys = new Set(data.accounts.map(({ key }) => key));
  const categoryKeys = new Set(data.categories.map(({ key }) => key));
  const emails = new Set(data.accounts.map(({ email }) => email));
  assert.equal(emails.size, data.accounts.length);

  for (const account of data.accounts) {
    assert.deepEqual(Object.keys(account).sort(), ['displayName', 'email', 'key']);
    assert.match(account.displayName, /^Demo /);
    assert.match(account.email, /^[a-z0-9.-]+@example\.invalid$/);
  }

  for (const listing of data.listings) {
    assert.ok(accountKeys.has(listing.sellerKey), listing.key);
    assert.ok(categoryKeys.has(listing.categoryKey), listing.key);
  }
});
