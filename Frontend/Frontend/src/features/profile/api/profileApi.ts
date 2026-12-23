import { API_ENDPOINTS } from '@/core/api/apiEndpoints';
import { get } from '@/core/api/apiClient';
import type { User } from '@/core/types/api';
export const profileApi = { byId: (id: string) => get<User | null>(API_ENDPOINTS.USER.BY_ID(id), { silent: true }) };
