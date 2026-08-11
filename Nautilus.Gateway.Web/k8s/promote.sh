#!/usr/bin/env bash
# =============================================================================
# promote.sh — restore / (re)enable the PILOT ring on V2.
#
# Two uses:
#  1. Undo a rollback: bring V2 pods back and re-point pilot-users -> V2.
#  2. Promote V2 to EVERYONE: run with  MODE=all  to also move the standard +
#     default routes onto V2 (i.e. make V2 the new production for all users).
# =============================================================================
set -euo pipefail

NS="${NS:-nautilus}"
VS="${VS:-gateway}"
MODE="${MODE:-pilot}"   # pilot | all

echo ">> Ensuring V2 ring is running…"
kubectl scale deployment gateway-v2 -n "$NS" --replicas=2
kubectl rollout status deployment/gateway-v2 -n "$NS" --timeout=120s

echo ">> Pointing pilot-users route back to V2 (gateway-canary)…"
kubectl patch virtualservice "$VS" -n "$NS" --type=json -p='[
  { "op": "replace", "path": "/spec/http/0/route",
    "value": [ { "destination": { "host": "gateway-canary" }, "weight": 100 } ] }
]'

if [[ "$MODE" == "all" ]]; then
  echo ">> MODE=all : moving STANDARD + DEFAULT routes onto V2 as well…"
  kubectl patch virtualservice "$VS" -n "$NS" --type=json -p='[
    { "op": "replace", "path": "/spec/http/1/route",
      "value": [ { "destination": { "host": "gateway-canary" }, "weight": 100 } ] },
    { "op": "replace", "path": "/spec/http/2/route",
      "value": [ { "destination": { "host": "gateway-canary" }, "weight": 100 } ] }
  ]'
  echo ">> V2 is now serving ALL users. (Next release: relabel V2->stable image.)"
fi

echo ">> Done."
