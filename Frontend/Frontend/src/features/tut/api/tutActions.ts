import { handleError } from '@/core/errors/errorHandler';
import { productionsApi } from '@/features/productions/api/productionsApi';
import type { ContentMatch } from '@/core/utilities/content';
import { useTutStore, type TutMessage } from '../store/tutStore';
import { tutApi } from './tutApi';

let seq = 0;
const id = () => `${Date.now()}-${++seq}`;
export const MIN_QUERY = 2;
const isBusy = () => useTutStore.getState().messages.some((m) => m.status === 'pending');

async function run(userMsg: TutMessage, load: () => Promise<ContentMatch[]>, done: (results: ContentMatch[]) => Partial<TutMessage>, retryQuery?: string) {
  const { add, patch } = useTutStore.getState();
  const reply = id();
  add(userMsg);
  add({ id: reply, role: 'tut', status: 'pending', textKey: 'tut.thinking' });
  try {
    const results = await load();
    patch(reply, { status: 'done', results, ...done(results) });
  } catch (e) {
    handleError(e, { silent: true }); // logged, never shown as a dialog: TUT explains in the chat
    patch(reply, { status: 'error', textKey: 'tut.error', retryQuery, results: undefined });
  }
}

/** Ask TUT in natural language (semantic search). Returns false when ignored (too short or busy). */
export async function askTut(raw: string): Promise<boolean> {
  const query = raw.trim().replace(/\s+/g, ' ');
  if (query.length < MIN_QUERY || isBusy()) return false;
  await run(
    { id: id(), role: 'user', text: query },
    () => tutApi.semantic(query),
    (r): Partial<TutMessage> => (r.length ? { textKey: 'tut.found', params: { count: r.length, query } } : { textKey: 'tut.none', params: { query } }),
    query,
  );
  return true;
}

/** "More like this" via `GET /DigitalContents/{id}/similar?top_k=`. */
export async function askSimilar(item: { id: string; title: string }): Promise<boolean> {
  if (isBusy()) return false;
  await run(
    { id: id(), role: 'user', textKey: 'tut.moreLikeUser', params: { title: item.title } },
    () => productionsApi.similar(item.id, 12),
    (r): Partial<TutMessage> => (r.length ? { textKey: 'tut.similarFound', params: { count: r.length, title: item.title }, similarTo: item } : { textKey: 'tut.none', params: { query: item.title } }),
  );
  return true;
}
