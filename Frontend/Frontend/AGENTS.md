# AGENTS.md — KEME-CIMA

Instruction manual for any AI coding agent working in this repository. Read it fully before changing code.

## 1. Project overview
KEME-CIMA is an Egyptian cinema, TV and documentary discovery and community platform (discover, rate, review, watchlist, watch history, people, genres, recommendations).
Stack: React 18 + TypeScript (strict) + Vite, React Router 6, Tailwind CSS (token based), Framer Motion, Axios, TanStack Query (server state), Zustand (auth session, theme, toasts/dialogs only), React Hook Form + Zod, i18next (en/ar, RTL), Vitest + Testing Library, Playwright.
The backend is the **EyeSceneAPI** (ASP.NET). The source of truth for the contract is `API-DOCUMENTATION.md` (also summarised in `docs/API_INTEGRATION.md`).

## 2. Architecture rules
- Feature-based: `src/features/<feature>/{api,hooks,components,schemas}`; shared building blocks in `src/shared`; cross-cutting infrastructure in `src/core`; app shell in `src/app`.
- Layers: components -> hooks -> api services -> `core/api/apiClient`. Components never call Axios. Services never import React.
- Server state = TanStack Query only. Zustand is for client-only state (session, theme, toasts, error/confirm dialogs).
- Lazy-load routes in `src/app/router/index.tsx`. Pages are `export default`.
- Do not introduce a second architecture, state library, HTTP client or styling system.

## 3. Coding standards
- TypeScript strict; no `any`; no non-null assertions without a reason.
- Components `PascalCase.tsx`, hooks `useThing.ts`, services `thingApi.ts`, tests `*.test.ts(x)` next to the code.
- Import order: external, `@/core`, `@/shared`, `@/features`, relative. Use the `@/` alias.
- No magic strings: routes -> `ROUTES`, query keys -> `QUERY_KEYS`, storage -> `STORAGE_KEYS`, endpoints -> `API_ENDPOINTS`, enums -> `core/constants`.
- Memoize only when it measurably helps.

## 4. API rules
1. Inspect `API-DOCUMENTATION.md` before touching an integration.
2. Never hardcode URLs; add them to `src/core/api/apiEndpoints.ts` (builders for dynamic routes).
3. Follow backend DTOs exactly (`src/core/types/api.ts`). Keep backend spellings (`/celebirty`, `/Documantries`).
4. Paginated data is `Response<PaginatedResult<T>>`; `get()` unwraps the envelope, so use `.data` for the list.
5. `POST /Rates/add` takes the numeric value as the raw JSON body; `DigitalContentId`/`Review` are query params.
6. Missing endpoint? Do not invent it silently: build the UI so it degrades ("not available yet"), record the needed route, request and response in `docs/API_GAPS.md`, and ask the backend owner. Never fake a success response.
7. Do not change a contract without recording why in `docs/API_INTEGRATION.md`.

## 5. UI rules
- Colors only through tokens in `src/styles/tokens.css` / Tailwind names (`bg-surface`, `text-gold`, ...). Never hardcode hex in components.
- Support dark and light and en/ar. Use logical utilities (`ms-`, `me-`, `ps-`, `start-`, `end-`); add `rtl-flip` to directional icons.
- All UI text via `t('key')`; add keys to BOTH `src/locales/en.json` and `ar.json`. Content from the API is never translated.
- Reuse `Poster`, `ProductionCard`, `Carousel`, `ProductionRail`, `States`, `Modal`, `Pagination` before creating new components.
- Motion: Framer Motion, purposeful, short. `MotionConfig reducedMotion="user"` is already set.
- Every data view needs loading (skeleton), empty and error states.

## 6. Error handling and logging
- All failures normalize to `AppError` (`core/errors`). Mutations surface through the global dialog automatically; pass `meta: { silent: true }` only when the form shows the error inline.
- Never use `alert()`/`confirm()`; use `notify.*` toasts and `confirmAction()`.
- Use `logger` (`core/logging`) — never `console.*` outside it. Never log passwords, tokens or codes (the logger redacts by key, but do not rely on it).
- Never show stack traces or raw backend text to users (validation messages excepted).

## 7. Development workflow
1. Read this file. 2. Inspect the feature folder. 3. Understand existing patterns. 4. Re-read the API docs. 5. Look for reusable components. 6. Implement following conventions. 7. `npm run typecheck`. 8. `npm run lint`. 9. `npm test`. 10. `npm run build`. 11. Update docs (`API_GAPS.md`, `ARCHITECTURE.md`, this file) when behaviour or conventions change.

## 8. Do not
- Rewrite unrelated modules, duplicate functionality, or add abstractions without need.
- Bypass centralized error handling or hardcode UI messages.
- Leave placeholders without documenting them in `docs/API_GAPS.md`.
- Store secrets in the repo; configuration goes through `VITE_*` variables (`.env.example`).

## 9. Deployment
The app ships as one nginx image configured by environment variables (docker/, k8s/, docs/DEPLOYMENT.md). Never bake environment values into the build: read them through ENV in core/constants (runtime window.__ENV__ first). New API routes outside /EyeSceneAPI or new asset paths need a matching location in docker/nginx.conf.template.
