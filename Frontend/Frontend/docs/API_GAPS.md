# API gaps and frontend follow-up

The full backend contract is in [API-DOCUMENTATION.md](../API-DOCUMENTATION.md). This page lists what is still missing from the backend and how the frontend copes.

## Still assumed / not implemented by the backend
Nothing. Every route the frontend calls is documented or confirmed by the backend owner.

`GET /DigitalContents/for-user` now serves hybrid recommendations; title visits are sent to `POST /digital-content/{id}/track-click`.

## Confirm with the backend (response shapes are not in the API reference)
| Route | What the frontend assumes | Tolerance |
|---|---|---|
| `GET /DigitalContents/{id}/similar?top_k=N` | `top_k` = number of items returned; list of productions | Plain array, paginated `{ data: [] }`, `{ items }` or rows wrapping `digitalContent` + `score`/`similarity` are all accepted (`normalizeContentList`). |
| `GET /digitalcontent/semantic-search?query=` (TUT) | Arabic/English text in `query`; list of productions, optionally with a similarity score (0–1 or 0–100 → shown as "% match") | Same tolerant parsing. If the route 404s, `/DigitalContents/semantic-search` is tried once. Only `query` is sent: tell us if a `top_k`/paging parameter exists. |

## Resolved since the previous version
- **Similar productions** and **semantic search** are real endpoints; the assumed-endpoint mechanism was removed.
- **Server-side catalogue filtering**: Explore uses `GET /DigitalContents/Filter` (type, genre, title, min rating, exact year, sort by title/year/rate, paging). Nothing reads the whole catalogue any more.
- **Other members' lists**: `GET /Favorites/User/{id}`, `/Rates/User/{id}`, `/WatchList/User/{id}`, `/watched-by-user/User/{id}` are wired (JWT required; shown only when the owner's `is*Public` flag is true). The old assumed `/User/{id}/...` URLs were removed.
- **Privacy settings**: `PUT /UpdatePrivacySettings` is called at the host root (tries the `EyeSceneAPI`-prefixed path if the root returns 404). Editable in Settings.
- Facebook login/signup, registration fields, password reset with `code`, rating range 0–5 and review length 500 are implemented as documented.

## How filters map (and their limits)
The catalogue holds releases from **2000 to the current year**; year queries are clamped to that window (`CATALOGUE_YEARS` in `core/constants`).
| UI | Request |
|---|---|
| Type / genre / title / min rating | `Type`, `GenreId`, `Name`, `MinRate` |
| Sort: top rated / newest / oldest / title | `SortBy` + `Ascending` |
| One exact year (from = to) | `ReleaseYear`, a single request |
| Year **range** | The API has only an exact year, so one small parallel request per year in the range (at most ~27), each sorted by the chosen sort and limited to its best 100; merged and paged in the browser. Nothing else is read. |
| Home "Content from the 2000s" | One request per year 2000–2009 (6 best rated each), merged. Edit `EARLY_CONTENT` to change the window. |
| Home hidden gems | One `Filter` request (min rating 70 % of the scale, 100 items) then the fewest-ratings half. |
| Home recently added | One `/DigitalContents/All` page of 100 sorted by `uploadingDate`. |
The "most rated" sort was removed from Explore because neither `Filter` nor any endpoint can sort by number of ratings.
Backend wish list: `MinYear`/`MaxYear` and `SortBy=RatesCount` on `Filter`, plus a country filter.

## Remaining backend capability gaps
| Gap | Frontend impact |
|---|---|
| Favorites, watchlist and history lists return content DTOs without entry IDs | Single-item removal is disabled (clear-all works for favorites and watchlist; history has no clear). |
| No watched date in history | History cannot sort by watch date. |
| No "is watched" check | Derived from the cached history list. |
| No backdrop, trailer, original title, long overview or popularity | Views degrade gracefully. |
| No genre description or production count | Count is shown on the genre page only. |
| `/UpdatePrivacySettings` is outside the `EyeSceneAPI` prefix | Handled by the root-then-prefix attempt; fixing the route is recommended. |

## Backend observations
- `GET /User/{id}` and `GET /User/All-Users` expose email and phone for every user; the frontend never displays them for other members. Consider removing them from public DTOs.
- Private-list routes answer with an unauthorized response; the frontend gates by the privacy flag first and never signs the viewer out on that response.
- Image URLs: the frontend resolves relative paths against the API host, strips a leading `wwwroot/`, upgrades `http` to `https` for the API host, and retries once under the `EyeSceneAPI` prefix. Failed images are logged in the console (`image failed`) with every URL tried.
- Misspelled routes are part of the contract: `celebirty`, `Documantries`, `new-realse`, `orderd-By-Revenues`.
