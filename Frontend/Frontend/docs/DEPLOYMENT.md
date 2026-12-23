# Deployment (Docker + Kubernetes + nginx)

One container image runs everything: **nginx** serves the React app, **reverse-proxies the EyeScene API on the same
origin** (the browser never talks to the API host directly, so no CORS setup) and **rate-limits per client IP**.
The image contains no environment-specific values; they are read from environment variables when it starts.

```
Browser ──HTTPS──> Ingress ──> keme-cima Service ──> nginx pods ──> EyeScene API
                                                     ├─ /                                  React app
                                                     ├─ /EyeSceneAPI/*  /UpdatePrivacySettings  /images/*  → API
                                                     └─ per-IP rate limits (HTTP 429)
```

## 1. Information needed
| # | Item | Example | Used for |
|---|---|---|---|
| 1 | **Docker Hub username** (or organisation) | `kero7maher` | image `kero7maher/keme-cima` |
| 2 | Repository name (default `keme-cima`), **public or private** | public | private needs a pull secret (`k8s/optional/dockerhub-secret.example.sh`) |
| 3 | **Public domain** | `keme-cima.example.com` | Ingress host and TLS |
| 4 | **Where the API runs** | in-cluster `http://eyescene-api.default.svc.cluster.local:8080`, or `https://api.example.com` | `API_UPSTREAM`, `API_UPSTREAM_HOST` |
| 5 | **Ingress controller and TLS** | ingress-nginx + cert-manager `letsencrypt-prod`, or none (LoadBalancer) | `k8s/ingress.yaml` |
| 6 | Pod / load-balancer IP range (real client IP for limits) | `10.0.0.0/8` | `TRUSTED_PROXY_CIDR` |
| 7 | **Facebook App ID** (optional) | `1234567890` | `VITE_FACEBOOK_APP_ID`; add the domain in the Meta developer console |
| 8 | Node CPU architecture | amd64 / arm64 | `docker buildx --platform` |
| 9 | How the API serves images | `/images/...` or absolute URLs | `API_ASSET_REGEX` |
| 10 | Rate limits (defaults are a good start) | | `*_RATE_LIMIT`, `*_BURST` |

Nothing secret goes into the image or the ConfigMap. The only credential is a Docker Hub token (CI, or private repo).

## 2. Build and push
```bash
docker login
docker buildx build --platform linux/amd64,linux/arm64 \
  -t <DOCKERHUB_USER>/keme-cima:1.6.1 -t <DOCKERHUB_USER>/keme-cima:latest --push .
```
CI: add repository secrets `DOCKERHUB_USERNAME` and `DOCKERHUB_TOKEN`, then push a tag `v1.6.1`
(`.github/workflows/docker.yml` runs typecheck, lint, tests, builds and pushes).

Local test of the production image:
```bash
API_UPSTREAM=http://host.docker.internal:5000 docker compose up --build   # http://localhost:8080
```

## 3. Configure and deploy
1. `k8s/kustomization.yaml`: set `newName: <DOCKERHUB_USER>/keme-cima` and `newTag`.
2. `k8s/configmap.yaml`: set `API_UPSTREAM` and `API_UPSTREAM_HOST` (others only if needed).
3. `k8s/ingress.yaml`: set your domain (two places) and the cert-manager issuer, or remove the file from
   `kustomization.yaml` and make the Service `type: LoadBalancer`.
4. Apply:
```bash
kubectl apply -k k8s/
kubectl -n keme-cima rollout status deploy/keme-cima
kubectl -n keme-cima get pods,svc,ingress
```
5. Update: push a new tag, change `newTag`, `kubectl apply -k k8s/`. ConfigMap-only changes need
   `kubectl -n keme-cima rollout restart deploy/keme-cima`.

