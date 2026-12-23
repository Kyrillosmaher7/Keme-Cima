import type { DigitalContent } from '../types/api';

/** A production plus an optional similarity score (0-100) when the API provides one. */
export type ContentMatch = DigitalContent & { matchPercent?: number };

const rec = (v: unknown): Record<string, unknown> | null => (v && typeof v === 'object' && !Array.isArray(v) ? (v as Record<string, unknown>) : null);

function rowsOf(raw: unknown): unknown[] {
  if (Array.isArray(raw)) return raw;
  const r = rec(raw);
  if (!r) return [];
  for (const k of ['data', 'items', 'results', 'digitalContents', 'value']) {
    const v = r[k];
    if (Array.isArray(v)) return v;
    const nested = rec(v);
    if (nested) { const inner = rowsOf(nested); if (inner.length) return inner; }
  }
  return [];
}

function percent(n: unknown): number | undefined {
  if (typeof n !== 'number' || !Number.isFinite(n) || n <= 0) return undefined;
  return Math.min(100, Math.round(n <= 1 ? n * 100 : n));
}

/**
 * Accepts every plausible list shape (plain array, paginated `{ data: [] }`, `{ items }`, rows wrapping a
 * `digitalContent` plus `score`/`similarity`) and returns clean productions. Rows without id and title are dropped.
 */
export function normalizeContentList(raw: unknown): ContentMatch[] {
  const out: ContentMatch[] = [];
  const seen = new Set<string>();
  for (const row of rowsOf(raw)) {
    const r = rec(row);
    if (!r) continue;
    const item = (rec(r.digitalContent) ?? rec(r.content) ?? r) as unknown as DigitalContent;
    if (!item?.id || !item.title || seen.has(item.id)) continue;
    seen.add(item.id);
    const score = r.score ?? r.similarity ?? r.matchScore ?? r.relevance;
    out.push({ ...item, images: item.images ?? [], genres: item.genres ?? [], matchPercent: percent(score) });
  }
  return out;
}
