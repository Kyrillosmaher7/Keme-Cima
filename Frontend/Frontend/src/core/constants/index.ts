export const STORAGE_KEYS = {
  THEME: 'keme.theme',
  LANGUAGE: 'keme.lang',
  SESSION: 'keme.session',
} as const;

export const THEMES = { DARK: 'dark', LIGHT: 'light' } as const;
export type Theme = (typeof THEMES)[keyof typeof THEMES];

export const LANGUAGES = { EN: 'en', AR: 'ar' } as const;
export type Language = (typeof LANGUAGES)[keyof typeof LANGUAGES];

export const PAGINATION = { DEFAULT_PAGE: 1, DEFAULT_PAGE_SIZE: 20 as number, MAX_PAGE_SIZE: 100 as number } as const;

/** `GET /DigitalContents/Filter` enums (sent as integers). */
export const FILTER_TYPE = { Movie: 0, Series: 1, Documentary: 2 } as const;
export const FILTER_SORT = { Title: 0, ReleaseYear: 1, Rate: 2 } as const;

/** The catalogue only holds releases from 2000 onwards; year queries are clamped to this window. */
export const CATALOGUE_YEARS = { MIN: 2000 } as const;
/** Home row for the earliest content (the 2000s). */
export const EARLY_CONTENT = { FROM: 2000, TO: 2009 } as const;

export const CONTENT_TYPES = { MOVIE: 'Movie', SERIES: 'Series', DOCUMENTARY: 'Documentary' } as const;
export type ContentType = (typeof CONTENT_TYPES)[keyof typeof CONTENT_TYPES];

export const SORT_OPTIONS = {
  TOP_RATED: 'topRated',
  NEWEST: 'newest',
  OLDEST: 'oldest',
  TITLE: 'title',
} as const;
export type SortOption = (typeof SORT_OPTIONS)[keyof typeof SORT_OPTIONS];

export const REVIEW_SORT = { NEWEST: 'newest', OLDEST: 'oldest', HELPFUL: 'helpful' } as const;
export type ReviewSort = (typeof REVIEW_SORT)[keyof typeof REVIEW_SORT];

export const REACTIONS = { DISLIKE: 0, LIKE: 1 } as const;
export type Reaction = (typeof REACTIONS)[keyof typeof REACTIONS];

/** Backend validation allows 0-5 for a rating and 500 characters for a review. */
export const RATING = { MIN: 1, MAX: 5, REVIEW_MAX_LENGTH: 500 } as const;

export const ERROR_CODES = {
  NETWORK: 'NETWORK',
  TIMEOUT: 'TIMEOUT',
  VALIDATION: 'VALIDATION',
  UNAUTHENTICATED: 'UNAUTHENTICATED',
  FORBIDDEN: 'FORBIDDEN',
  NOT_FOUND: 'NOT_FOUND',
  CONFLICT: 'CONFLICT',
  RATE_LIMITED: 'RATE_LIMITED',
  SERVER: 'SERVER',
  NOT_IMPLEMENTED: 'NOT_IMPLEMENTED',
  UNKNOWN: 'UNKNOWN',
} as const;
export type ErrorCode = (typeof ERROR_CODES)[keyof typeof ERROR_CODES];

/**
 * Runtime configuration (`window.__ENV__`, written by `/env-config.js` when the container starts) wins over build-time
 * `VITE_*` values, so one Docker image works in every environment. An empty `VITE_API_HOST` means "same origin":
 * requests go to `/EyeSceneAPI/...` on the site's own address, where nginx proxies them to the API.
 */
const runtime = (typeof window !== 'undefined' ? (window as unknown as { __ENV__?: Record<string, string | undefined> }).__ENV__ : undefined) ?? {};
const cfg = (key: string): string | undefined => runtime[key] ?? (import.meta.env[key] as string | undefined);

export const ENV = {
  API_HOST: cfg('VITE_API_HOST') ?? 'https://localhost:5001',
  API_PREFIX: cfg('VITE_API_PREFIX') ?? 'EyeSceneAPI',
  TIMEOUT_MS: Number(cfg('VITE_API_TIMEOUT_MS') ?? 15000),
  FACEBOOK_APP_ID: cfg('VITE_FACEBOOK_APP_ID') ?? '',
  IS_DEV: import.meta.env.DEV,
} as const;

export const NATIONALITY: Record<number, string> = {
  0: 'EGYPT', 1: 'UNITED_ARAB_EMIRATES', 2: 'SAUDI_ARABIA', 3: 'USA', 4: 'UK', 5: 'NETHERLANDS', 6: 'LUXEMBOURG',
  7: 'LEBANON', 8: 'IRELAND', 9: 'ISRAEL', 10: 'PALESTINE', 11: 'FRANCE', 12: 'GERMANY', 13: 'ITALY', 14: 'SPAIN',
  15: 'SWEDEN', 16: 'CANADA', 17: 'AUSTRALIA', 18: 'JAPAN', 19: 'CHINA', 20: 'INDIA', 21: 'AUSTRIA', 22: 'BELGIUM',
  23: 'BRAZIL', 24: 'MEXICO', 25: 'RUSSIA', 26: 'SUDAN', 27: 'SOUTH_AFRICA', 28: 'QATAR', 29: 'TUNISIA', 30: 'NORWAY',
  31: 'JORDAN', 32: 'MALI', 33: 'SENEGAL', 34: 'IVORY_COAST', 35: 'IRAQ', 36: 'SWITZERLAND', 37: 'CYPRUS',
  38: 'ARGENTINA', 39: 'MOROCCO', 40: 'CZECHIA', 41: 'CHILE', 42: 'COSTA_RICA', 43: 'DENMARK', 44: 'OTHER',
};
export const EGYPT_NATIONALITY = 0;
