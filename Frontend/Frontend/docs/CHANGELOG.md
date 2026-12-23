# Changelog

## 1.6.1
- Azure VM deployment bundle (`deploy/azure-vm/`): Docker Compose + Caddy (automatic HTTPS), env template, Docker install script; guide in `docs/AZURE_VM.md`.

## 1.6.0
- Docker image (multi-stage, nginx-unprivileged, non-root) and Kubernetes manifests (k8s/, kustomize) driven by a ConfigMap.
- nginx serves the SPA, reverse-proxies the API on the same origin and rate-limits per IP (API, auth, TUT); 429 handled in the UI.
- Runtime configuration through /env-config.js (window.__ENV__): one image for every environment; empty VITE_API_HOST = same origin.
- Docker Compose for local tests, GitHub Actions workflow for Docker Hub, docs/DEPLOYMENT.md.

## 1.5.1
- TUT redesigned to be simple: a slim one-line "Ask TUT" bar on the home page, a small floating shortcut, and a clean `/tut` page (small 3D mask, one input, results in a responsive grid). Removed the large home band, the chat panel and the horizontal card scrollers that overflowed.
- Navbar: search box moves to its own row below `lg` so the header no longer crowds; "Ask TUT" sits with the other links.

## 1.5.0
- **TUT**: AI film guide with a 3D golden-mask avatar. Natural-language (Arabic/English, typed or spoken) requests go to `GET /digitalcontent/semantic-search?query=` and return film cards; "More like this" uses `GET /DigitalContents/{id}/similar?top_k=`.
- Similar productions on production pages now use the real `similar?top_k=` endpoint (no fallback, no assumed endpoints left).
- Removed the assumed-endpoint mechanism and `VITE_ENABLE_ASSUMED_ENDPOINTS`.

## 1.4.0
- Footer shows the running build (`KEME-CIMA v1.4.0 · <date> UTC`). If you do not see it, you are running an older copy.
- Home: "Content before 2000" removed. "Content from the 2000s" = ten `Filter` calls (one per year 2000–2009), never the full catalogue. Verified by `src/features/productions/hooks/requests.test.tsx`.
- Explore: one `Filter` call per page; a year range = one call per year inside 2000..current year.
- Facebook button at the top of login and signup (always visible; needs `VITE_FACEBOOK_APP_ID` to work).
- Community: all four counters (favorites, ratings, watchlist, watched) always shown, lock marks private lists; member page opens from the card; private lists never sign the viewer out.
- Settings: Privacy section (four switches, `PUT /UpdatePrivacySettings`) with a shortcut on the profile page.
- People images read `images[]` or any single image field.
