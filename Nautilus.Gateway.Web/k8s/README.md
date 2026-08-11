# k8s-rings — permanent rings + cookie routing 

This is the model chosen for the fix: **pilot users always get V2, standard
users always get V1, the choice sticks**, and the version signal is a **cookie**
(which actually reaches Istio — see `APP_CHANGE.md`).

## Why this fixes the reported problem
Two independent bugs were making "pick your version at login" fail:
1. **Routing:** the live `pilot-users` route pointed at V1 (see `../DIAGNOSIS.md`).
2. **App:** the group was sent as a *header* on a *page navigation*, which
   browsers drop. → nothing to route on. (`APP_CHANGE.md`)

This package fixes #1 (cookie-based VirtualService + two version-pinned
Services + two always-on Deployments) and #2 needs the one-line cookie change.

## The model
- `gateway-v1` Deployment (V1, `version: v1`)  — the STANDARD ring, always on.
- `gateway-v2` Deployment (V2, `version: v2`)  — the PILOT ring, always on.
- `gateway-stable` Service → `version: v1` only.
- `gateway-canary` Service → `version: v2` only.
- `gateway` VirtualService → cookie `X-User-Group` decides V2 / V1 / default.
- No Argo Rollouts in the request path (rings are deterministic, not weighted).

| File | Purpose |
|---|---|
| `deployment-v1.yaml` | V1 (standard) workload |
| `deployment-v2.yaml` | V2 (pilot) workload |
| `service-stable.yaml` | V1 service (selector `version: v1`) |
| `service-canary.yaml` | V2 service (selector `version: v2`) |
| `virtualservice.yaml` | **cookie-based** pilot/standard/default routing |
| `destinationrule.yaml` | subsets by version + passive health (outlierDetection) |
| `gateway.yaml` | Istio ingress (unchanged) |
| `prometheusrule.yaml` | alert that triggers auto-rollback |
| `rollback.sh` / `promote.sh` | the rollback / restore actions |
| `APP_CHANGE.md` | the mandatory 1-line login-page change |

`namespace.yaml` is informational only — their `nautilus` ns already has the
correct `istio.io/rev=asm-1-29` label.

> Migration note: their current `gateway-stable`/`gateway-canary` Services
> select only `app: gateway`. Applying the new Services (with the `version`
> selector) is required, otherwise both services target both versions.
> Also delete the old Argo Rollouts `Rollout gateway` (it fights the static
> routing): `kubectl delete rollout gateway -n nautilus`.

## Apply order
```bash
kubectl apply -f deployment-v1.yaml
kubectl apply -f deployment-v2.yaml
kubectl apply -f service-stable.yaml
kubectl apply -f service-canary.yaml
kubectl apply -f destinationrule.yaml
kubectl apply -f virtualservice.yaml
kubectl apply -f gateway.yaml
kubectl apply -f prometheusrule.yaml
# then make the one-line login-page change from APP_CHANGE.md and redeploy the app
```

## Verify (this test actually works, unlike curl at `/`)
Cookies CAN be sent with curl, and the version renders on `/Index`:
```bash
IP=$(kubectl get svc -n aks-istio-ingress -o jsonpath='{.items[0].status.loadBalancer.ingress[0].ip}')

curl -s -b "X-User-Group=PilotUsers"    http://$IP/Index | grep -i version   # expect V2
curl -s -b "X-User-Group=StandardUsers" http://$IP/Index | grep -i version   # expect V1
curl -s                                  http://$IP/Index | grep -i version   # expect V1 (default)
```
Also confirm both rings are up:
```bash
kubectl get pods -n nautilus -l app=gateway -L version
```

## Automatic rollback to standard
Pure rings don't auto-fall-back across versions on their own, so rollback is an
explicit ACTION wired to a metric:

1. `prometheusrule.yaml` fires `GatewayV2SuccessRateLow` when the V2 ring's
   success rate drops below 95% for 1 minute.
2. Point an **AlertManager webhook receiver** at a tiny job that runs
   `rollback.sh` (which repoints the pilot route to V1 and scales V2 to 0).
   Example receiver:
   ```yaml
   receivers:
     - name: pilot-rollback
       webhook_configs:
         - url: http://rollback-hook.nautilus.svc.cluster.local/rollback
   route:
     routes:
       - matchers: [ 'action="rollback-pilot"' ]
         receiver: pilot-rollback
   ```
   (The hook is any small service/Job that shells out to `rollback.sh`.)
3. Manual fallback any time: `./rollback.sh`  → restore with `./promote.sh`.

---

## This is the FINAL, single fixed version
`k8s-rings/` is the definitive solution. The sibling folders in `company-req/`
are NOT for sending:
- `../k8s/`       = reconstruction of their broken as-is setup (reference only)
- `../k8s-fixed/` = an earlier Argo-Rollouts alternative (superseded)
Send only the files listed in "Files to send to the company" above, plus make
the one-line change in `APP_CHANGE.md`.

## The fix is 100% only if ALL THREE are done together
1. Apply the `k8s-rings/` manifests (routing + two version-pinned services + two rings).
2. Make the one-line cookie change from `APP_CHANGE.md` and redeploy the web app.
3. Migration: delete the old `Rollout gateway` (`kubectl delete rollout gateway -n nautilus`)
   and replace the old Services (theirs select both versions).
Any one alone will NOT fix it.

Thanks,
Anuruddh Singh
