import { API_ENDPOINTS } from '@/core/api/apiEndpoints';
import { apiClient, get } from '@/core/api/apiClient';
import { normalizeContentList } from '@/core/utilities/content';
import { PAGINATION } from '@/core/constants';
import type { Award, CrewMember, DigitalContent, Documentary, Episode, Movie, PaginatedResult, ProductionCredit, Series } from '@/core/types/api';

/** Query of `GET /DigitalContents/Filter`; every field is optional and combinable. */
export interface FilterParams {
  Type?: number; GenreId?: number; ReleaseYear?: number; Name?: string; MinRate?: number; MaxRate?: number;
  SortBy?: number; Ascending?: boolean; pageNumber?: number; pageSize?: number;
}
export interface PageParams { pageNumber?: number; pageSize?: number }
const page = (p: PageParams = {}) => ({ pageNumber: p.pageNumber ?? PAGINATION.DEFAULT_PAGE, pageSize: p.pageSize ?? PAGINATION.DEFAULT_PAGE_SIZE });

export const productionsApi = {
  all: (p?: PageParams) => get<PaginatedResult<DigitalContent>>(API_ENDPOINTS.DIGITAL_CONTENTS.ALL, { params: page(p) }),
  search: (searchTerm: string, p?: PageParams) =>
    get<PaginatedResult<DigitalContent>>(API_ENDPOINTS.DIGITAL_CONTENTS.SEARCH, { params: { searchTerm, ...page(p) } }),
  /** Server-side filtering/sorting/paging (replaces loading the whole catalogue). */
  filter: (f: FilterParams) =>
    get<PaginatedResult<DigitalContent>>(API_ENDPOINTS.DIGITAL_CONTENTS.FILTER, {
      params: Object.fromEntries(Object.entries({ pageNumber: 1, pageSize: PAGINATION.DEFAULT_PAGE_SIZE, ...f }).filter(([, v]) => v !== undefined && v !== '' && v !== null)),
    }),
  topRated: (p?: PageParams) => get<PaginatedResult<DigitalContent>>(API_ENDPOINTS.DIGITAL_CONTENTS.TOP_RATED, { params: page(p) }),
  /** Hybrid recommendations for the signed-in user (identified by the JWT). */
  forUser: (p?: PageParams) => get<PaginatedResult<DigitalContent>>(API_ENDPOINTS.DIGITAL_CONTENTS.FOR_USER, { params: page(p) }),
  /** Implicit feedback. Answers 204 with no response envelope. */
  trackClick: (id: string) => apiClient.post(API_ENDPOINTS.DIGITAL_CONTENTS.TRACK_CLICK(id)),
  topRatedByGenre: (genreId: number, p?: PageParams) =>
    get<PaginatedResult<DigitalContent>>(API_ENDPOINTS.DIGITAL_CONTENTS.TOP_RATED_BY_GENRE(genreId), { params: page(p) }),
  byGenre: (genreId: number, p?: PageParams) =>
    get<PaginatedResult<DigitalContent>>(API_ENDPOINTS.GENRES.DIGITAL_CONTENTS(genreId), { params: page(p) }),
  byId: (id: string) => get<DigitalContent>(API_ENDPOINTS.DIGITAL_CONTENTS.BY_ID(id)),

  movieById: (id: string) => get<Movie>(API_ENDPOINTS.MOVIES.BY_ID(id)),
  movies: { topRated: (top_k = 24) => get<Movie[]>(API_ENDPOINTS.MOVIES.TOP_RATED, { params: { top_k } }) },
  seriesById: (id: string) => get<Series>(API_ENDPOINTS.SERIES.BY_ID(id)),
  series: { topRated: (top_k = 24) => get<Series[]>(API_ENDPOINTS.SERIES.TOP_RATED, { params: { top_k } }) },
  documentaryById: (id: string) => get<Documentary>(API_ENDPOINTS.DOCUMENTARIES.BY_ID(id)),
  documentaries: { topRated: () => get<Documentary[]>(API_ENDPOINTS.DOCUMENTARIES.TOP_RATED) },

  episodes: (id: string, season?: number) =>
    get<Episode[]>(season ? API_ENDPOINTS.SERIES.EPISODES_BY_SEASON(id, season) : API_ENDPOINTS.SERIES.EPISODES(id)),
  awards: (id: string) => get<Award[]>(API_ENDPOINTS.AWARDS.DIGITAL_CONTENT_BY_CONTENT(id)),

  trending: (p?: PageParams) => get<PaginatedResult<DigitalContent>>(API_ENDPOINTS.DIGITAL_CONTENTS.TRENDING, { params: page(p) }),
  newRelease: (p?: PageParams) => get<PaginatedResult<DigitalContent>>(API_ENDPOINTS.DIGITAL_CONTENTS.NEW_RELEASE, { params: page(p) }),
  credits: async (id: string) => normalizeCrew(await get<CrewMember[]>(API_ENDPOINTS.DIGITAL_CONTENTS.CREW_AND_CAST(id))),

  /** `GET /DigitalContents/{Id}/similar?top_k=N` : `top_k` is the number of productions returned. */
  similar: async (id: string, top_k = 12) => normalizeContentList(await get<unknown>(API_ENDPOINTS.DIGITAL_CONTENTS.SIMILAR(id), { params: { top_k } })),
};

const name = (...parts: (string | null | undefined)[]) => parts.map((p) => p?.trim()).filter(Boolean).join(' ');

/** `CrewMember` -> UI credit. `image` may be a relative path; it is resolved when rendered (see resolveImageUrl). */
export function normalizeCrew(rows: CrewMember[] | null | undefined): ProductionCredit[] {
  return (Array.isArray(rows) ? rows : [])
    .filter((r) => r?.id)
    .map((r) => ({
      celebrityId: r.id,
      celebrityName: name(r.firstName, r.middleName, r.lastName) || r.id,
      role: r.roleName?.trim() || r.role?.trim() || 'Crew',
      imageUrl: r.image?.trim() || null,
    }));
}

/** Every year from `from` to `to` (inclusive), clamped to [min, max]. */
export function yearsInRange(from: number | null, to: number | null, min: number, max: number): number[] {
  const lo = Math.max(from ?? min, min);
  const hi = Math.min(to ?? max, max);
  return lo > hi ? [] : Array.from({ length: hi - lo + 1 }, (_, i) => lo + i);
}

/**
 * `Filter` only accepts one exact release year, so a year range is one small parallel request per year
 * (typically 1–27) instead of reading the catalogue and filtering it in the browser.
 */
export async function filterByYears(base: FilterParams, years: number[], perYear: number): Promise<DigitalContent[]> {
  const pages = await Promise.all(years.map((y) => productionsApi.filter({ ...base, ReleaseYear: y, pageNumber: 1, pageSize: perYear })));
  return pages.flatMap((p) => p.data ?? []);
}
