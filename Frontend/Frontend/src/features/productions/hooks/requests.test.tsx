import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { renderHook, waitFor } from '@testing-library/react';
import type { ReactNode } from 'react';
import { beforeEach, describe, expect, it } from 'vitest';
import { apiClient } from '@/core/api/apiClient';
import { SORT_OPTIONS } from '@/core/constants';
import { useExplore, useHomeSection, type ExploreParams } from './useProductions';

/** Records every request instead of calling a server and answers with an empty paginated envelope. */
const calls: { url: string; params: Record<string, unknown> }[] = [];
beforeEach(() => {
  calls.length = 0;
  apiClient.defaults.adapter = async (config) => {
    calls.push({ url: String(config.url), params: (config.params ?? {}) as Record<string, unknown> });
    const paged = { data: [], currentPage: 1, totalPages: 1, totalCount: 0, pageSize: 20, hasNextPage: false, hasPreviousPage: false, succeeded: true, messages: [], meta: null };
    return { data: { statusCode: 200, succeeded: true, data: config.url?.includes('/Filter') || config.url?.includes('/All') ? paged : [] }, status: 200, statusText: 'OK', headers: {}, config };
  };
});
const wrap = ({ children }: { children: ReactNode }) => <QueryClientProvider client={new QueryClient({ defaultOptions: { queries: { retry: false } } })}>{children}</QueryClientProvider>;
const base: ExploreParams = { q: '', type: '', genre: null, from: null, to: null, minRate: null, sort: SORT_OPTIONS.TOP_RATED, page: 1 };

describe('request volume', () => {
  it('"2000s" home row = ten Filter calls (2000..2009), never the full catalogue', async () => {
    const { result } = renderHook(() => useHomeSection('early2000s'), { wrapper: wrap });
    await waitFor(() => expect(result.current.isSuccess).toBe(true));
    expect(calls).toHaveLength(10);
    expect(calls.every((c) => c.url === '/DigitalContents/Filter')).toBe(true);
    expect(calls.map((c) => c.params.ReleaseYear)).toEqual([2000, 2001, 2002, 2003, 2004, 2005, 2006, 2007, 2008, 2009]);
    expect(calls.every((c) => c.params.pageSize === 6)).toBe(true);
  });
  it('Explore without a range = exactly one Filter call with server paging and sort', async () => {
    const { result } = renderHook(() => useExplore({ ...base, type: 'Movie', genre: 3, q: 'نور', minRate: 3, page: 2 }), { wrapper: wrap });
    await waitFor(() => expect(result.current.isSuccess).toBe(true));
    expect(calls).toHaveLength(1);
    expect(calls[0]).toEqual({ url: '/DigitalContents/Filter', params: expect.objectContaining({ Type: 0, GenreId: 3, Name: 'نور', MinRate: 3, SortBy: 2, Ascending: false, pageNumber: 2, pageSize: 24 }) });
  });
  it('Explore with a year range = one Filter call per year inside 2000..now', async () => {
    const { result } = renderHook(() => useExplore({ ...base, from: 1990, to: 2003 }), { wrapper: wrap });
    await waitFor(() => expect(result.current.isSuccess).toBe(true));
    expect(calls.map((c) => c.params.ReleaseYear)).toEqual([2000, 2001, 2002, 2003]);
    expect(calls.every((c) => c.url === '/DigitalContents/Filter')).toBe(true);
  });
});
