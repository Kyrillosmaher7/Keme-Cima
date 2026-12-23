/**
 * Centralized endpoint definitions. Paths are relative to `/EyeSceneAPI`.
 * Spellings such as `celebirty` and `Documantries` match the backend exactly.
 */
const seg = encodeURIComponent;

export const API_ENDPOINTS = {
  AUTH: {
    CONFIRM_EMAIL: '/Authentication/Confirm-Email',
    LOGIN: '/Authentication/Login',
    SEND_RESET_CODE: '/Authentication/Send-Reset-Code',
    CONFIRM_RESET_CODE: '/Authentication/Confirm-Reset-Password-Code',
    RESET_PASSWORD: '/Authentication/Reset-Password',
    CHANGE_PASSWORD: '/Authentication/Change-Password',
    REFRESH: '/Authentication/Refresh-Token',
    FACEBOOK_LOGIN: '/Authentication/FacebookLogin',
    LOGOUT: '/Authentication/logout',
  },
  DIGITAL_CONTENTS: {
    ALL: '/DigitalContents/All',
    BY_ID: (id: string) => `/DigitalContents/${seg(id)}`,
    SEARCH: '/DigitalContents',
    TOP_RATED: '/DigitalContents/top-rated',
    FOR_USER: '/DigitalContents/for-user',
    TRACK_CLICK: (id: string) => `/digital-content/${seg(id)}/track-click`,
    TOP_RATED_BY_GENRE: (genreId: number) => `/genre/${genreId}/digital-content/top-rated`,
    FILTER: '/DigitalContents/Filter',
    /** `GET /DigitalContents/{Id}/similar?top_k=N` */
    SIMILAR: (id: string) => `/DigitalContents/${seg(id)}/similar`,
    /** Natural-language search used by TUT: `GET /digitalcontent/semantic-search?query=...` (route spelled as documented). */
    SEMANTIC_SEARCH: '/digitalcontent/semantic-search',
    SEMANTIC_SEARCH_ALT: '/DigitalContents/semantic-search',
    CREW_AND_CAST: (id: string) => `/DigitalContents/${seg(id)}/crew-and-cast`,
    TRENDING: '/DigitalContents/trending',
    /** Spelled `new-realse` by the backend. */
    NEW_RELEASE: '/DigitalContents/new-realse',
  },
  MOVIES: {
    ALL: '/Movies/All',
    BY_ID: (id: string) => `/Movies/${seg(id)}`,
    SEARCH: '/Movies/search-By-Title',
    BY_COUNTRY: '/Movies/Filter-by-country',
    BY_YEAR: '/Movies/Filter-by-release-year',
    TOP_RATED: '/Movies/Top-Rated',
    BY_REVENUE: '/Movies/orderd-By-Revenues',
    NEW_RELEASE: '/Movies/New-Release',
  },
  SERIES: {
    ALL: '/Series/All',
    BY_ID: (id: string) => `/Series/${seg(id)}`,
    BY_TITLE: (title: string) => `/Series/ByTitle/${seg(title)}`,
    EPISODES: (id: string) => `/Series/${seg(id)}/Episodes`,
    EPISODES_BY_SEASON: (id: string, season: number) => `/Series/${seg(id)}/Episodes/${season}`,
    TOP_RATED: '/Series/TopRated',
    NEW_RELEASE: '/Series/New-Release-Series',
    BY_GENRE: (genreId: number) => `/Series/Genre/${genreId}`,
  },
  DOCUMENTARIES: {
    ALL: '/Documantries/All',
    BY_ID: (id: string) => `/Documantries/${seg(id)}`,
    SEARCH: '/Documantries/search-By-Title',
    BY_COUNTRY: '/Documantries/Filter-by-country',
    BY_YEAR: '/Documantries/Filter-by-release-year',
    TOP_RATED: '/Documantries/Top-Rated',
    NEW_RELEASE: '/Documantries/New-Release',
  },
  GENRES: {
    ALL: '/Genres/All',
    BY_ID: (id: number) => `/Genres/${id}`,
    DIGITAL_CONTENTS: (genreId: number) => `/Genres/${genreId}/digital-contents`,
  },
  DEPARTMENTS: {
    ALL: '/departments',
    BY_ID: (id: string) => `/departments/${seg(id)}`,
    ROLES: (id: string) => `/departments/${seg(id)}/roles`,
  },
  CELEBRITIES: {
    ALL: '/celebirty/All',
    BY_ID: (id: string) => `/celebirty/${seg(id)}`,
    SEARCH: (name: string) => `/celebirty/Search-Celebirtys/${seg(name)}`,
    WORKS: (id: string) => `/celebirty/${seg(id)}/Works`,
  },
  AWARDS: {
    DIGITAL_CONTENT_BY_CONTENT: (id: string) => `/Awards/DigitalContent/By-Content/${seg(id)}`,
    CELEBRITY_BY_CELEBRITY: (id: string) => `/Awards/Celebrity/By-Celebrity/${seg(id)}`,
  },
    /** Host-root route (outside the `EyeSceneAPI` prefix) in the current backend. */
  PRIVACY: { UPDATE: '/UpdatePrivacySettings' },
  USER_LISTS: {
    FAVORITES: (userId: string) => `/Favorites/User/${seg(userId)}`,
    RATES: (userId: string) => `/Rates/User/${seg(userId)}`,
    WATCHLIST: (userId: string) => `/WatchList/User/${seg(userId)}`,
    WATCHED: (userId: string) => `/watched-by-user/User/${seg(userId)}`,
  },
  USER: { ALL: '/User/All-Users', BY_ID: (id: string) => `/User/${seg(id)}`, REGISTER: '/User/Register-User', UPDATE: '/User/Update' },
  RATES: {
    BY_ID: (id: string) => `/Rates/${seg(id)}`,
    MINE: '/user/rates',
    BY_CONTENT: (contentId: string) => `/digital-Content/${seg(contentId)}/rates`,
    ADD: '/Rates/add',
    UPDATE: '/Rates/update',
    REACT: (id: string) => `/Rates/${seg(id)}/react`,
    REMOVE_REACT: (id: string) => `/Rates/${seg(id)}/remove-react`,
    DELETE: (id: string) => `/Rates/${seg(id)}/Delete`,
  },
  FAVORITES: {
    ALL: '/user/Favorites/All',
    EXISTS: '/Favorites/IsExistsInFavoritesList',
    ADD: (contentId: string) => `/digital-content/${seg(contentId)}/add-to-user-favorites`,
    DELETE: (entryId: string) => `/Favorites/${seg(entryId)}/Delete`,
    CLEAR: '/user/favorites/Clear',
  },
  WATCHLIST: {
    ALL: '/WatchList',
    EXISTS: (contentId: string) => `/WatchList/IsExistsInWatchList/${seg(contentId)}`,
    ADD: (contentId: string) => `/digital-content/${seg(contentId)}/add-to-user-watchlist`,
    DELETE: (entryId: string) => `/WatchList/${seg(entryId)}/delete`,
    CLEAR: '/WatchList/Clear',
  },
  WATCH_HISTORY: {
    ALL: '/watched-by-user',
    ADD: (contentId: string) => `/digital-content/${seg(contentId)}/add-to-user-watched-history`,
    DELETE: (entryId: string) => `/watched-by-user/${seg(entryId)}/delete`,
  },
} as const;
