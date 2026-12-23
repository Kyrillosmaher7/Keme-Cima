import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { QUERY_KEYS } from '@/core/constants/queryKeys';
import { toArray } from '@/core/utilities/format';
import { celebritiesApi } from '../api/celebritiesApi';

const STALE = 10 * 60_000;
export const useDepartments = () => useQuery({ queryKey: QUERY_KEYS.DEPARTMENTS.ALL, queryFn: async () => toArray(await celebritiesApi.departments()), staleTime: STALE });
export const useCelebrityList = (departmentId: string | undefined, page: number) =>
  useQuery({ queryKey: QUERY_KEYS.CELEBRITIES.LIST({ departmentId, page }), queryFn: () => celebritiesApi.list(departmentId as string, page, 24), enabled: !!departmentId, placeholderData: keepPreviousData, staleTime: STALE });
export const useCelebritySearch = (name: string) =>
  useQuery({ queryKey: QUERY_KEYS.CELEBRITIES.SEARCH(name), queryFn: async () => toArray(await celebritiesApi.search(name)), enabled: name.trim().length >= 2, staleTime: STALE });
export const useCelebrity = (id: string) => useQuery({ queryKey: QUERY_KEYS.CELEBRITIES.DETAIL(id), queryFn: () => celebritiesApi.byId(id), enabled: !!id, staleTime: STALE });
export const useCelebrityWorks = (id: string) => useQuery({ queryKey: QUERY_KEYS.CELEBRITIES.WORKS(id), queryFn: async () => toArray(await celebritiesApi.works(id)), enabled: !!id, staleTime: STALE });
export const useCelebrityAwards = (id: string) => useQuery({ queryKey: QUERY_KEYS.CELEBRITIES.AWARDS(id), queryFn: async () => toArray(await celebritiesApi.awards(id)), enabled: !!id, staleTime: STALE, retry: false });
