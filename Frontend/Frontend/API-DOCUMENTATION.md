# EyeScene API

This reference describes the active routes and request/response contracts in `EyeScenceApp.API`. It is based on the controllers and DTOs in the repository; commented-out actions and route constants without an active controller action are not API endpoints.

## Base URL and frontend configuration

The API route prefix is `EyeSceneAPI`. The frontend combines the host and prefix:

```text
https://localhost:5001/EyeSceneAPI
```

Configure the frontend through its environment file:

```dotenv
VITE_API_HOST=https://localhost:5001
VITE_API_PREFIX=EyeSceneAPI
VITE_API_TIMEOUT_MS=15000
```

All paths below are relative to that base URL except the explicitly noted `PUT /UpdatePrivacySettings`, which is currently routed at the host root. The API redirects HTTP requests to HTTPS. The current backend CORS policy allows any origin, method, and header.

## Request conventions

- JSON requests use `Content-Type: application/json`; JSON responses use camel-case property names.
- Upload/create/update actions that accept files use `multipart/form-data`. Let the browser or HTTP library set the multipart boundary.
- `Guid` values are UUID strings. `DateTime` values are ISO-8601 date-time strings.
- Enum values in JSON are integers unless otherwise specified. Query/form model binding also accepts enum names.
- Query and route parameter names below are the backend names. ASP.NET Core route matching is case-insensitive.
- Actions for the current user's lists take the user ID from JWT claims. The public-list routes containing `/User/{userId}` use the target user ID in the path and apply that user's privacy setting.

## Authentication and authorization

Send a JWT as `Authorization: Bearer <accessToken>` for protected routes. The following controller actions require authentication:

- Every `/Rates/...` action, plus `GET /user/rates` and `GET /digital-Content/{Id}/rates`.
- Every `/Favorites/...`, `/user/Favorites/...`, and `/user/favorites/...` action.
- Every `/WatchList/...` action.
- Every `/watched-by-user/...` action.
- `POST /Authentication/Change-Password` and `POST /Authentication/logout`.

Other routes do not declare `[Authorize]`. In particular, `/Authentication/Refresh-Token` is public even though its Swagger description says otherwise. Swagger currently displays a global bearer requirement; that display does not mean every endpoint enforces authorization.

## Response envelope

Most actions return `Response<T>`:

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

The `data` value is the result type listed for each endpoint. `statusCode` mirrors the HTTP status. For failed responses, check the HTTP status and `succeeded`; `message`, `errors`, and `errorsBag` may contain details.

Paginated actions return `Response<PaginatedResult<T>>`; after unwrapping `Response<T>`, the items are in `data`:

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

Not every error uses this envelope. Model-validation failures are usually `400` with a `Response<bool>` and `errorsBag`; exceptions are returned as `Response<string>` with an appropriate error status. Some manually returned `BadRequest` responses and authorization failures may instead be plain text or have no envelope. Handle errors using the HTTP status first.

## Shared response types

These are the DTO shapes returned by the API (not database entity shapes). All field names are camel case.

