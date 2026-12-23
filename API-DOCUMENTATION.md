# Eye Scene API reference

This document describes active HTTP actions in `EyeScenceApp.API` and the DTOs used by those actions. It excludes commented-out controller actions and routes that only exist as unused constants.

## Base URL and conventions

The shared API prefix is `EyeSceneAPI`. For example:

```text
https://localhost:5001/EyeSceneAPI
```

Unless a route is explicitly noted as an exception, endpoint paths below are relative to that prefix. Configure a client with the deployed API host and the `EyeSceneAPI` prefix; the local HTTPS port is environment-dependent.

- JSON requests use `Content-Type: application/json`; form/file requests use `multipart/form-data`. Let the HTTP client set the multipart boundary.
- JSON property names are camel case. `Guid` values are UUID strings; dates are ISO-8601 strings.
- Enum values in JSON and numeric query parameters are integers. ASP.NET Core model binding may also accept enum names.
- Route matching is case-insensitive, but preserve the listed spelling, including misspellings, for compatibility.
- Unless noted otherwise, successful service results are wrapped in `Response<T>`.
- User-scoped endpoints derive the current user from JWT claims; do not send a user ID unless the endpoint explicitly takes one.

## Authentication

Send a bearer token in the `Authorization` header for protected endpoints:

```http
Authorization: Bearer <access-token>
```

All `/Rates/...`, `/Favorites/...`, `/user/Favorites/...`, `/user/favorites/...`, `/WatchList/...`, `/watched-by-user/...`, and `/digital-content/.../add-to-user-...` actions require authentication. `POST /Authentication/Change-Password`, `POST /Authentication/logout`, and `PUT /UpdatePrivacySettings` also require authentication. The per-user list routes under Rates, Favorites, WatchList, and watched history additionally declare authorization.

Other routes do not declare authorization. Swagger currently displays a global bearer requirement, which does not make every route authenticated. In particular, `POST /Authentication/Refresh-Token` is public.

## Response formats

Typical success and service-error responses use this envelope:

```json
{
  "statusCode": 200,
  "meta": null,
  "succeeded": true,
  "message": null,
  "errors": [],
  "errorsBag": {},
  "data": {}
}
```

The type of `data` is shown in the endpoint tables. A paginated result is nested inside `data`:

```json
{
  "statusCode": 200,
  "meta": null,
  "succeeded": true,
  "message": null,
  "errors": [],
  "errorsBag": {},
  "data": {
    "data": [],
    "currentPage": 1,
    "totalPages": 0,
    "totalCount": 0,
    "meta": null,
    "pageSize": 20,
    "hasPreviousPage": false,
    "hasNextPage": false,
    "messages": [],
    "succeeded": true
  }
}
```

Not every response is enveloped. Email confirmation returns HTML; some controller validation and authorization failures return plain text or an empty body. Check the HTTP status before parsing the body. `Response<T>` failures can include `message`, `errors`, and `errorsBag`; automatic model-validation errors are generally `400` responses with `errorsBag`.

## Shared response DTOs

Response DTOs use camel-case JSON names. This is a contract summary; nullable values may be `null`.

```ts
type ImageDTO = {
  id: string; ownerId: string; url: string; isPrimary: boolean;
};

type GenreDTO = { id: number; name: string; posterUrl: string };

type DigitalContentDTO = {
  id: string; title: string; shortDescription: string;
  countryOfOrigin: Nationality; durationByMinutes: number;
  releaseYear: number; rate: number; ratesCount: number;
  uploadingDate: string; type: string;
  genres: GenreDTO[]; images: ImageDTO[];
};

type MovieDTO = DigitalContentDTO & { revenues: number | null };
type SeriesDTO = DigitalContentDTO & {
  seasonsCount: number; episodesCount: number;
};
type DocumantaryDTO = DigitalContentDTO;

type EpisodeDTO = {
  id: string; images: ImageDTO[]; title: string; shortDescription: string;
  durationByMinutes: number; season: number; episodeNumber: number;
  seriesId: string;
};

type UserDTO = {
  id: string; firstName: string; lastName: string; userName: string;
  email: string; nationality: Nationality; phoneNumber: string; age: number;
  ratesCount: number; watchListCount: number; watchedHistoryCount: number;
  favoritesCount: number; isWatchedHistoryPublic: boolean;
  isWatchListPublic: boolean; isRatingsPublic: boolean;
  isFavoritesPublic: boolean;
};

type RateDTO = {
  id: string; value: number; review: string | null;
  likesCount: number; dislikesCount: number;
  userId: string; userName: string; digitalContentId: string; date: string;
};

type AwardDTO = {
  id: string; name: string; posterUrl: string; awardedDate: string;
  category: string; organization: string;
};

type CelebirtyBaseDTO = {
  id: string; firstName: string; middleName: string | null;
  lastName: string | null; bio: string | null; birthDate: string;
  deathDate: string | null; nationality: string; sex: Gender;
  images: ImageDTO[];
};

type CrewDTO = {
  id: string; firstName: string; middleName: string; lastName: string;
  image: string; role: string; roleName: string | null; displayName: number;
};
```

