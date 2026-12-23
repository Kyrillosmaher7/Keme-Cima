import { useQuery } from '@tanstack/react-query';
import { QUERY_KEYS } from '@/core/constants/queryKeys';
import { useAuth } from '@/core/hooks/useAuth';
import { normalizeContentList } from '@/core/utilities/content';
import { productionsApi } from '@/features/productions/api/productionsApi';

/** Personalized recommendations, ranked by the backend (`GET /DigitalContents/for-user`). */
export function useRecommendations() {
  const { isAuthenticated, user } = useAuth();
  return useQuery({
    // Keyed by user so one account never sees another's cached list.
    queryKey: [...QUERY_KEYS.RECOMMENDATIONS, user?.id],
    enabled: isAuthenticated,
    staleTime: 5 * 60_000,
    queryFn: async () => normalizeContentList((await productionsApi.forUser({ pageSize: 24 })).data),
  });
}