```ts
type Image = {
  id: string;
  ownerId: string;
  url: string;
  isPrimary: boolean;
};

type Genre = { id: number; name: string; posterUrl: string };

type DigitalContent = {
  id: string;
  title: string;
  shortDescription: string;
  countryOfOrigin: number; // Nationality
  durationByMinutes: number;
  releaseYear: number;
  rate: number;
  ratesCount: number;
  uploadingDate: string;
  type: string; // e.g. "Movie", "Series", "Documentary"
  genres: Genre[];
  images: Image[];
};

type Movie = DigitalContent & { revenues: number | null };
type Series = DigitalContent & { seasonsCount: number; episodesCount: number };
type Documentary = DigitalContent;

type Episode = {
  id: string;
  images: Image[];
  title: string;
  shortDescription: string;
  durationByMinutes: number;
  season: number;
  episodeNumber: number;
  seriesId: string;
};

type User = {
  id: string;
  firstName: string;
  lastName: string;
  userName: string;
  email: string;
  nationality: number; // Nationality
  phoneNumber: string;
  age: number;
  ratesCount: number;
  watchListCount: number;
  watchedHistoryCount: number;
  favoritesCount: number;
  isWatchedHistoryPublic: boolean;
  isWatchListPublic: boolean;
  isRatingsPublic: boolean;
  isFavoritesPublic: boolean;
};

type PrivacySettings = {
  isWatchedHistoryPublic: boolean;
  isWatchListPublic: boolean;
  isRatingsPublic: boolean;
  isFavoritesPublic: boolean;
};

type Rate = {
  id: string;
  value: number;
  review: string | null;
  likesCount: number;
  dislikesCount: number;
  userId: string;
  userName: string;
  digitalContentId: string;
  date: string;
};

type Award = {
  id: string;
  name: string;
  posterUrl: string;
  awardedDate: string;
  category: string;
  organization: string;
};

type Celebrity = {
  id: string;
  firstName: string;
  middleName: string | null;
  lastName: string | null;
  bio: string | null;
  birthDate: string;
  deathDate: string | null;
  nationality: string;
  sex: number; // Gender
  images: Image[];
};

type CrewMember = {
  id: string;
  firstName: string;
  middleName: string;
  lastName: string;
  image: string;
  role: string;
  roleName: string | null;
  displayName: number;
};

type CelebrityWork = {
  id: string;
  digitalContentId: string;
  digitalContentTitle: string;
  workRate: number;
  posterUrl: string | null;
  celebirtyId: string;
  role: string;
};

type Department = { id: string; name: string; roles: Role[] };
type Role = {
  id: string;
  name: string;
  departmentId: string;
  department: Department | null;
  worksOn: object[];
};
```

`DigitalContentAward` and `CelebirtyAward` use the `Award` fields. `ApplicationAdminDTO` uses the `User` fields. Department/role endpoints return entity results with navigation properties; nested data depends on the query. `CrewMember` is the backend `CrewDTO` returned by crew-and-cast.

### Enum values

`Nationality` is: `EGYPT=0`, `UNITED_ARAB_EMIRATES=1`, `SAUDI_ARABIA=2`, `USA=3`, `UK=4`, `NETHERLANDS=5`, `LUXEMBOURG=6`, `LEBANON=7`, `IRELAND=8`, `ISRAEL=9`, `PALESTINE=10`, `FRANCE=11`, `GERMANY=12`, `ITALY=13`, `SPAIN=14`, `SWEDEN=15`, `CANADA=16`, `AUSTRALIA=17`, `JAPAN=18`, `CHINA=19`, `INDIA=20`, `AUSTRIA=21`, `BELGIUM=22`, `BRAZIL=23`, `MEXICO=24`, `RUSSIA=25`, `SUDAN=26`, `SOUTH_AFRICA=27`, `QATAR=28`, `TUNISIA=29`, `NORWAY=30`, `JORDAN=31`, `MALI=32`, `SENEGAL=33`, `IVORY_COAST=34`, `IRAQ=35`, `SWITZERLAND=36`, `CYPRUS=37`, `ARGENTINA=38`, `MOROCCO=39`, `CZECHIA=40`, `CHILE=41`, `COSTA_RICA=42`, `DENMARK=43`, `OTHER=44`.

`Gender`: `unKnown=0`, `Female=1`, `Male=2`. `ReactionType`: `DISLIKE=0`, `LIKE=1`.

Digital-content filtering uses these query enums:

```ts
enum DigitalContentType { Movie = 0, Series = 1, Documentary = 2 }
enum DigitalContentSortBy { Title = 0, ReleaseYear = 1, Rate = 2 }
```

## Endpoints

### Authentication

