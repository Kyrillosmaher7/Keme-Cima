# API integration

Base: `{VITE_API_HOST}/{VITE_API_PREFIX}` (default prefix `EyeSceneAPI`). All paths live in `src/core/api/apiEndpoints.ts`.

## Conventions
- JSON envelope `Response<T>`; paginated lists are `Response<PaginatedResult<T>>` (list at `data.data` after unwrap — services return `PaginatedResult`, use `.data`).
- Errors vary (string, empty body, ASP.NET validation, envelope) — `normalizeError` keys off HTTP status first.
- Misspelled backend routes are intentional: `/celebirty/*`, `/Documantries/*`.
- `POST /Rates/add`: body is the raw number; `DigitalContentId` and `Review` are query params.
- JWT required: Rates, Favorites, WatchList, WatchedByUser. Guests cannot read reviews (backend decision, flagged in API_GAPS).

## Feature to endpoint map
| Feature | Endpoints |
|---|---|
| Auth | `POST /Authentication/Login {email,password}`, `POST /User/Register-User`, `POST /Authentication/Send-Reset-Code`, `POST /Authentication/Confirm-Reset-Password-Code`, `POST /Authentication/Reset-Password {email,newPassword}`, `POST /Authentication/Change-Password {email,oldPassword,newPassword}`, `POST /Authentication/Refresh-Token {accessToken,refreshToken}`, `POST /Authentication/FacebookLogin {accessToken}`, `POST /Authentication/logout {refreshToken}` |
| Home rails | `/DigitalContents/trending`, `/DigitalContents/new-realse`, `/Movies/Top-Rated?top_k`, `/Series/TopRated?top_k`, `/Documantries/Top-Rated`, `/DigitalContents/top-rated`; "Content before 2000" (all types, releaseYear < 2000), recently added and hidden gems are derived from the full `/DigitalContents/All` catalogue (memoized, up to 1000 items) |
| Explore | `/DigitalContents` (search), `/DigitalContents/top-rated`, `/DigitalContents/All`, `/Genres/{id}/digital-contents`; type/year/rating filters and other sorts run client-side |
| Details | `/DigitalContents/{id}` + `/Movies/{id}` or `/Series/{id}` or `/Documantries/{id}`, `/DigitalContents/{id}/crew-and-cast`, `/Series/{id}/Episodes[/{season}]` (episode `poster` is an Image object), `/Awards/DigitalContent/By-Content/{id}`, `/digital-Content/{id}/rates` |
| People | `/departments`, `/celebirty/All?DepartmentId=`, `/celebirty/{id}`, `/celebirty/{id}/Works`, `/celebirty/Search-Celebirtys/{name}`, `/Awards/Celebrity/By-Celebrity/{id}` |
| Genres | `/Genres/All`, `/Genres/{id}`, `/Genres/{id}/digital-contents` |
| Lists | Watchlist, watched history and favorites: list, add, delete by entry id, clear (`/user/favorites/Clear`, `/WatchList/Clear`) |
| Reviews | `/Rates/add`, `/Rates/update`, `/Rates/{id}/react`, `/Rates/{id}/remove-react`, `/Rates/{id}/Delete`, `/user/rates` |
| Community | `GET /User/All-Users`, `GET /User/{id}` (+ assumed `/User/{id}/favorites|rates|watched-history`) |
| Awards | `/Awards/DigitalContent/By-Content/{id}`, `/Awards/Celebrity/By-Celebrity/{id}` (shown on production and person pages) |
| Profile | `GET /User/{id}`, `PUT /User/Update {id,firstName,lastName,nationality,age,userName,phoneNumber}` |

## Derived data (not faked)
Classics, recently added, hidden gems, similar (until `/similar` exists) and recommendations (`for-user` returns an empty body) are computed from real endpoints; the Home footnote says so.
