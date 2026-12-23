import { API_ENDPOINTS } from '@/core/api/apiEndpoints';
import { get, send } from '@/core/api/apiClient';
import type { ListItem } from '@/features/watchlist/api/watchlistApi';

export const historyApi = {
  all: () => get<ListItem[]>(API_ENDPOINTS.WATCH_HISTORY.ALL),
  add: (contentId: string) => send<boolean>('post', API_ENDPOINTS.WATCH_HISTORY.ADD(contentId)),
  remove: (entryId: string) => send<boolean>('delete', API_ENDPOINTS.WATCH_HISTORY.DELETE(entryId)),
};
