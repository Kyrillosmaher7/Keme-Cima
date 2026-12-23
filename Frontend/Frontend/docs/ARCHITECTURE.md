# Architecture

```
Presentation   pages, components, layouts          (src/app, src/features/*/components, src/shared)
Feature        hooks, query logic, schemas          (src/features/*/hooks, schemas)
Infrastructure api services, axios, storage, log    (src/features/*/api, src/core)
Backend        EyeSceneAPI
```

## Folder map
- `src/app` — router (lazy routes, guards), providers (QueryClient, MotionConfig, dialogs), layouts (navbar, footer, page transitions).
- `src/core` — `api` (client, endpoints, assumed gateway), `auth` (session store), `errors` (AppError, error store/handler), `logging`, `localization`, `theme`, `constants`, `hooks`, `utilities`, `types`.
- `src/features` — one folder per domain; each owns `api/`, `hooks/`, `components/`, and `schemas/` where needed.
- `src/shared` — `ui`, `cards`, `carousels`, `dialogs`, `feedback`, `components`.

## Data flow
Component -> hook (TanStack Query) -> `*Api` service -> `apiClient` (Axios) -> backend. `get()`/`send()` unwrap `Response<T>` and convert `succeeded:false` to `AppError`.

## Errors
Axios interceptor: attaches JWT, one refresh attempt on 401 (assumed refresh endpoint), clears the session and redirects on failure, normalizes every failure to `AppError`.
- Queries show inline `ErrorState`; only connectivity failures open the global dialog.
- Mutations open the global dialog unless `meta.silent`.
- Render errors: `ErrorBoundary` (app level and per route).
Dialogs are de-duplicated for 4 seconds.

## Session
JWT in the `Authorization` header (no cookie flow in the API). Stored in `sessionStorage` by default, `localStorage` when "remember me" is ticked; never logged. Identity is read from JWT claims for UI only; the server always derives the user from the token.

## Theming and i18n
Tokens are RGB triplets in `tokens.css`, consumed by Tailwind (`rgb(var(--x) / <alpha>)`). `data-theme` and `dir` are set by an inline script before first paint (no flash). Language and theme persist in `localStorage`.

## Testing
Vitest + Testing Library for units/components (`npm test`). Playwright smoke specs in `e2e/` (`npm run e2e`, needs `npx playwright install`).
