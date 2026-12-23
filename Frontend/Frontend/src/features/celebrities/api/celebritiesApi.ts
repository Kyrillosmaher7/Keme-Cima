import { API_ENDPOINTS } from '@/core/api/apiEndpoints';
import { get } from '@/core/api/apiClient';
import { PAGINATION } from '@/core/constants';
import type { Award, Celebrity, CelebrityWork, Department, PaginatedResult, Role } from '@/core/types/api';

export const celebritiesApi = {
  departments: () => get<Department[]>(API_ENDPOINTS.DEPARTMENTS.ALL),
  roles: (departmentId: string) => get<Role[]>(API_ENDPOINTS.DEPARTMENTS.ROLES(departmentId)),
  list: (DepartmentId: string, pageNumber = 1, pageSize: number = PAGINATION.DEFAULT_PAGE_SIZE) =>
    get<PaginatedResult<Celebrity>>(API_ENDPOINTS.CELEBRITIES.ALL, { params: { DepartmentId, pageNumber, pageSize } }),
  byId: (id: string) => get<Celebrity>(API_ENDPOINTS.CELEBRITIES.BY_ID(id)),
  search: (name: string) => get<Celebrity[]>(API_ENDPOINTS.CELEBRITIES.SEARCH(name)),
  works: (id: string) => get<CelebrityWork[]>(API_ENDPOINTS.CELEBRITIES.WORKS(id)),
  awards: (id: string) => get<Award[]>(API_ENDPOINTS.AWARDS.CELEBRITY_BY_CELEBRITY(id)),
};