| Method and path | Request | Success `data` / response |
|---|---|---|
| `GET /Authentication/Confirm-Email` | Query: `email`, `Code` | HTML, not JSON. Body is `<h1>Email Confirmed Successfully!</h1>` on success or `<h1>Invalid or Expired Confirmation Email!</h1>` on failure. |
| `POST /Authentication/Login` | JSON: `{ "email": "user@example.com", "password": "..." }` | `JwtResponse` |
| `POST /Authentication/FacebookLogin` | JSON: `{ "accessToken": "<Facebook access token>" }` | `JwtResponse` |
| `POST /Authentication/Send-Reset-Code` | JSON: `{ "email": "user@example.com" }` | `boolean` |
| `POST /Authentication/Confirm-Reset-Password-Code` | JSON: `{ "email": "user@example.com", "code": "..." }` | `boolean` |
| `POST /Authentication/Reset-Password` | JSON: `{ "email": "user@example.com", "code": "...", "newPassword": "..." }` | `boolean` |
| `POST /Authentication/Change-Password` | JWT required. JSON: `{ "email": "...", "oldPassword": "...", "newPassword": "..." }` | `boolean` |
| `POST /Authentication/Refresh-Token` | No JWT required. JSON: `{ "accessToken": "...", "refreshToken": "..." }` | `JwtResponse` |
| `POST /Authentication/logout` | JWT required. JSON: `{ "refreshToken": "..." }` | `boolean` |

`JwtResponse`:

```json
{
  "accessToken": "<JWT>",
  "refreshToken": {
    "userName": "user",
    "tokenString": "<refresh token>",
    "expireAt": "2026-01-01T00:00:00Z"
  }
}
```

`Refresh-Token` takes the refresh-token string in its top-level `refreshToken` field, not the nested object returned in `JwtResponse`. The frontend must pass `data.refreshToken.tokenString`. Registration confirmation uses the email link/query values above; a failed confirmation is returned as HTML content.

### Users

