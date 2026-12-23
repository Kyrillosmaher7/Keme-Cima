import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { QUERY_KEYS } from '@/core/constants/queryKeys';
import { CATALOGUE_YEARS, EARLY_CONTENT, FILTER_SORT, FILTER_TYPE, RATING, SORT_OPTIONS, type ContentType, type SortOption } from '@/core/constants';
import { contentKind, toArray } from '@/core/utilities/format';
import type { DigitalContent } from '@/core/types/api';
import { filterByYears, productionsApi, yearsInRange, type FilterParams } from '../api/productionsApi';

const STALE = 5 * 60_000;
const byDateDesc = (a: DigitalContent, b: DigitalContent) => +new Date(b.uploadingDate) - +new Date(a.uploadingDate);

export function useProduction(id: string) {
  return useQuery({
    queryKey: QUERY_KEYS.PRODUCTIONS.DETAIL(id),
    queryFn: async () => {
      const base = await productionsApi.byId(id);
      const kind = contentKind(base);
      try {
        if (kind === 'series') return { ...base, ...(await productionsApi.seriesById(id)) };
        if (kind === 'movie') return { ...base, ...(await productionsApi.movieById(id)) };
        return { ...base, ...(await productionsApi.documentaryById(id)) };
      } catch {
        return base; // type-specific enrichment is optional
      }
    },
    enabled: !!id,
    staleTime: STALE,
  });
}

export const useEpisodes = (id: string, season: number | undefined, enabled: boolean) =>
  useQuery({ queryKey: QUERY_KEYS.PRODUCTIONS.EPISODES(id, season), queryFn: () => productionsApi.episodes(id, season), enabled, staleTime: STALE });

export const useProductionAwards = (id: string) =>
  useQuery({ queryKey: QUERY_KEYS.PRODUCTIONS.AWARDS(id), queryFn: () => productionsApi.awards(id), staleTime: STALE, retry: false });

export const useCredits = (id: string) =>
  useQuery({ queryKey: QUERY_KEYS.PRODUCTIONS.CREDITS(id), queryFn: () => productionsApi.credits(id), staleTime: STALE, retry: false });

/** Similar productions from `GET /DigitalContents/{id}/similar?top_k=`. */
export const useSimilar = (id: string, topK = 12) =>
  useQuery({ queryKey: [...QUERY_KEYS.PRODUCTIONS.SIMILAR(id), topK], queryFn: () => productionsApi.similar(id, topK), enabled: !!id, staleTime: STALE });

export type HomeSection = 'trending' | 'newReleases' | 'movies' | 'series' | 'documentaries' | 'topRated' | 'early2000s' | 'recent' | 'hiddenGems';

const sectionFetchers: Record<HomeSection, () => Promise<DigitalContent[]>> = {
  trending: async () => (await productionsApi.trending({ pageSize: 24 })).data,
  newReleases: async () => (await productionsApi.newRelease({ pageSize: 24 })).data,
  movies: async () => toArray(await productionsApi.movies.topRated(24)),
  series: async () => toArray(await productionsApi.series.topRated(24)),
  documentaries: async () => toArray(await productionsApi.documentaries.topRated()),
  topRated: async () => (await productionsApi.topRated({ pageSize: 24 })).data,
  // Filter has no year range, so the 2000s are ten tiny parallel requests (one per year, best rated first).
  early2000s: async () => {
    const years = yearsInRange(EARLY_CONTENT.FROM, EARLY_CONTENT.TO, CATALOGUE_YEARS.MIN, new Date().getFullYear());
    const items = await filterByYears({ SortBy: FILTER_SORT.Rate, Ascending: false }, years, 6);
    return items.sort((a, b) => b.rate - a.rate).slice(0, 30);
  },
  // One request of 100 items instead of the whole catalogue.
  recent: async () => [...(await productionsApi.all({ pageNumber: 1, pageSize: 100 })).data].sort(byDateDesc).slice(0, 24),
  hiddenGems: async () => {
    const top = (await productionsApi.filter({ MinRate: RATING.MAX * 0.7, SortBy: FILTER_SORT.Rate, Ascending: false, pageSize: 100 })).data;
    if (!top.length) return [];
    const counts = top.map((p) => p.ratesCount).sort((a, b) => a - b);
    const median = counts[Math.floor(counts.length / 2)];
    return top.filter((p) => p.ratesCount <= median).slice(0, 24);
  },
};

