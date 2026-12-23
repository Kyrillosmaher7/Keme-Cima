import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { QUERY_KEYS } from '@/core/constants/queryKeys';
import { toArray } from '@/core/utilities/format';
import { productionsApi } from '@/features/productions/api/productionsApi';
import { genresApi } from '../api/genresApi';

export const useGenres = () => useQuery({ queryKey: QUERY_KEYS.GENRES.ALL, queryFn: async () => toArray(await genresApi.all()), staleTime: 30 * 60_000 });
export const useGenreProductions = (genreId: number, page: number) =>
  useQuery({ queryKey: QUERY_KEYS.PRODUCTIONS.BY_GENRE(genreId, page), queryFn: () => productionsApi.byGenre(genreId, { pageNumber: page, pageSize: 24 }), placeholderData: keepPreviousData, enabled: Number.isFinite(genreId) });