The user retrieval, registration, profile-update, and delete actions do not declare controller-level authorization. The privacy-settings action is the exception and requires a JWT.

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /User/All-Users` | Query: `pageNumber` (default `1`), `pageSize` (default `20`) | `PaginatedResult<User>` |
| `GET /User/All-Admins` | None | `ApplicationAdminDTO[]` (`User` fields) |
| `GET /User/{userId}` | Route: `userId` (string user ID) | `User` or `null` |
| `POST /User/Register-User` | JSON `CreateApplicationUserDTO`; see below | `User` or `null` |
| `PUT /User/Update` | JSON `UpdateUserDTO`; see below | `User` or `null` |
| `DELETE /User/Delete/{Id}` | Route template requires a GUID | `boolean`; see route-binding issue below |
| `PUT /UpdatePrivacySettings` | JWT required. JSON `PrivacySettings`; updates the current user's settings. This route is at the host root, outside the `EyeSceneAPI` prefix. | `PrivacySettings` |

Registration request:

```json
{
  "firstName": "Jane",
  "lastName": "Doe",
  "nationality": 0,
  "age": 25,
  "userName": "jane",
  "phoneNumber": "+201234567890",
  "email": "jane@example.com",
  "password": "at-least-6-characters"
}
```

The active validator requires first and last names, a valid nationality, age `1`–`120`, username, a phone number matching `^\+?\d{10,15}$`, a valid email, and a password of at least 6 characters. Update uses `{ "id", "firstName", "lastName", "nationality", "age", "userName", "phoneNumber" }`.

The privacy settings request and response shape is:

```json
{
  "isWatchedHistoryPublic": true,
  "isWatchListPublic": true,
  "isRatingsPublic": true,
  "isFavoritesPublic": true
}
```

`PUT /UpdatePrivacySettings` has an unprefixed route in the current controller. Call it at the API host root, not under `/EyeSceneAPI`, unless the route is corrected in the backend.

### Digital content

The `/DigitalContents` routes operate across movies, series, and documentaries. Pagination defaults to `pageNumber=1`, `pageSize=20`; these actions reject page numbers below 1 or page sizes outside `1`–`100`.

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /DigitalContents/All` | Query: `pageNumber`, `pageSize` | `PaginatedResult<DigitalContent>` |
| `GET /DigitalContents/{Id}` | Route: `Id` (GUID) | `DigitalContent` |
| `GET /DigitalContents` | Required query: `searchTerm`; optional `pageNumber`, `pageSize` | `PaginatedResult<DigitalContent>` |
| `GET /DigitalContents/Filter` | Optional filter query fields below; `pageNumber` (default `1`), `pageSize` (default `20`) | `PaginatedResult<DigitalContent>` |
| `GET /DigitalContents/{Id}/crew-and-cast` | Route: `Id` (GUID) | `CrewMember[]` |
| `GET /DigitalContents/top-rated` | Query: `pageNumber`, `pageSize` | `PaginatedResult<DigitalContent>` |
| `GET /genre/{genreId}/digital-content/top-rated` | Route: `genreId` (int); query: `pageNumber`, `pageSize` | `PaginatedResult<DigitalContent>` |
| `GET /DigitalContents/trending` | Query: `pageNumber`, `pageSize` | `PaginatedResult<DigitalContent>` |
| `GET /DigitalContents/new-realse` | Query: `pageNumber`, `pageSize` | `PaginatedResult<DigitalContent>` |
| `GET /DigitalContents/for-user` | Query parameters exist (`pageNumber`, `pageSize`) but are currently unused | Empty `200 OK` body; not a recommendation result |
| `POST /DigitalContents/{Id}/Add-Genre/{genreId}` | Route: `Id` (GUID), `genreId` (bound as byte) | `boolean` |
| `DELETE /DigitalContents/{Id}/Remove-Genre/{genreId}` | Route: `Id` (GUID), `genreId` (bound as byte) | `boolean` |
| `POST /DigitalContents/{Id}/Add-Cast-member/{actorId}` | Route: `Id`, `actorId` (GUIDs) | `boolean` |
| `DELETE /DigitalContents/{Id}/Remove-Cast-member/{actorId}` | Route: `Id`, `actorId` (GUIDs) | `boolean` |
| `POST /DigitalContents/{Id}/Add-Crew-member/{crewId}` | Route: `Id`, `crewId` (GUIDs) | `boolean` |
| `DELETE /DigitalContents/{Id}/Remove-Crew-member/{crewId}` | Route: `Id`, `crewId` (GUIDs) | `boolean` |
| `POST /DigitalContents/Add-Award` | JSON: `{ "digitalContentId": "<guid>", "awardId": "<guid>", "year": 2024 }` | `boolean` |
| `DELETE /DigitalContents/{Id}/Remove-Award/{awardId}` | Route: `Id`, `awardId` (GUIDs) | `boolean` |

Filter query fields are all optional and may be combined:

| Query field | Type | Behavior/default |
|---|---|---|
| `Type` | `DigitalContentType` name or integer | Filter to `Movie`, `Series`, or `Documentary` |
| `GenreId` | Integer | Exact Genre match |
| `ReleaseYear` | Integer | Exact release-year match |
| `Name` | String | Substring match against title |
| `MinRate` | Number | Minimum rating, inclusive |
| `MaxRate` | Number | Maximum rating, inclusive |
| `SortBy` | `DigitalContentSortBy` name or integer | `ReleaseYear` (default); available: `Title`, `ReleaseYear`, `Rate` |
| `Ascending` | Boolean | `false` (descending) |
| `pageNumber` | Integer | `1` |
| `pageSize` | Integer | `20` |

Example: `/DigitalContents/Filter?Type=Movie&ReleaseYear=2024&MinRate=3&MaxRate=5&SortBy=Rate&Ascending=false&pageNumber=1&pageSize=20`. Unlike the other paginated digital-content actions, this filter action currently does not explicitly reject invalid page values or page sizes.

