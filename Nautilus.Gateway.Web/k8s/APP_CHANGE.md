# The ONE application change required

## Why
The current login page stores the choice in `sessionStorage` and then does a
full-page navigation:

```js
function login() {
    const group = document.getElementById("userGroup").value;
    sessionStorage.setItem("UserGroup", group);
    window.location.href = "/Index";   // full-page navigation
}
```s

A browser **cannot** attach a custom request header (`X-User-Group`) to a
`window.location` navigation — custom headers only exist on `fetch`/`XHR`.
So the request for `/Index` reaches Istio with **no group signal**, falls to
the default route, and every user gets V1. That is the real reason the pilot
version never shows.

## The fix (one line)
Set a **cookie** instead of (or in addition to) sessionStorage. Browsers send
cookies on every request automatically, including the `/Index` navigation.

```js
function login() {
    const group = document.getElementById("userGroup").value;
    document.cookie = "X-User-Group=" + group + "; path=/; SameSite=Lax";

    sessionStorage.setItem("UserGroup", group);

    window.location.href = "/Index";
}
```

That's it. No backend/API change for the PoC. Istio's VirtualService
(`virtualservice.yaml`) matches this cookie and routes:
- `X-User-Group=PilotUsers`   → V2 (pilot)
- `X-User-Group=StandardUsers`→ V1 (standard)
- no cookie                   → V1 (default)

## Production note
For production, don't trust a client-set cookie/header (a user can set
`PilotUsers` themselves). The trusted API gateway should set the cookie/header
**server-side** after validating the Microsoft Entra ID JWT and reading the
group claim — which is already their stated plan. The routing YAML does not
change; only *who sets the value* does.

Thanks,
Anuruddh Pratap Singh
aps902770@gmail.com