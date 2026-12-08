#!/usr/bin/env bash
# Measures page-load time and 20 concurrent users against a running CatchIt web app (issues #22 and #23).
# Usage: scripts/load-test.sh <base-url> [users=20] [requests-per-user=10]
# Prints the slowest and median response time and the number of non-200 answers.
set -euo pipefail
url="${1:?usage: load-test.sh <base-url> [users] [requests-per-user]}"; url="${url%/}"
users="${2:-20}"; each="${3:-10}"

# Wake a sleeping free-tier host first, so the numbers describe normal load and not a cold start.
curl -fsS --max-time 120 -o /dev/null "$url/health"

paths=("/" "/?q=headphones" "/?q=wireless+head" "/?tier=3" "/Login" "/Register" "/Product?id=1")
fire() {  # one simulated user: each request prints "<status> <seconds>"
  for ((i = 0; i < each; i++)); do
    curl -s -o /dev/null --max-time 30 -w '%{http_code} %{time_total}\n' "$url${paths[RANDOM % ${#paths[@]}]}" || echo "000 30"
  done
}
out="$(for ((u = 0; u < users; u++)); do fire & done; wait)"

total=$(wc -l <<<"$out")
bad=$(awk '$1 != 200' <<<"$out" | wc -l)
sorted=$(awk '{print $2}' <<<"$out" | sort -n)
echo "users=$users requests=$total non-200=$bad"
echo "median=$(sed -n "$(( (total + 1) / 2 ))p" <<<"$sorted")s slowest=$(tail -1 <<<"$sorted")s"
(( bad == 0 ))