### Movies

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /Movies/All` | Query: `pageNumber` (default `1`), `pageSize` (default `20`) | `PaginatedResult<Movie>` |
| `GET /Movies/{Id}` | Route: `Id` (GUID) | `Movie` |
| `GET /Movies/search-By-Title` | Required query: `searchTerm` | `Movie[]` |
| `GET /Movies/Filter-by-country` | Query: `country` (`Nationality`) | `Movie[]` |
| `GET /Movies/Filter-by-release-year` | Query: `year` (valid range: 1888 through current UTC year + 10) | `Movie[]` |
| `GET /Movies/Top-Rated` | Query: `top_k` (default `20`) | `Movie[]` |
| `GET /Movies/orderd-By-Revenues` | Required query: `top_k` | `Movie[]` |
| `GET /Movies/New-Release` | Query: `top_k` (default `10`) | `Movie[]` |
| `POST /Movies/Create` | Multipart: `title`, `shortDescription` (strings), `countryOfOrigin` (`Nationality`), `durationByMinutes`, `releaseYear` (integers), `poster` (file), optional `revenues` (decimal) | `Movie` |
| `PUT /Movies/Update` | Multipart: `id` (GUID), `title`, `shortDescription` (strings), `countryOfOrigin` (`Nationality`), `durationByMinutes`, `releaseYear` (integers), optional `poster` (file), optional `revenues` (decimal) | `Movie` |
| `DELETE /Movies/Delete/{Id}` | Route template requires a GUID; see route-binding issue below | `boolean` |

### Series and episodes

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /Series/All` | Query: `PageNumber` (default `1`), `pageSize` (default `20`) | `PaginatedResult<Series>` |
| `GET /Series/{Id}` | Route: `Id` (GUID) | `Series` |
| `GET /Series/ByTitle/{title}` | Route: `title` | `Series[]` |
| `GET /Series/{Id}/Episodes` | Route: `Id` (series GUID) | `Episode[]` |
| `GET /Series/{Id}/Episodes/{seasonNum}` | Route: `Id` (series GUID), `seasonNum` (integer >= 1) | `Episode[]` |
| `GET /Series/TopRated` | Query: `top_k` (default `20`) | `Series[]` |
| `GET /Series/New-Release-Series` | Query: `top_k` (default `20`) | `Series[]` |
| `GET /Series/Genre/{genreId}` | Route: `genreId` (bound as byte) | `Series[]` |
| `POST /Series/Create` | Multipart: `title`, `shortDescription` (strings), `countryOfOrigin` (`Nationality`), `releaseYear`, `seasonsCount`, `episodesCount` (integers), `poster` (file) | `Series` |
| `POST /Series/AddEpisode` | Multipart: `title`, `shortDescription` (strings), `durationByMinutes`, `season`, `episodeNumber` (integers), `seriesId` (GUID), `poster` (file) | `Episode` |
| `PUT /Series/{Id}/Update` | Multipart: `id` (GUID), `title`, `shortDescription` (strings), `countryOfOrigin` (`Nationality`), `durationByMinutes`, `releaseYear`, `seasonsCount`, `episodesCount` (integers), optional `poster` (file) | `Series` |
| `PUT /Episode/{Id}/Update` | Multipart: `id`, `seriesId` (GUIDs), `title`, `shortDescription` (strings), `durationByMinutes`, `season`, `episodeNumber` (integers), optional `poster` (file) | `Episode` |
| `DELETE /Series/{Id}/Delete` | Route: `Id` (series GUID) | `boolean` |
| `DELETE /Episode/{Id}/Delete` | Route: `Id` (episode GUID) | `boolean` |

Episode responses expose `images: Image[]`; the DTO has no `poster` response property.

### Documentaries