export const useHomeSection = (section: HomeSection) =>
  useQuery({ queryKey: QUERY_KEYS.PRODUCTIONS.SECTION(section), queryFn: sectionFetchers[section], staleTime: STALE, retry: 1 });

// ---------------- Explore ----------------
export interface ExploreParams {
  q: string; type: ContentType | ''; genre: number | null; from: number | null; to: number | null;
  minRate: number | null; sort: SortOption; page: number;
}
export const EXPLORE_PAGE_SIZE = 24;

const TYPE_ID = { Movie: FILTER_TYPE.Movie, Series: FILTER_TYPE.Series, Documentary: FILTER_TYPE.Documentary } as const;
const SORT_MAP: Partial<Record<SortOption, { SortBy: number; Ascending: boolean }>> = {
  [SORT_OPTIONS.TOP_RATED]: { SortBy: FILTER_SORT.Rate, Ascending: false },
  [SORT_OPTIONS.NEWEST]: { SortBy: FILTER_SORT.ReleaseYear, Ascending: false },
  [SORT_OPTIONS.OLDEST]: { SortBy: FILTER_SORT.ReleaseYear, Ascending: true },
  [SORT_OPTIONS.TITLE]: { SortBy: FILTER_SORT.Title, Ascending: true },
};
const clientSort: Record<SortOption, (a: DigitalContent, b: DigitalContent) => number> = {
  [SORT_OPTIONS.TOP_RATED]: (a, b) => b.rate - a.rate,
  [SORT_OPTIONS.NEWEST]: (a, b) => b.releaseYear - a.releaseYear,
  [SORT_OPTIONS.OLDEST]: (a, b) => a.releaseYear - b.releaseYear,
  [SORT_OPTIONS.TITLE]: (a, b) => a.title.localeCompare(b.title),
};

/** Server-side parameters shared by every Explore mode. */
export function baseFilter(p: ExploreParams): FilterParams {
  return {
    Type: p.type ? TYPE_ID[p.type] : undefined, GenreId: p.genre ?? undefined,
    Name: p.q.trim() || undefined, MinRate: p.minRate ?? undefined,
  };
}

/**
 * Explore reads only what it shows, through `GET /DigitalContents/Filter`:
 *  - no range: one request, everything (type, genre, title, min rating, exact year, sort, paging) done by the server;
 *  - year range: the API accepts one exact year, so one request per year in the range (clamped to the catalogue's years),
 *    merged, sorted and paged in the browser. Each year contributes its best 100 matches.
 */
export function useExplore(p: ExploreParams) {
  return useQuery({
    queryKey: QUERY_KEYS.PRODUCTIONS.LIST(p),
    placeholderData: keepPreviousData,
    staleTime: STALE,
    queryFn: async () => {
      const base = baseFilter(p);
      const sort = SORT_MAP[p.sort] ?? SORT_MAP[SORT_OPTIONS.TOP_RATED]!;
      const range = p.from !== p.to && (p.from !== null || p.to !== null);
      if (!range) {
        const r = await productionsApi.filter({ ...base, ReleaseYear: p.from ?? undefined, ...sort, pageNumber: p.page, pageSize: EXPLORE_PAGE_SIZE });
        return { items: r.data, totalPages: Math.max(1, r.totalPages), totalCount: r.totalCount };
      }
      const years = yearsInRange(p.from, p.to, CATALOGUE_YEARS.MIN, new Date().getFullYear());
      const pool = (await filterByYears({ ...base, ...sort }, years, 100)).sort(clientSort[p.sort]);
      const start = (p.page - 1) * EXPLORE_PAGE_SIZE;
      return { items: pool.slice(start, start + EXPLORE_PAGE_SIZE), totalPages: Math.max(1, Math.ceil(pool.length / EXPLORE_PAGE_SIZE)), totalCount: pool.length };
    },
  });
}
