import { useQuery } from '@tanstack/react-query';
import { QUERY_KEYS } from '@/core/constants/queryKeys';
import { searchAll } from '../api/searchApi';

export const useGlobalSearch = (term: string, size = 8) =>
  useQuery({ queryKey: [...QUERY_KEYS.SEARCH(term), size], queryFn: () => searchAll(term, size), enabled: term.trim().length >= 2, staleTime: 5 * 60_000, retry: 0 });