The controller uses the misspelled route segment `Documantries`.

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /Documantries/All` | Query: `pageNumber` (default `1`), `pageSize` (default `20`) | `PaginatedResult<Documentary>` |
| `GET /Documantries/{Id}` | Route: `Id` (GUID) | `Documentary` |
| `GET /Documantries/search-By-Title` | Required query: `searchTerm` | `Documentary[]` |
| `GET /Documantries/Filter-by-country` | Query: `country` (`Nationality`) | `Documentary[]` |
| `GET /Documantries/Filter-by-release-year` | Query: `year` (valid range: 1888 through current UTC year + 10) | `Documentary[]` |
| `GET /Documantries/Top-Rated` | None | `Documentary[]` |
| `GET /Documantries/New-Release` | None | `Documentary[]` |
| `POST /Documantries/Create` | Multipart: `title`, `shortDescription` (strings), `countryOfOrigin` (`Nationality`), `durationByMinutes`, `releaseYear` (integers), `poster` (file) | `Documentary` |
| `PUT /Documantries/Update` | Multipart: `id` (GUID), `title`, `shortDescription` (strings), `countryOfOrigin` (`Nationality`), `durationByMinutes`, `releaseYear` (integers), optional `poster` (file) | `Documentary` |
| `DELETE /Documantries/Delete/{Id}` | Route template requires a GUID; see route-binding issue below | `boolean` |

### Genres

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /Genres/All` | None | `Genre[]` |
| `GET /Genres/{Id:int}` | Route: integer genre ID | `Genre` |
| `GET /Genres/{name}` | Route: genre name | `Genre` |
| `GET /Genres/{genreId}/digital-contents` | Route: `genreId` (int); extra query parameters are not consumed by this action | `PaginatedResult<DigitalContent>` |
| `POST /Genres/Create` | Multipart form: `nameAr`, optional `posterUrl` (string URL; no image upload field) | `boolean` |
| `PUT /Genres/Update` | Multipart form: `id`, `name`, optional `posterUrl` (string URL) | `boolean` |
| `DELETE /Genres/Delete/{Id:int}` | Route: integer genre ID | `boolean` |

### Celebrities and departments

The celebrity route prefix is spelled `celebirty`.

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /departments` | None | `Department[]` |
| `GET /departments/{Id}` | Route: department GUID | `Department` |
| `GET /departments/{Id}/roles` | Route: department GUID | `Role[]` |
| `GET /celebirty/{Id}` | Route: celebrity GUID | `Celebrity` |
| `GET /celebirty/All` | Required query: `DepartmentId` (GUID); optional `pageNumber` (default `1`), `pageSize` (default `20`) | `PaginatedResult<Celebrity>` |
| `GET /celebirty/Search-Celebirtys/{name}` | Route: `name` | `Celebrity[]` |
| `GET /celebirty/{Id}/Works` | Route: celebrity GUID | `CelebrityWork[]` |

Celebrity filtering, awards-by-celebrity under the celebrity route, and celebrity create/update/delete actions are not active controller routes.

### Awards

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /Awards/All` | None | `Award[]` |
| `GET /Awards/By-Name/{name}` | Route: `name` | `Award` |
| `GET /Awards/By-Organization/{organizationName}` | Route: `organizationName` | `Award[]` |
| `GET /Awards/By-Category/{category}` | Route: `category` | `Award[]` |
| `GET /Awards/DigitalContent/{Id}` | Route: award GUID | `DigitalContentAward` |
| `GET /Awards/DigitalContent/All` | None | `DigitalContentAward[]` |
| `GET /Awards/DigitalContent/By-Content/{digitalContentId}` | Route: content GUID | `DigitalContentAward[]` |
| `GET /Awards/Celebrity/{Id}` | Route: award GUID | `CelebirtyAward` |
| `GET /Awards/Celebrity/All` | None | `CelebirtyAward[]` |
| `GET /Awards/Celebrity/By-Celebrity/{celebrityId}` | Route: celebrity GUID | `CelebirtyAward[]` |
| `POST /Awards/Celebrity/Create` | Multipart: `name`, `category`, `organization` (strings), `awardedDate` (date-time), `poster` (file) | `CelebirtyAward` |
| `POST /Awards/DigitalContent/Create` | Multipart: `name`, `category`, `organization` (strings), `awardedDate` (date-time), optional `poster` (file) | `DigitalContentAward` |
| `PUT /Awards/Celebrity/Update` | Multipart: `id` (GUID), `name`, `category`, `organization` (strings), `awardedDate` (date-time), optional `poster` (file) | `CelebirtyAward` |
| `PUT /Awards/DigitalContent/Update` | Multipart: `id` (GUID), `name`, `category`, `organization` (strings), `awardedDate` (date-time), optional `poster` (file) | `DigitalContentAward` |
| `POST /Awards/Celebrity/Add-To-Celebrity` | Query: `awardId` (GUID), `celebirtyId` (GUID), `year` (int); no body | `boolean` |
| `POST /Awards/DigitalContent/Add-To-Content` | Query: `awardId` (GUID), `digitalContentId` (GUID), `year` (int); no body | `boolean` |
| `DELETE /Awards/Celebrity/Remove-From-Celebrity` | Query: `awardId`, `celebirtyId` (GUIDs), `year` (int); no body | `boolean` |
| `DELETE /Awards/DigitalContent/Remove-From-Content` | Query: `awardId`, `digitalContentId` (GUIDs), `year` (int); no body | `boolean` |
| `DELETE /Awards/Celebrity/Delete/{Id}` | Award GUID in path; action parameter is named `awardId`, see route-binding issue below | `boolean` |
| `DELETE /Awards/DigitalContent/Delete/{Id}` | Award GUID in path; action parameter is named `awardId`, see route-binding issue below | `boolean` |