`DigitalContentAwardDTO` and `CelebirtyAwardDTO` extend `AwardDTO` with relationship fields. `ApplicationAdminDTO` extends `UserDTO`. Celebrity work endpoints return `CelebirtyWorkprojection` objects. Department and role endpoints return domain `Department`/`Role` objects; nested navigation values depend on the result.

## Enums

- `Nationality`: `EGYPT=0`, `UNITED_ARAB_EMIRATES=1`, `SAUDI_ARABIA=2`, `USA=3`, `UK=4`, `NETHERLANDS=5`, `LUXEMBOURG=6`, `LEBANON=7`, `IRELAND=8`, `ISRAEL=9`, `PALESTINE=10`, `FRANCE=11`, `GERMANY=12`, `ITALY=13`, `SPAIN=14`, `SWEDEN=15`, `CANADA=16`, `AUSTRALIA=17`, `JAPAN=18`, `CHINA=19`, `INDIA=20`, `AUSTRIA=21`, `BELGIUM=22`, `BRAZIL=23`, `MEXICO=24`, `RUSSIA=25`, `SUDAN=26`, `SOUTH_AFRICA=27`, `QATAR=28`, `TUNISIA=29`, `NORWAY=30`, `JORDAN=31`, `MALI=32`, `SENEGAL=33`, `IVORY_COAST=34`, `IRAQ=35`, `SWITZERLAND=36`, `CYPRUS=37`, `ARGENTINA=38`, `MOROCCO=39`, `CZECHIA=40`, `CHILE=41`, `COSTA_RICA=42`, `DENMARK=43`, `OTHER=44`.
- `Gender`: `unKnown=0`, `Female=1`, `Male=2`.
- `ReactionType`: `DISLIKE=0`, `LIKE=1`.
- `DigitalContentType`: `Movie=0`, `Series=1`, `Documentary=2`.
- `DigitalContentSortBy`: `Title=0`, `ReleaseYear=1`, `Rate=2`.

## Authentication endpoints

| Method and path | Request | Success response |
|---|---|---|
| `GET /Authentication/Confirm-Email` | Query: `email`, `Code` | HTML body; success: `<h1>Email Confirmed Successfully!</h1>` |
| `POST /Authentication/Login` | JSON: `{ "email": "user@example.com", "password": "..." }` | `JwtResponse` |
| `POST /Authentication/FacebookLogin` | JSON: `{ "accessToken": "..." }` | `JwtResponse` |
| `POST /Authentication/Send-Reset-Code` | JSON: `{ "email": "user@example.com" }` | `bool` |
| `POST /Authentication/Confirm-Reset-Password-Code` | JSON: `{ "email": "user@example.com", "code": "..." }` | `bool` |
| `POST /Authentication/Reset-Password` | JSON: `{ "email": "user@example.com", "code": "...", "newPassword": "..." }` | `bool` |
| `POST /Authentication/Change-Password` | JWT; JSON: `{ "email": "...", "oldPassword": "...", "newPassword": "..." }` | `bool` |
| `POST /Authentication/Refresh-Token` | JSON: `{ "accessToken": "...", "refreshToken": "..." }`; no JWT required | `JwtResponse` |
| `POST /Authentication/logout` | JWT; JSON: `{ "refreshToken": "..." }` | `bool` |

`JwtResponse` contains `accessToken` and `refreshToken` (`userName`, `tokenString`, `expireAt`). Refresh requests use the refresh token string (`data.refreshToken.tokenString`), not the nested object.

## Users

