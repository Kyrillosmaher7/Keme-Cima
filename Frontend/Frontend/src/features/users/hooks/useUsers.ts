import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { QUERY_KEYS } from '@/core/constants/queryKeys';
import { PAGINATION } from '@/core/constants';
import { toArray } from '@/core/utilities/format';
import type { User } from '@/core/types/api';
import { usersApi } from '../api/usersApi';
import type { ListKind } from '../privacy';

export const USERS_PAGE_SIZE = 24;
export const userFullName = (u: Pick<User, 'firstName' | 'lastName' | 'userName'>) => `${u.firstName ?? ''} ${u.lastName ?? ''}`.trim() || u.userName;

/** Server paging when browsing; when searching, up to 500 users are loaded and filtered client-side (the API has no user search). */
export function useUsers(term: string, page: number) {
  const q = term.trim().toLowerCase();
  return useQuery({
    queryKey: QUERY_KEYS.USERS.LIST({ q, page }),
    placeholderData: keepPreviousData,
    staleTime: 2 * 60_000,
    queryFn: async () => {
      if (!q) {
        const r = await usersApi.list(page, USERS_PAGE_SIZE);
        return { items: toArray(r.data), totalPages: r.totalPages, totalCount: r.totalCount };
      }
      const pool: User[] = [];
      for (let n = 1; n <= 5; n++) {
        const r = await usersApi.list(n, PAGINATION.MAX_PAGE_SIZE);
        pool.push(...toArray(r.data));
        if (!r.hasNextPage) break;
      }
      const hits = pool.filter((u) => `${userFullName(u)} ${u.userName}`.toLowerCase().includes(q));
      const start = (page - 1) * USERS_PAGE_SIZE;
      return { items: hits.slice(start, start + USERS_PAGE_SIZE), totalPages: Math.max(1, Math.ceil(hits.length / USERS_PAGE_SIZE)), totalCount: hits.length };
    },
  });
}

export const useUser = (id: string) =>
  useQuery({ queryKey: QUERY_KEYS.USER.DETAIL(id), queryFn: () => usersApi.byId(id), enabled: !!id, staleTime: 2 * 60_000, retry: false });

/** Another member's list. Only enabled when the owner made it public and the viewer is signed in (the routes require a JWT). */
export function useUserList(kind: ListKind, id: string, enabled: boolean) {
  const fetchers: Record<ListKind, (id: string) => Promise<unknown[]>> = { favorites: usersApi.favorites, ratings: usersApi.ratings, watchlist: usersApi.watchlist, watched: usersApi.watched };
  return useQuery({
    queryKey: kind === 'favorites' ? QUERY_KEYS.USERS.FAVORITES(id) : kind === 'ratings' ? QUERY_KEYS.USERS.RATES(id) : kind === 'watchlist' ? QUERY_KEYS.USERS.WATCHLIST(id) : QUERY_KEYS.USERS.WATCHED(id),
    queryFn: async (): Promise<unknown[]> => toArray(await fetchers[kind](id)),
    enabled: enabled && !!id, retry: false, staleTime: 2 * 60_000,
  });
}
