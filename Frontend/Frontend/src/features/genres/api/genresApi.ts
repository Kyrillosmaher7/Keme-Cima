import { API_ENDPOINTS } from '@/core/api/apiEndpoints';
import { get } from '@/core/api/apiClient';
import type { Genre } from '@/core/types/api';
export const genresApi = {
  all: () => get<Genre[]>(API_ENDPOINTS.GENRES.ALL),
  byId: (id: number) => get<Genre>(API_ENDPOINTS.GENRES.BY_ID(id)),
};
