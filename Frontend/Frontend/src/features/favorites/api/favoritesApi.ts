import { API_ENDPOINTS } from '@/core/api/apiEndpoints';
import { get, send } from '@/core/api/apiClient';
import type { ListItem } from '@/features/watchlist/api/watchlistApi';

export const favoritesApi = {
  all: () => get<ListItem[]>(API_ENDPOINTS.FAVORITES.ALL),
  exists: (contentId: string) => get<boolean>(API_ENDPOINTS.FAVORITES.EXISTS, { params: { digitalContentId: contentId } }),
  /** Body is `{ digitalContentId }`; the server overwrites `userId` from the JWT. */
  add: (contentId: string) => send<boolean>('post', API_ENDPOINTS.FAVORITES.ADD(contentId), { digitalContentId: contentId }),
  /** Both the route `Id` and the raw-GUID JSON body identify the favorite *entry*; the body is what the controller uses. */
  remove: (entryId: string) => send<boolean>('delete', API_ENDPOINTS.FAVORITES.DELETE(entryId), JSON.stringify(entryId)),
  clear: () => send<boolean>('delete', API_ENDPOINTS.FAVORITES.CLEAR),
};