These account endpoints do not require authentication unless stated. Pagination defaults to `pageNumber=1`, `pageSize=20`.

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /User/All-Users` | Query: `pageNumber`, `pageSize` | `PaginatedResult<UserDTO>` |
| `GET /User/All-Admins` | None | `ApplicationAdminDTO[]` |
| `GET /User/{userId}` | Route: user ID string | `UserDTO` |
| `POST /User/Register-User` | JSON `CreateApplicationUserDTO` | User result |
| `PUT /User/Update` | JSON `UpdateUserDTO` | User result |
| `DELETE /User/Delete/{Id}` | Route: GUID-formatted ID | `bool` |
| `PUT /UpdatePrivacySettings` | JWT; JSON `PrivacySettingsDTO` | Privacy update result |

`CreateApplicationUserDTO` includes `firstName`, `lastName`, `nationality`, `age`, `userName`, `phoneNumber`, `email`, and `password`. `UpdateUserDTO` includes `id`, `nationality`, `age`, `userName`, and `phoneNumber`.

`PrivacySettingsDTO`:

```json
{
  "isWatchedHistoryPublic": true,
  "isWatchListPublic": true,
  "isRatingsPublic": true,
  "isFavoritesPublic": true
}
```

The privacy route is an intentional path exception: the current route constant is `UpdatePrivacySettings` and is not prefixed with `/EyeSceneAPI/User`.

## Digital content

The shared `/DigitalContents` routes query movies, series, and documentaries. Paginated actions default to page 1 and size 20; the `All` and search actions reject page numbers below 1 or page sizes outside `1`–`100`.

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /DigitalContents/All` | Query: `pageNumber`, `pageSize` | `PaginatedResult<DigitalContentDTO>` |
| `GET /DigitalContents/{Id}` | Route: content GUID | `DigitalContentDTO` |
| `GET /DigitalContents` | Required query: `searchTerm`; optional `pageNumber`, `pageSize` | `PaginatedResult<DigitalContentDTO>` |
| `GET /DigitalContents/Filter` | Query: `type`, `releaseYear`, `name`, `minRate`, `maxRate`, `sortBy`, `ascending`, `pageNumber`, `pageSize` (all except paging optional) | `PaginatedResult<DigitalContentDTO>` |
| `GET /DigitalContents/{Id}/crew-and-cast` | Route: content GUID | `CrewDTO[]` |
| `GET /DigitalContents/top-rated` | Query: `pageNumber`, `pageSize` | `PaginatedResult<DigitalContentDTO>` |
| `GET /genre/{genreId}/digital-content/top-rated` | Route: genre integer; query: `pageNumber`, `pageSize` | `PaginatedResult<DigitalContentDTO>` |
| `GET /DigitalContents/trending` | Query: `pageNumber`, `pageSize` | `PaginatedResult<DigitalContentDTO>` |
| `GET /DigitalContents/new-realse` | Query: `pageNumber`, `pageSize` | `PaginatedResult<DigitalContentDTO>` |
| `GET /DigitalContents/for-user` | Query: `pageNumber`, `pageSize` | Current action has no populated result body |
| `POST /DigitalContents/{Id}/Add-Genre/{genreId:int}` | Route: content GUID and genre ID | `bool` |
| `DELETE /DigitalContents/{Id}/Remove-Genre/{genreId:int}` | Route: content GUID and genre ID | `bool` |
| `POST /DigitalContents/{Id}/Add-Cast-member/{actorId:GUID}` | Route: content and actor GUIDs | `bool` |
| `DELETE /DigitalContents/{Id}/Remove-Cast-member/{actorId:GUID}` | Route: content and actor GUIDs | `bool` |
| `POST /DigitalContents/{Id}/Add-Crew-member/{crewId:GUID}` | Route: content and crew GUIDs | `bool` |
| `DELETE /DigitalContents/{Id}/Remove-Crew-member/{crewId:GUID}` | Route: content and crew GUIDs | `bool` |
| `POST /DigitalContents/Add-Award` | JSON `AddAwardToDigitalContentRequest`: `{ "digitalContentId": "<guid>", "awardId": "<guid>", "year": 2024 }` | `bool` |
| `DELETE /DigitalContents/{Id}/Remove-Award/{awardId:GUID}` | Route: content and award GUIDs | `bool` |

`DigitalContents/Filter` binds `DigitalContentFilterDTO` properties from query parameters. `type` accepts `Movie`, `Series`, or `Documentary`; `sortBy` accepts `Title`, `ReleaseYear`, or `Rate`. Its default sort is `ReleaseYear`, descending.

