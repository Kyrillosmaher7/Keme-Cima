import { API_ENDPOINTS } from '@/core/api/apiEndpoints';
import { get, send } from '@/core/api/apiClient';
import type { Rate } from '@/core/types/api';
import type { Reaction } from '@/core/constants';

export const reviewsApi = {
  byContent: (contentId: string) => get<Rate[]>(API_ENDPOINTS.RATES.BY_CONTENT(contentId)),
  mine: () => get<Rate[]>(API_ENDPOINTS.RATES.MINE),
  /** Contract quirk: the JSON body is the raw numeric value; DigitalContentId and Review are query parameters. */
  add: (contentId: string, value: number, review?: string) =>
    send<Rate>('post', API_ENDPOINTS.RATES.ADD, value, { params: { DigitalContentId: contentId, ...(review ? { Review: review } : {}) } }),
  update: (id: string, value: number, review?: string) => send<Rate>('put', API_ENDPOINTS.RATES.UPDATE, { id, value, review: review ?? null }),
  remove: (id: string) => send<boolean>('delete', API_ENDPOINTS.RATES.DELETE(id)),
  react: (id: string, reaction: Reaction) => send<string>('put', API_ENDPOINTS.RATES.REACT(id), undefined, { params: { reaction } }),
  removeReaction: (id: string) => send<boolean>('put', API_ENDPOINTS.RATES.REMOVE_REACT(id)),
};
