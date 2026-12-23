import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { QUERY_KEYS } from '@/core/constants/queryKeys';
import { REVIEW_SORT, type Reaction, type ReviewSort } from '@/core/constants';
import { useAuth } from '@/core/hooks/useAuth';
import { notify } from '@/shared/feedback/toastStore';
import { toArray } from '@/core/utilities/format';
import type { Rate } from '@/core/types/api';
import { reviewsApi } from '../api/reviewsApi';

export const useContentRates = (contentId: string) => {
  const { isAuthenticated } = useAuth();
  return useQuery({ queryKey: QUERY_KEYS.RATES.BY_CONTENT(contentId), queryFn: async () => toArray(await reviewsApi.byContent(contentId)), enabled: isAuthenticated && !!contentId, staleTime: 60_000 });
};
export const useMyRates = () => {
  const { isAuthenticated } = useAuth();
  return useQuery({ queryKey: QUERY_KEYS.RATES.MINE, queryFn: async () => toArray(await reviewsApi.mine()), enabled: isAuthenticated, staleTime: 60_000 });
};

export function sortRates(rates: Rate[], sort: ReviewSort): Rate[] {
  const copy = [...rates];
  if (sort === REVIEW_SORT.OLDEST) return copy.sort((a, b) => +new Date(a.date) - +new Date(b.date));
  if (sort === REVIEW_SORT.HELPFUL) return copy.sort((a, b) => b.likesCount - b.dislikesCount - (a.likesCount - a.dislikesCount));
  return copy.sort((a, b) => +new Date(b.date) - +new Date(a.date));
}

export function useReviewMutations(contentId: string) {
  const qc = useQueryClient();
  const refresh = () => {
    void qc.invalidateQueries({ queryKey: QUERY_KEYS.RATES.BY_CONTENT(contentId) });
    void qc.invalidateQueries({ queryKey: QUERY_KEYS.RATES.MINE });
    void qc.invalidateQueries({ queryKey: QUERY_KEYS.RECOMMENDATIONS });
    void qc.invalidateQueries({ queryKey: QUERY_KEYS.PRODUCTIONS.DETAIL(contentId) });
  };
  const save = useMutation({
    mutationFn: ({ existing, value, review }: { existing?: Rate; value: number; review?: string }) =>
      existing ? reviewsApi.update(existing.id, value, review) : reviewsApi.add(contentId, value, review),
    onSuccess: () => { notify.success('toast.reviewSaved'); refresh(); },
  });
  const remove = useMutation({ mutationFn: (id: string) => reviewsApi.remove(id), onSuccess: () => { notify.success('toast.reviewDeleted'); refresh(); } });
  const react = useMutation({
    mutationFn: async ({ id, reaction }: { id: string; reaction: Reaction | null }) => (reaction === null ? reviewsApi.removeReaction(id) : reviewsApi.react(id, reaction)),
    onSuccess: refresh,
  });
  return { save, remove, react };
}