## Movies

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /Movies/All` | Query: `pageNumber` (default 1), `pageSize` (default 20) | `PaginatedResult<MovieDTO>` |
| `GET /Movies/{Id}` | Route: movie GUID | `MovieDTO` |
| `GET /Movies/search-By-Title` | Required query: `searchTerm` | `MovieDTO[]` |
| `GET /Movies/Filter-by-country` | Query: `country` (`Nationality`) | `MovieDTO[]` |
| `GET /Movies/Filter-by-release-year` | Query: `year` (1888 through current UTC year + 10) | `MovieDTO[]` |
| `GET /Movies/Top-Rated` | Query: `top_k` (default 20) | `MovieDTO[]` |
| `GET /Movies/orderd-By-Revenues` | Required query: `top_k` | `MovieDTO[]` |
| `GET /Movies/New-Release` | Query: `top_k` (default 10) | `MovieDTO[]` |
| `POST /Movies/Create` | Multipart: `title`, `shortDescription`, `countryOfOrigin`, `durationByMinutes`, `releaseYear`, `poster`; optional `revenues` | `MovieDTO` |
| `PUT /Movies/Update` | Multipart: `id`, `title`, `shortDescription`, `countryOfOrigin`, `durationByMinutes`, `releaseYear`; optional `poster`, `revenues` | `MovieDTO` |
| `DELETE /Movies/Delete/{Id}` | Route: movie GUID | `bool` |

`poster` is a file. `countryOfOrigin` is a `Nationality`; `durationByMinutes` and `releaseYear` are integers; `revenues` is decimal. The movie-cast action is commented out and is not an active endpoint.

## Series and episodes

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /Series/All` | Query: `PageNumber` (default 1), `pageSize` (default 20) | `PaginatedResult<SeriesDTO>` |
| `GET /Series/{Id}` | Route: series GUID | `SeriesDTO` |
| `GET /Series/ByTitle/{title}` | Route: title | `SeriesDTO[]` |
| `GET /Series/{Id}/Episodes` | Route: series GUID | `EpisodeDTO[]` |
| `GET /Series/{Id}/Episodes/{seasonNum}` | Route: series GUID and season number | `EpisodeDTO[]` |
| `GET /Series/TopRated` | Query: `top_k` (default 20) | `SeriesDTO[]` |
| `GET /Series/New-Release-Series` | Query: `top_k` (default 20) | `SeriesDTO[]` |
| `GET /Series/Genre/{genreId:int}` | Route: genre ID | `SeriesDTO[]` |
| `POST /Series/Create` | Multipart `CreateSeriesDTO`: title, description, country, release year, seasons, episodes, poster | `SeriesDTO` |
| `POST /Series/AddEpisode` | Multipart `CreateEpisodeDTO`: title, description, duration, season, episode number, series ID, poster | `EpisodeDTO` |
| `PUT /Series/{Id}/Update` | Multipart `UpdateSeriesDTO` | `SeriesDTO` |
| `PUT /Episode/{Id}/Update` | Multipart `UpdateEpisodeDTO` | `EpisodeDTO` |
| `DELETE /Series/{Id}/Delete` | Route: series GUID | `bool` |
| `DELETE /Episode/{Id}/Delete` | Route: episode GUID | `bool` |

File uploads use `poster`; update forms may omit it. Episode response DTOs expose `images`, not a `poster` property.

## Documentaries

The route spelling is `Documantries`.

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /Documantries/All` | Query: `pageNumber` (default 1), `pageSize` (default 20) | `PaginatedResult<DocumantaryDTO>` |
| `GET /Documantries/{Id}` | Route: documentary GUID | `DocumantaryDTO` |
| `GET /Documantries/search-By-Title` | Required query: `searchTerm` | `DocumantaryDTO[]` |
| `GET /Documantries/Filter-by-country` | Query: `country` (`Nationality`) | `DocumantaryDTO[]` |
| `GET /Documantries/Filter-by-release-year` | Query: `year` | `DocumantaryDTO[]` |
| `GET /Documantries/Top-Rated` | None | `DocumantaryDTO[]` |
| `GET /Documantries/New-Release` | None | `DocumantaryDTO[]` |
| `POST /Documantries/Create` | Multipart: title, description, country, duration, release year, poster | `DocumantaryDTO` |
| `PUT /Documantries/Update` | Multipart: id, title, description, country, duration, release year; optional poster | `DocumantaryDTO` |
| `DELETE /Documantries/Delete/{Id}` | Route: documentary GUID | `bool` |

## Genres

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /Genres/All` | None | `GenreDTO[]` |
| `GET /Genres/{Id:int}` | Route: integer genre ID | `GenreDTO` |
| `GET /Genres/{name}` | Route: genre name | `GenreDTO` |
| `GET /Genres/{genreId}/digital-contents` | Route: genre ID | `PaginatedResult<DigitalContentDTO>` |
| `POST /Genres/Create` | Multipart: `nameAr`, optional `posterUrl` string | `bool` |
| `PUT /Genres/Update` | Multipart: `id`, `name`, optional `posterUrl` string | `bool` |
| `DELETE /Genres/Delete/{Id:int}` | Route: integer genre ID | `bool` |

