#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "${BASH_SOURCE[0]}")/.."
docker compose ps

for service in frontend backend db; do
  container="$(docker compose ps -q "$service")"
  [[ -n "$container" ]]
  [[ "$(docker inspect --format '{{.State.Health.Status}}' "$container")" == healthy ]]
done

port="$(docker compose port frontend 8080)"
origin="http://$port"
index="$(curl --fail --silent --show-error --max-time 10 "$origin/")"
[[ "$index" == *'<app-root'* ]]
[[ "$(curl --fail --silent --show-error --max-time 10 "$origin/api/health")" == Healthy ]]

docker compose exec -T db sh -ec 'PGPASSWORD="$POSTGRES_PASSWORD" psql --host 127.0.0.1 --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" --no-align --tuples-only --command "SELECT 1"' | grep -Fxq 1

db="$(docker compose ps -q db)"
docker inspect --format '{{range .Mounts}}{{if eq .Destination "/var/lib/postgresql/data"}}{{.Type}} {{.Name}}{{end}}{{end}}' "$db" |
  grep -Eq '^volume .+_postgres-data$'
printf '%s\n' 'REQ-NF-04 PASS: frontend, API, PostgreSQL and persistent volume are ready.'

[[ "$(curl --fail --silent --show-error --max-time 10 "$origin/login")" == "$index" ]]
printf '%s\n' 'REQ-NF-04 PASS: the Angular deep link serves the app shell.'

[[ "$(curl --silent --show-error --max-time 10 --output /dev/null --write-out '%{http_code}' "$origin/api/compose-smoke-missing")" == 404 ]]
printf '%s\n' 'REQ-NF-04 PASS: unknown API routes return 404.'
