import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { QUERY_KEYS } from '@/core/constants/queryKeys';
import { useAuth } from '@/core/hooks/useAuth';
import { notify } from '@/shared/feedback/toastStore';
import { toArray } from '@/core/utilities/format';
import { watchlistApi } from '../api/watchlistApi';
import { historyApi } from '@/features/watch-history/api/historyApi';

export function useWatchlist() {
  const { isAuthenticated } = useAuth();
  return useQuery({ queryKey: QUERY_KEYS.WATCHLIST.ALL, queryFn: async () => toArray(await watchlistApi.all()), enabled: isAuthenticated, staleTime: 60_000 });
}
export function useHistory() {
  const { isAuthenticated } = useAuth();
  return useQuery({ queryKey: QUERY_KEYS.HISTORY.ALL, queryFn: async () => toArray(await historyApi.all()), enabled: isAuthenticated, staleTime: 60_000 });
}

/** Add/remove for both lists. Duplicates are prevented client-side using the cached list. */
export function useListActions() {
  const qc = useQueryClient();
  const watchlist = useWatchlist();
  const history = useHistory();
  const inWatchlist = (id: string) => !!watchlist.data?.some((i) => i.id === id);
  const inHistory = (id: string) => !!history.data?.some((i) => i.id === id);

  const addWatchlist = useMutation({
    mutationFn: async (id: string) => { if (inWatchlist(id)) return true; return watchlistApi.add(id); },
    onSuccess: () => { notify.success('toast.addedWatchlist'); void qc.invalidateQueries({ queryKey: QUERY_KEYS.WATCHLIST.ALL }); void qc.invalidateQueries({ queryKey: QUERY_KEYS.RECOMMENDATIONS }); },
  });
  const removeWatchlist = useMutation({
    mutationFn: (entryId: string) => watchlistApi.remove(entryId),
    onSuccess: () => { notify.success('toast.removedWatchlist'); void qc.invalidateQueries({ queryKey: QUERY_KEYS.WATCHLIST.ALL }); void qc.invalidateQueries({ queryKey: QUERY_KEYS.RECOMMENDATIONS }); },
  });
  const clearWatchlist = useMutation({
    mutationFn: () => watchlistApi.clear(),
    onSuccess: () => { notify.success('toast.clearedWatchlist'); void qc.invalidateQueries({ queryKey: QUERY_KEYS.WATCHLIST.ALL }); void qc.invalidateQueries({ queryKey: QUERY_KEYS.RECOMMENDATIONS }); },
  });
  const addHistory = useMutation({
    mutationFn: async (id: string) => { if (inHistory(id)) return true; return historyApi.add(id); },
    onSuccess: () => { notify.success('toast.markedWatched'); void qc.invalidateQueries({ queryKey: QUERY_KEYS.HISTORY.ALL }); void qc.invalidateQueries({ queryKey: QUERY_KEYS.RECOMMENDATIONS }); },
  });
  const removeHistory = useMutation({
    mutationFn: (entryId: string) => historyApi.remove(entryId),
    onSuccess: () => { notify.success('toast.removedHistory'); void qc.invalidateQueries({ queryKey: QUERY_KEYS.HISTORY.ALL }); void qc.invalidateQueries({ queryKey: QUERY_KEYS.RECOMMENDATIONS }); },
  });
  return { inWatchlist, inHistory, addWatchlist, removeWatchlist, clearWatchlist, addHistory, removeHistory, watchlist, history };
}