## Departments and celebrities

The celebrity route prefix is `celebirty`.

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /departments` | None | `Department[]` |
| `GET /departments/{Id}` | Route: department GUID | `Department` |
| `GET /departments/{Id}/roles` | Route: department GUID | `Role[]` |
| `GET /celebirty/{Id}` | Route: celebrity GUID | `CelebirtyBaseDTO` |
| `GET /celebirty/All` | Required query: `DepartmentId` (GUID); optional `pageNumber` (default 1), `pageSize` (default 20) | `PaginatedResult<CelebirtyBaseDTO>` |
| `GET /celebirty/Search-Celebirtys/{name}` | Route: name | `CelebirtyBaseDTO[]` |
| `GET /celebirty/{Id}/Works` | Route: celebrity GUID | `CelebirtyWorkprojection[]` |

Celebrity filtering, awards-by-celebrity under the celebrity route, and celebrity create/update/delete actions are not active routes.

## Awards

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /Awards/All` | None | `AwardDTO[]` |
| `GET /Awards/By-Name/{name}` | Route: award name | `AwardDTO` |
| `GET /Awards/By-Organization/{organizationName}` | Route: organization | `AwardDTO[]` |
| `GET /Awards/By-Category/{category}` | Route: category | `AwardDTO[]` |
| `GET /Awards/DigitalContent/{Id}` | Route: digital-content award GUID | `DigitalContentAwardDTO` |
| `GET /Awards/DigitalContent/All` | None | `DigitalContentAwardDTO[]` |
| `GET /Awards/DigitalContent/By-Content/{digitalContentId}` | Route: content GUID | `DigitalContentAwardDTO[]` |
| `GET /Awards/Celebrity/{Id}` | Route: celebrity-award GUID | `CelebirtyAwardDTO` |
| `GET /Awards/Celebrity/All` | None | `CelebirtyAwardDTO[]` |
| `GET /Awards/Celebrity/By-Celebrity/{celebrityId}` | Route: celebrity GUID | `CelebirtyAwardDTO[]` |
| `POST /Awards/Celebrity/Create` | Multipart: name, category, organization, awarded date, poster | `CelebirtyAwardDTO` |
| `POST /Awards/DigitalContent/Create` | Multipart: name, category, organization, awarded date; optional poster | `DigitalContentAwardDTO` |
| `PUT /Awards/Celebrity/Update` | Multipart: id, name, category, organization, awarded date; optional poster | `CelebirtyAwardDTO` |
| `PUT /Awards/DigitalContent/Update` | Multipart: id, name, category, organization, awarded date; optional poster | `DigitalContentAwardDTO` |
| `POST /Awards/Celebrity/Add-To-Celebrity` | Query: `awardId`, `celebirtyId` (GUIDs), `year` (int); no body | `bool` |
| `POST /Awards/DigitalContent/Add-To-Content` | Query: `awardId`, `digitalContentId` (GUIDs), `year` (int); no body | `bool` |
| `DELETE /Awards/Celebrity/Remove-From-Celebrity` | Query: `awardId`, `celebirtyId` (GUIDs), `year` (int); no body | `bool` |
| `DELETE /Awards/DigitalContent/Remove-From-Content` | Query: `awardId`, `digitalContentId` (GUIDs), `year` (int); no body | `bool` |
| `DELETE /Awards/Celebrity/Delete/{Id}` | Route template uses `{Id}`; action parameter is `awardId` | `bool` |
| `DELETE /Awards/DigitalContent/Delete/{Id}` | Route template uses `{Id}`; action parameter is `awardId` | `bool` |

