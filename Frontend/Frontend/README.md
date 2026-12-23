# KEME-CIMA

Egyptian cinema, television and documentary discovery platform (React + TypeScript + Vite) for the EyeSceneAPI backend.

## Quick start
```bash
cp .env.example .env      # set VITE_API_HOST to your API host
npm install
npm run dev               # http://localhost:5173
```
| Script | Purpose |
|---|---|
| `npm run typecheck` | TypeScript strict check |
| `npm run lint` | ESLint |
| `npm test` | Vitest unit/component tests |
| `npm run build` | typecheck + production build |
| `npm run e2e` | Playwright smoke tests (`npx playwright install` first) |

## Troubleshooting: "login does nothing" / network error
Every request goes to `VITE_API_HOST` + `/EyeSceneAPI`. Without a `.env` the host defaults to `https://localhost:5001`. Open the browser Network tab: `POST …/EyeSceneAPI/Authentication/Login` should appear. If it shows as failed/blocked, the cause is almost always (1) wrong `VITE_API_HOST` (restart `npm run dev` after editing `.env`), (2) CORS not allowing `http://localhost:5173`, or (3) an untrusted dev certificate (open the API URL once in the browser and accept it, or run `dotnet dev-certs https --trust`). Failed calls are also logged in the console as `API request failed` with the full target URL.

## Configuration
`VITE_API_HOST`, `VITE_API_PREFIX` (default `EyeSceneAPI`), `VITE_API_TIMEOUT_MS`, `VITE_ENABLE_ASSUMED_ENDPOINTS`, `VITE_FACEBOOK_APP_ID` (optional, enables Facebook login). The API must allow CORS from the dev origin.

## TUT, the AI film guide
Type or speak what you feel like watching, in Arabic or English ("عايز فيلم عن الذكاء الاصطناعي"). TUT, a 3D golden-mask guide that follows your cursor, calls the semantic-search API and answers with a grid of matching film cards (with % match when the API provides a score), then offers "More like this" through the similar-productions API. Entry points: a slim bar on the home page, a floating shortcut, the "Ask TUT" menu link, and the `/tut` page. Results are a responsive grid. History is kept for the browser session only.

## What works against the documented API
Everything user-facing in the current `API-DOCUMENTATION.md`: sign in (email or Facebook), register, two-step password reset (6-digit code), change password, token refresh, profile edit, Home (trending, new releases, popular, top rated), Explore (server-side filtering via `/DigitalContents/Filter`), production details with cast and crew, series episodes, awards, people, genres, global search, ratings and reviews, watchlist, watch history, favorites, member directory and public member pages (stats), awards on people and productions, recommendations (derived), dark/light themes, Arabic RTL / English LTR.

## Known limits
Removing a single watchlist/history/favorite item needs an entry id the list endpoints do not return (Clear works); "similar" uses a fallback until the backend adds it; `JwtResponse` and `Crew` shapes are undocumented, so they are parsed defensively. See `docs/API_GAPS.md`.

## Deploy (Docker + Kubernetes)
One image: nginx serves the app, proxies the API on the same origin and rate-limits per IP. Settings are read at start, so no rebuild per environment.
```bash
docker buildx build -t <DOCKERHUB_USER>/keme-cima:1.6.1 --push .
# edit k8s/kustomization.yaml (image), k8s/configmap.yaml (API_UPSTREAM), k8s/ingress.yaml (domain)
kubectl apply -k k8s/
```
Full guide, required information and troubleshooting: `docs/DEPLOYMENT.md`. Single Ubuntu VM on Azure (Docker Compose + automatic HTTPS): `docs/AZURE_VM.md`.

## Docs
`AGENTS.md` (rules for AI agents) · `docs/ARCHITECTURE.md` · `docs/API_INTEGRATION.md` · `docs/API_GAPS.md` · `docs/DESIGN_SYSTEM.md`