## 4. Settings (ConfigMap)
| Variable | Default | Meaning |
|---|---|---|
| `API_UPSTREAM` | `http://eyescene-api:8080` | Where `/EyeSceneAPI/*`, `/UpdatePrivacySettings` and asset paths are forwarded (`http(s)://host[:port]`, no path). |
| `API_UPSTREAM_HOST` | `eyescene-api` | `Host` header sent to the API (use the public host for an external HTTPS API). |
| `API_RESOLVER` | `auto` | DNS server used to resolve the upstream at request time. `auto` = the pod's own cluster DNS (nginx starts even if the API is down). Or an IP such as `10.96.0.10`. |
| `API_ASSET_REGEX` | `^/(images\|uploads\|files)/` | Paths forwarded to the API for images and files. |
| `API_RATE_LIMIT` / `API_BURST` | `10r/s` / `30` | All API calls, per IP. |
| `AUTH_RATE_LIMIT` / `AUTH_BURST` | `30r/m` / `10` | `/EyeSceneAPI/Authentication/*` (login, reset code, change password, refresh). |
| `TUT_RATE_LIMIT` / `TUT_BURST` | `20r/m` / `5` | TUT natural-language search. |
| `TRUSTED_PROXY_CIDR` | `10.0.0.0/8` | Proxies allowed to set `X-Forwarded-For`. If wrong, all visitors share the ingress IP and limits trigger too early. |
| `VITE_API_HOST` | `""` | Empty = same origin through the proxy (recommended). A full URL bypasses nginx (the API then needs CORS). |
| `VITE_API_PREFIX` | `EyeSceneAPI` | API route prefix. |
| `VITE_FACEBOOK_APP_ID` | `""` | Enables "Continue with Facebook". |

Over-limit requests get **HTTP 429**, a JSON body and `Retry-After`; the app shows a localized "too many requests" message.
Limits live in this nginx, so they work behind any ingress or load balancer.

## 5. Verify
```bash
kubectl -n keme-cima port-forward svc/keme-cima 8080:80
curl -i localhost:8080/healthz                    # 200 ok
curl -s localhost:8080/env-config.js              # runtime configuration
curl -s 'localhost:8080/EyeSceneAPI/Genres/All'   # reaches the API
for i in $(seq 1 15); do curl -s -o /dev/null -w "%{http_code} " -X POST localhost:8080/EyeSceneAPI/Authentication/Login -d '{}'; done   # 200s, then 429s
```
Tested here with the real nginx binary against a stand-in API: SPA deep links, cache headers, proxying of the API, TUT,
the privacy route and asset paths, and all limits (auth: 4 x 200 then 429; API: 32 x 200 then 429; TUT: 3 x 200 then 429;
static files never limited). The Docker build and the Kubernetes apply could not be run in the authoring environment
(no Docker or cluster), so run the Verify steps after your first deploy.

## 6. Troubleshooting
| Symptom | Cause / fix |
|---|---|
| 502 on API calls | `API_UPSTREAM` unreachable or wrong port. Test from a pod: `kubectl -n keme-cima exec deploy/keme-cima -- wget -qO- $API_UPSTREAM/EyeSceneAPI/Genres/All`. |
| 429 for everyone quickly | `TRUSTED_PROXY_CIDR` does not cover the ingress pods. Set it to your pod CIDR. |
| Images missing | Path not covered by `API_ASSET_REGEX`, or the API returns absolute URLs on a host that blocks hot-linking. |
| Facebook button says "not set up" | `VITE_FACEBOOK_APP_ID` empty; also add the domain to the Facebook app. Facebook login needs HTTPS. |
| `ImagePullBackOff` | Wrong `newName`/tag, or a private repo without the pull secret. |
| Old settings after editing ConfigMap | `kubectl rollout restart deploy/keme-cima`. |

## 7. Security notes
Non-root (uid 101), no privilege escalation, all capabilities dropped, `RuntimeDefault` seccomp. nginx adds `nosniff`,
`SAMEORIGIN`, a referrer policy and a permissions policy (`microphone=(self)` for TUT voice). No Content-Security-Policy is
set because the app loads Google Fonts and the Facebook SDK; add one when your domains are final. Tokens are kept in the
browser (the API issues JWTs; there is no cookie flow).
