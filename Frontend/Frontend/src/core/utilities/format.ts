import { ENV } from '../constants';
import type { Celebrity, DigitalContent } from '../types/api';

/**
 * The API may return absolute URLs or paths relative to its own host (e.g. `/images/cast/x.jpg`).
 * Relative paths are resolved against the API host so images load from the backend, not the SPA origin.
 */
/** The API's origin; empty `VITE_API_HOST` means the site's own origin (nginx proxies to the API). */
const apiOrigin = () => (ENV.API_HOST || window.location.origin).replace(/\/$/, '');

export function resolveImageUrl(url: string | null | undefined): string | null {
  const u = url?.trim();
  if (!u) return null;
  if (u.startsWith('data:') || u.startsWith('blob:')) return u;
  let out = u.replace(/\\/g, '/');
  if (!/^(https?:)?\/\//i.test(out)) {
    // Stored file paths often include the web root folder, which is not part of the public URL.
    out = `${apiOrigin()}/${out.replace(/^\.?\/+/, '').replace(/^wwwroot\//i, '')}`;
  }
  // Avoid mixed-content blocking: upgrade http to https for the API's own host when the API itself is served over https.
  try {
    const api = new URL(apiOrigin());
    const parsed = new URL(out, window.location.href);
    if (parsed.protocol === 'http:' && api.protocol === 'https:' && parsed.hostname === api.hostname) parsed.protocol = 'https:';
    // Escape spaces and non-ASCII characters without double-encoding.
    return parsed.protocol === 'http:' || parsed.protocol === 'https:' ? parsed.toString() : out;
  } catch {
    return encodeURI(out);
  }
}

/** Fallback URLs tried in order when an image fails (e.g. files served under the API route prefix). */
export function imageCandidates(url: string | null | undefined): string[] {
  const first = resolveImageUrl(url);
  if (!first) return [];
  const list = [first];
  const raw = url?.trim() ?? '';
  if (!/^(https?:)?\/\//i.test(raw) && !raw.startsWith('data:')) {
    list.push(resolveImageUrl(`${ENV.API_PREFIX}/${raw.replace(/^\.?\/+/, '')}`) as string);
  }
  return [...new Set(list)];
}

export const primaryImage = (c: { images?: { url: string; isPrimary: boolean }[] }) =>
  resolveImageUrl(c.images?.find((i) => i.isPrimary)?.url ?? c.images?.[0]?.url ?? null);

export const celebrityName = (c: Pick<Celebrity, 'firstName' | 'middleName' | 'lastName'>) =>
  [c.firstName, c.middleName, c.lastName].filter(Boolean).join(' ');

export const formatRate = (n: number) => (Number.isFinite(n) ? n.toFixed(1) : '–');

export const formatDate = (iso: string | null | undefined, lang: string) => {
  if (!iso) return '';
  const d = new Date(iso);
  if (Number.isNaN(d.getTime()) || d.getFullYear() < 1000) return '';
  return new Intl.DateTimeFormat(lang, { year: 'numeric', month: 'long', day: 'numeric' }).format(d);
};

export const formatRuntime = (min: number) => {
  if (!min || min <= 0) return '';
  const h = Math.floor(min / 60), m = min % 60;
  return h ? `${h}h ${m ? `${m}m` : ''}`.trim() : `${m}m`;
};

/** Backend `type` is a free string; normalize to a lowercase key for routing/labels. */
export const contentKind = (c: Pick<DigitalContent, 'type'>): 'movie' | 'series' | 'documentary' => {
  const t = (c.type ?? '').toLowerCase();
  if (t.includes('serie')) return 'series';
  if (t.includes('doc')) return 'documentary';
  return 'movie';
};

export const unique = <T,>(items: T[], key: (t: T) => string) => [...new Map(items.map((i) => [key(i), i])).values()];

export const toArray = <T,>(v: T[] | null | undefined): T[] => (Array.isArray(v) ? v : []);

const IMAGE_KEYS = ['image', 'imageUrl', 'imageURL', 'photo', 'photoUrl', 'profileImage', 'profilePicture', 'avatar', 'posterUrl', 'poster'];

/** First usable image of an object: `images[]` (primary first, objects or strings) or a single image-like field. */
export function anyImage(o: unknown): string | null {
  if (!o || typeof o !== 'object') return null;
  const r = o as Record<string, unknown>;
  if (Array.isArray(r.images) && r.images.length) {
    const items = r.images as (string | { url?: string; isPrimary?: boolean })[];
    const pick = items.find((i) => typeof i === 'object' && i?.isPrimary) ?? items[0];
    const url = typeof pick === 'string' ? pick : pick?.url;
    if (url) return resolveImageUrl(url);
  }
  for (const k of IMAGE_KEYS) {
    const v = r[k];
    if (typeof v === 'string' && v.trim()) return resolveImageUrl(v);
    if (v && typeof v === 'object' && typeof (v as { url?: unknown }).url === 'string') return resolveImageUrl((v as { url: string }).url);
  }
  return null;
}