The separate `POST /DigitalContents/Add-Award` endpoint accepts the award/content/year values as a JSON body instead of query parameters.

### Ratings and reviews

All `/Rates` routes require JWT authentication. User IDs are taken from the token.

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /Rates/{Id}` | Route: rate GUID | `Rate` |
| `GET /user/rates` | None | `Rate[]` for the authenticated user |
| `GET /Rates/User/{userId}` | Route: string user ID; requires JWT and the user's `isRatingsPublic` setting to be `true` | `Rate[]` |
| `GET /digital-Content/{Id}/rates` | Route: content GUID | `Rate[]` |
| `POST /Rates/add` | JSON body is a raw number, e.g. `4`; query: `DigitalContentId` (GUID), optional `Review` | `Rate` |
| `PUT /Rates/update` | JSON: `{ "id": "<rate-guid>", "value": 4, "review": "..." }` | `Rate` |
| `PUT /Rates/{Id}/react` | Route: rate GUID; query: `reaction` (`0` dislike, `1` like) | Rate GUID |
| `PUT /Rates/{Id}/remove-react` | Route: rate GUID; no body | `boolean` |
| `DELETE /Rates/{Id}/Delete` | Route: rate GUID | `boolean` |

Create-rate validation allows values from `0` through `5` and reviews up to 500 characters. This differs from the current frontend rating input range of `1`–`10`; align the UI or backend before relying on 10-point ratings.

### Favorites

All routes require JWT authentication. Current-user operations use the user ID from claims; the `/Favorites/User/{userId}` route addresses another user's list and is gated by that user's privacy setting.

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /user/Favorites/All` | None | `DigitalContent[]` |
| `GET /Favorites/IsExistsInFavoritesList` | Query: `digitalContentId` (GUID) | `boolean` |
| `POST /digital-content/{Id}/add-to-user-favorites` | Route: content GUID; controller uses the route value. Frontend may send `{ "digitalContentId": "<guid>" }`, which the action does not read. | `boolean` |
| `DELETE /Favorites/{Id}/Delete` | Route and JSON body are the favorite-entry GUID; body is a raw JSON string, e.g. `"guid"` | `boolean` |
| `DELETE /user/favorites/Clear` | None | `boolean` |
| `GET /Favorites/User/{userId}` | Route: string user ID; requires JWT and the user's `isFavoritesPublic` setting to be `true` | `DigitalContent[]` |

The current-user list action returns content DTOs, not favorite-entry IDs. Therefore a frontend cannot reliably call the single-entry delete using only the returned item unless it separately has the favorite entry ID; clearing the whole list is available.