`POST /DigitalContents/Add-Award` is a separate content-award association route; it takes a JSON body rather than query values.

## Ratings and reviews

Every listed route requires JWT authentication. User IDs for the current-user routes are read from token claims.

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /Rates/{Id}` | Route: rate GUID | `RateDTO` |
| `GET /user/rates` | None | `RateDTO[]` for the current user |
| `GET /Rates/User/{userId}` | Route: user ID string | `RateDTO[]` |
| `GET /digital-Content/{Id}/rates` | Route: content GUID | `RateDTO[]` |
| `POST /Rates/add` | JSON body is a raw number; query: optional `Review`, required `DigitalContentId` | `RateDTO` |
| `PUT /Rates/update` | JSON: `{ "id": "<rate-guid>", "value": 4, "review": "..." }` | `RateDTO` |
| `PUT /Rates/{Id}/react` | Route: rate GUID; query: `reaction` (`0` dislike, `1` like) | `RateDTO` result |
| `PUT /Rates/{Id}/remove-react` | Route: rate GUID | `bool` |
| `DELETE /Rates/{Id}/Delete` | Route: rate GUID | `bool` |

The active create-rate validator accepts values from `0` through `5` and reviews up to 500 characters.

## Favorites

All listed routes require JWT authentication. The current user's ID comes from token claims. List results contain content DTOs, not favorite-entry IDs.

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /user/Favorites/All` | None | `DigitalContentDTO[]` for current user |
| `GET /Favorites/User/{userId}` | Route: user ID string | `DigitalContentDTO[]` |
| `GET /Favorites/IsExistsInFavoritesList` | Query: `digitalContentId` (GUID) | `bool` |
| `POST /digital-content/{Id}/add-to-user-favorites` | Route: content GUID; no body | `bool` |
| `DELETE /Favorites/{Id}/Delete` | Route: favorite-entry GUID; JSON body is also a raw GUID string | `bool` |
| `DELETE /user/favorites/Clear` | None | `bool` |

The single-entry delete needs the favorite-entry ID, which is not included in the favorites content list.

## Watchlist

All listed routes require JWT authentication. The current user's ID comes from token claims. List results contain content DTOs, not watchlist-entry IDs.

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /WatchList` | None | `DigitalContentDTO[]` for current user |
| `GET /WatchList/User/{userId}` | Route: user ID string | `DigitalContentDTO[]` |
| `GET /WatchList/IsExistsInWatchList/{digitalContentId}` | Route: content GUID | `bool` |
| `POST /digital-content/{digitalContentId}/add-to-user-watchlist` | Route: content GUID; no body | `bool` |
| `DELETE /WatchList/{Id}/delete` | Route: watchlist-entry GUID | `bool` |
| `DELETE /WatchList/Clear` | None | `bool` |

The single-entry delete needs the watchlist-entry ID, which is not included in the watchlist content list.

## Watched history

All listed routes require JWT authentication. The current user's ID comes from token claims. The history list contains content DTOs, not watched-entry IDs.

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /watched-by-user` | None | `DigitalContentDTO[]` for current user |
| `GET /watched-by-user/User/{userId}` | Route: user ID string | Watched-history result |
| `POST /digital-content/{digitalContentId}/add-to-user-watched-history` | Route: content GUID; no body | `bool` |
| `DELETE /watched-by-user/{Id}/delete` | Route: watched-history-entry GUID | `bool` |

There is no active clear-history or is-watched endpoint.

## Route caveats and unavailable APIs

- Current routes intentionally include `celebirty`, `Documantries`, `new-realse`, and `orderd-By-Revenues`; do not normalize these names on clients.
- `PUT /UpdatePrivacySettings` is not under the common `EyeSceneAPI` prefix.
- User and media delete templates use `{Id}`, but the corresponding action parameters are named `userId`, `MovieId`, or `documantryId`. Route binding may not populate those values; verify those delete actions against the deployed API before depending on them.
- Award delete templates also use `{Id}`, while the action parameter is named `awardId`. Verify route binding for those actions.
- `GET /DigitalContents/for-user` currently does not return a populated recommendation result.
- There is no active `/DigitalContents/{id}/similar` route.
- No notification controller, notification DTO, or notification endpoint is present in the current API source.
- No response DTO exposes favorite, watchlist, or watched-history entry IDs in the associated content list.
