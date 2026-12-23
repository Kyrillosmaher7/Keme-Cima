import { useEffect } from 'react';
import { useQueryClient } from '@tanstack/react-query';
import { QUERY_KEYS } from '@/core/constants/queryKeys';
import { useAuth } from '@/core/hooks/useAuth';
import { productionsApi } from '../api/productionsApi';

const lastSent = new Map<string, number>();
const REPEAT_WINDOW_MS = 30_000;

/** Records one visit to a title page. Failures never affect the page. */
export function useTrackClick(contentId: string | undefined) {
  const { isAuthenticated, user } = useAuth();
  const qc = useQueryClient();
  useEffect(() => {
    if (!isAuthenticated || !contentId) return;
    const key = `${user?.id}:${contentId}`;
    // Guards against StrictMode's double effect and rapid re-mounts.
    if (Date.now() - (lastSent.get(key) ?? 0) < REPEAT_WINDOW_MS) return;
    lastSent.set(key, Date.now());
    productionsApi
      .trackClick(contentId)
      .then(() => qc.invalidateQueries({ queryKey: QUERY_KEYS.RECOMMENDATIONS }))
      .catch(() => lastSent.delete(key));
  }, [isAuthenticated, user?.id, contentId, qc]);
}
