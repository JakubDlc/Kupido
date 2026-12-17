#!/usr/bin/env bash
# REQ-NF-04. Only run against an isolated Compose demo.
set -euo pipefail
cd "$(dirname "$0")/.."
[[ "${KUPIDO_SEED_DEMO:-}" == true ]]
origin="http://$(docker compose port frontend 8080)"
snapshot() {
  curl -fsS "$origin/api/listings?pageSize=50" | node -e '
    const data = JSON.parse(require("fs").readFileSync(0));
    const fixture = require("./demo/kupido-demo.json");
    const assert = require("node:assert/strict");
    assert.equal(data.totalCount, fixture.listings.length);
    for (const item of data.items) {
      assert.equal(item.imageUrls.length, fixture.listings.find(l => l.title === item.title).images.length);
      console.log(item.id, ...item.imageUrls);
    }'
}
before="$(snapshot)"
docker compose restart backend
docker compose up -d --wait
[[ "$before" == "$(snapshot)" ]]
cd frontend
node demo-photos.mjs
