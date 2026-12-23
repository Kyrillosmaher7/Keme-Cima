import { celebritiesApi } from '@/features/celebrities/api/celebritiesApi';
import { genresApi } from '@/features/genres/api/genresApi';
import { productionsApi } from '@/features/productions/api/productionsApi';
import { toArray } from '@/core/utilities/format';
import type { Celebrity, DigitalContent, Genre } from '@/core/types/api';

export interface SearchResults { productions: DigitalContent[]; celebrities: Celebrity[]; genres: Genre[]; productionsTotal: number }

/** Global search = productions (paginated endpoint) + celebrities (name endpoint) + genres (filtered client-side from /Genres/All). */
export async function searchAll(term: string, size = 8): Promise<SearchResults> {
  const lower = term.toLowerCase();
  const [prod, cel, genres] = await Promise.allSettled([
    productionsApi.search(term, { pageNumber: 1, pageSize: size }),
    celebritiesApi.search(term),
    genresApi.all(),
  ]);
  if (prod.status === 'rejected' && cel.status === 'rejected') throw prod.reason;
  return {
    productions: prod.status === 'fulfilled' ? prod.value.data : [],
    productionsTotal: prod.status === 'fulfilled' ? prod.value.totalCount : 0,
    celebrities: cel.status === 'fulfilled' ? toArray(cel.value).slice(0, size) : [],
    genres: genres.status === 'fulfilled' ? toArray(genres.value).filter((g) => g.name.toLowerCase().includes(lower)).slice(0, 5) : [],
  };
}