### Watchlist

All routes require JWT authentication. Current-user operations use the user ID from claims; the `/WatchList/User/{userId}` route addresses another user's list and is gated by that user's privacy setting.

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /WatchList` | None | `DigitalContent[]` |
| `GET /WatchList/User/{userId}` | Route: string user ID; requires JWT and the user's `isWatchListPublic` setting to be `true` | `DigitalContent[]` |
| `GET /WatchList/IsExistsInWatchList/{digitalContentId}` | Route: content GUID | `boolean` |
| `POST /digital-content/{digitalContentId}/add-to-user-watchlist` | Route: content GUID; no body required | `boolean` |
| `DELETE /WatchList/{Id}/delete` | Route: watchlist-entry GUID | `boolean` |
| `DELETE /WatchList/Clear` | None | `boolean` |

As with favorites, the list response contains content DTOs, not watchlist-entry IDs. A single-entry delete requires an entry ID not supplied by that list response.

### Watch history

All routes require JWT authentication. Current-user operations use the user ID from claims; the `/watched-by-user/User/{userId}` route addresses another user's history and is gated by that user's privacy setting.

| Method and path | Request | Success `data` |
|---|---|---|
| `GET /watched-by-user` | None | `DigitalContent[]` |
| `GET /watched-by-user/User/{userId}` | Route: string user ID; requires JWT and the user's `isWatchedHistoryPublic` setting to be `true` | `DigitalContent[]` |
| `POST /digital-content/{digitalContentId}/add-to-user-watched-history` | Route: content GUID; no body required | `boolean` |
| `DELETE /watched-by-user/{Id}/delete` | Route: watched-history-entry GUID | `boolean` |

The history list likewise returns content DTOs without watched-entry IDs. There is no active clear-history or is-watched endpoint.

## Route and integration caveats

- Several spellings are part of the current API: `celebirty`, `Documantries`, `new-realse`, and `orderd-By-Revenues`. Do not normalize these paths on the client.
- Three delete actions have route-template/action-parameter mismatches: movies (`{Id}` vs `MovieId`), documentaries (`{Id}` vs `documantryId`), and users (`{Id}` vs `userId`). The controller explicitly binds those action parameters from route values; the mismatch can leave the bound ID empty and prevent the intended deletion.
- Award delete templates use `{Id}`, but the action parameter is `awardId` and is not explicitly route-bound. Supplying a matching `awardId` query parameter may be needed; verify against the deployed API.
- The frontend's assumed `GET /DigitalContents/{id}/similar` route is not implemented. `GET /DigitalContents/for-user` is implemented as an empty response, so recommendations must be derived client-side until the backend returns data.
- Ratings can be read only by authenticated users; the content-rates endpoint is under the authorized `RateController`.
- Server-side catalogue filtering is available through `GET /DigitalContents/Filter` for type, release year, title, rating range, and sorting. That endpoint does not expose country/genre filters or every frontend sort option; separate country and genre routes are documented above. Reviewer profiles, backdrop/trailer, and content-entry IDs for favorites/watchlist/history are not exposed by the active routes.

## Frontend consumption notes

- The frontend API client unwraps `Response<T>` and returns its `data`. For paginated calls, use the returned `PaginatedResult` and render its `.data` array; do not expect an array at the response root.
- The frontend's page-size default is 20 and maximum is 100. The strict 1–100 limit is enforced by the paginated digital-content routes; other controllers do not all enforce the same validation.
- The frontend currently derives recommendations from watched/watchlisted content because the backend `for-user` action returns no body.
- Refresh requests should use `{ accessToken, refreshToken: session.refreshToken.tokenString }`. The frontend renews near token expiry and retries once after a 401.
- The frontend has one assumed feature endpoint (`/DigitalContents/{id}/similar`), guarded by `VITE_ENABLE_ASSUMED_ENDPOINTS`; it must not be treated as an implemented API contract.
