import { API_ENDPOINTS } from '@/core/api/apiEndpoints';
import { get, send } from '@/core/api/apiClient';
import type { DigitalContent } from '@/core/types/api';

/** The documented list endpoints return DigitalContent[] only. These optional fields are read if the backend adds them (docs/API_GAPS.md #2). */
export type ListItem = DigitalContent & { entryId?: string; watchListId?: string; watchlistId?: string; watchedId?: string; watchedDate?: string; date?: string };
export const entryIdOf = (i: ListItem) => i.entryId ?? i.watchListId ?? i.watchlistId ?? i.watchedId;

export const watchlistApi = {
  all: () => get<ListItem[]>(API_ENDPOINTS.WATCHLIST.ALL),
  exists: (contentId: string) => get<boolean>(API_ENDPOINTS.WATCHLIST.EXISTS(contentId)),
  add: (contentId: string) => send<boolean>('post', API_ENDPOINTS.WATCHLIST.ADD(contentId)),
  remove: (entryId: string) => send<boolean>('delete', API_ENDPOINTS.WATCHLIST.DELETE(entryId)),
  clear: () => send<boolean>('delete', API_ENDPOINTS.WATCHLIST.CLEAR),
};
