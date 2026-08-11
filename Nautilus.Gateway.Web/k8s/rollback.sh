#!/usr/bin/env bash
# =============================================================================
# rollback.sh — send the PILOT ring back to STANDARD (V1).
#
# In the rings model V2 is a permanent workload, so "rollback" means: stop
# sending pilot users to V2 and point the pilot-users route at V1 instead.
# This is the automatic-rollback ACTION; wire it to a Prometheus alert (see
# prometheusrule.yaml + README) so it fires on its own, or run it by hand.
#
# Idempotent. Requires: kubectl with access to the nautilus namespace.
# =============================================================================
set -euo pipefail

NS="${NS:-nautilus}"
VS="${VS:-gateway}"

echo ">> Rolling pilot users back to STANDARD (gateway-stable / V1)…"

# Repoint the FIRST http route (pilot-users) to gateway-stable at 100%.
kubectl patch virtualservice "$VS" -n "$NS" --type=json -p='[
  {
    "op": "replace",
    "path": "/spec/http/0/route",
    "value": [
      { "destination": { "host": "gateway-stable" }, "weight": 100 }
    ]
  }
]'

# Optional: scale the V2 ring to zero so a broken build stops consuming
# resources. Comment out if you want V2 pods to stay up for debugging.
kubectl scale deployment gateway-v2 -n "$NS" --replicas=0 || true

echo ">> Done. Pilot users now served by V1. Re-run promote.sh to restore V2."
