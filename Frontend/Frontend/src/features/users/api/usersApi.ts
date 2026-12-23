import { API_ENDPOINTS } from '@/core/api/apiEndpoints';
import { get, send } from '@/core/api/apiClient';
import { normalizeError } from '@/core/errors/AppError';
import { ENV, PAGINATION } from '@/core/constants';
import type { DigitalContent, PaginatedResult, PrivacySettings, Rate, User } from '@/core/types/api';

/** Other members' lists need a JWT and the owner's privacy flag; a 401 here must not sign the viewer out. */
const listCfg = { silent: true, keepSession: true } as const;

export const usersApi = {
  list: (pageNumber = 1, pageSize: number = PAGINATION.DEFAULT_PAGE_SIZE) =>
    get<PaginatedResult<User>>(API_ENDPOINTS.USER.ALL, { params: { pageNumber, pageSize } }),
  byId: (id: string) => get<User | null>(API_ENDPOINTS.USER.BY_ID(id), { silent: true }),

  favorites: (id: string) => get<DigitalContent[]>(API_ENDPOINTS.USER_LISTS.FAVORITES(id), listCfg),
  ratings: (id: string) => get<Rate[]>(API_ENDPOINTS.USER_LISTS.RATES(id), listCfg),
  watchlist: (id: string) => get<DigitalContent[]>(API_ENDPOINTS.USER_LISTS.WATCHLIST(id), listCfg),
  watched: (id: string) => get<DigitalContent[]>(API_ENDPOINTS.USER_LISTS.WATCHED(id), listCfg),

  /**
   * `PUT /UpdatePrivacySettings` is routed at the host root in the current backend. If that 404s (route later moved under
   * the `EyeSceneAPI` prefix) the prefixed path is tried.
   */
  updatePrivacy: async (settings: PrivacySettings) => {
    try {
      return await send<PrivacySettings>('put', API_ENDPOINTS.PRIVACY.UPDATE, settings, { baseURL: ENV.API_HOST.replace(/\/$/, ''), silent: true });
    } catch (e) {
      if (normalizeError(e).status !== 404) throw e;
      return send<PrivacySettings>('put', API_ENDPOINTS.PRIVACY.UPDATE, settings, { silent: true });
    }
  },
};
