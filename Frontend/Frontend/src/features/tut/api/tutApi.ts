import { API_ENDPOINTS } from '@/core/api/apiEndpoints';
import { get } from '@/core/api/apiClient';
import { normalizeError } from '@/core/errors/AppError';
import { normalizeContentList, type ContentMatch } from '@/core/utilities/content';

export const tutApi = {
  /**
   * Natural-language search (`GET /digitalcontent/semantic-search?query=`). Accepts Arabic or English, e.g.
   * "عايز فيلم عن الذكاء الاصطناعي". The route is spelled as documented; if the server answers 404 for it, the
   * pluralised route is tried once before reporting a failure.
   */
  semantic: async (query: string): Promise<ContentMatch[]> => {
    try {
      return normalizeContentList(await get<unknown>(API_ENDPOINTS.DIGITAL_CONTENTS.SEMANTIC_SEARCH, { params: { query }, silent: true }));
    } catch (e) {
      if (normalizeError(e).status !== 404) throw e;
      return normalizeContentList(await get<unknown>(API_ENDPOINTS.DIGITAL_CONTENTS.SEMANTIC_SEARCH_ALT, { params: { query }, silent: true }));
    }
  },
};
