import { beforeEach, describe, expect, it } from 'vitest';
import { apiClient } from '@/core/api/apiClient';
import { useTutStore } from '../store/tutStore';
import { askSimilar, askTut } from './tutActions';

const calls: { url: string; params: Record<string, unknown> }[] = [];
const movie = { id: 'm1', title: 'Her', releaseYear: 2021, rate: 4.5, ratesCount: 9, images: [], genres: [] };
let mode: 'ok' | 'empty' | 'fail' | 'legacy404' = 'ok';

beforeEach(() => {
  calls.length = 0; mode = 'ok';
  useTutStore.getState().clear();
  apiClient.defaults.adapter = async (config) => {
    calls.push({ url: String(config.url), params: (config.params ?? {}) as Record<string, unknown> });
    const reply = (status: number, data: unknown) => ({ data, status, statusText: '', headers: {}, config });
    if (mode === 'fail') return Promise.reject(Object.assign(new Error('x'), { isAxiosError: true, config, response: { status: 500, data: '' } }));
    if (mode === 'legacy404' && config.url === '/digitalcontent/semantic-search') return Promise.reject(Object.assign(new Error('x'), { isAxiosError: true, config, response: { status: 404, data: '' } }));
    return reply(200, { statusCode: 200, succeeded: true, data: mode === 'empty' ? [] : [{ digitalContent: movie, score: 0.91 }] });
  };
});

describe('TUT', () => {
  it('sends the Arabic request to semantic-search and renders cards', async () => {
    expect(await askTut('عايز فيلم عن الذكاء الاصطناعي')).toBe(true);
    expect(calls).toEqual([{ url: '/digitalcontent/semantic-search', params: { query: 'عايز فيلم عن الذكاء الاصطناعي' } }]);
    const [user, tut] = useTutStore.getState().messages;
    expect(user).toMatchObject({ role: 'user', text: 'عايز فيلم عن الذكاء الاصطناعي' });
    expect(tut).toMatchObject({ status: 'done', textKey: 'tut.found', results: [{ id: 'm1', matchPercent: 91 }] });
  });
  it('says so when nothing matches', async () => {
    mode = 'empty';
    await askTut('xyz film');
    expect(useTutStore.getState().messages[1]).toMatchObject({ status: 'done', textKey: 'tut.none' });
  });
  it('turns failures into a retryable chat message, never a dialog', async () => {
    mode = 'fail';
    await askTut('space movie');
    expect(useTutStore.getState().messages[1]).toMatchObject({ status: 'error', textKey: 'tut.error', retryQuery: 'space movie' });
  });
  it('falls back to the pluralised route on a 404', async () => {
    mode = 'legacy404';
    await askTut('space movie');
    expect(calls.map((c) => c.url)).toEqual(['/digitalcontent/semantic-search', '/DigitalContents/semantic-search']);
    expect(useTutStore.getState().messages[1].results).toHaveLength(1);
  });
  it('ignores too-short questions and uses similar?top_k for "more like this"', async () => {
    expect(await askTut(' a ')).toBe(false);
    expect(useTutStore.getState().messages).toHaveLength(0);
    await askSimilar({ id: 'm1', title: 'Her' });
    expect(calls[0]).toEqual({ url: '/DigitalContents/m1/similar', params: { top_k: 12 } });
  });
});
