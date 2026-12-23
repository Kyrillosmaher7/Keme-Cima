import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { QUERY_KEYS } from '@/core/constants/queryKeys';
import { useAuth } from '@/core/hooks/useAuth';
import { toArray } from '@/core/utilities/format';
import { notify } from '@/shared/feedback/toastStore';
import { favoritesApi } from '../api/favoritesApi';

export function useFavorites() {
  const { isAuthenticated } = useAuth();
  return useQuery({ queryKey: QUERY_KEYS.FAVORITES.ALL, queryFn: async () => toArray(await favoritesApi.all()), enabled: isAuthenticated, staleTime: 60_000 });
}

export function useFavoriteActions() {
  const qc = useQueryClient();
  const favorites = useFavorites();
  const refresh = () => {
    void qc.invalidateQueries({ queryKey: QUERY_KEYS.FAVORITES.ALL });
    void qc.invalidateQueries({ queryKey: QUERY_KEYS.RECOMMENDATIONS });
  };
  const isFavorite = (id: string) => !!favorites.data?.some((i) => i.id === id);
  const add = useMutation({
    mutationFn: async (id: string) => (isFavorite(id) ? true : favoritesApi.add(id)),
    onSuccess: () => { notify.success('toast.addedFavorite'); refresh(); },
  });
  const remove = useMutation({ mutationFn: (entryId: string) => favoritesApi.remove(entryId), onSuccess: () => { notify.success('toast.removedFavorite'); refresh(); } });
  const clear = useMutation({ mutationFn: () => favoritesApi.clear(), onSuccess: () => { notify.success('toast.clearedFavorites'); refresh(); } });
  return { favorites, isFavorite, add, remove, clear };
}
