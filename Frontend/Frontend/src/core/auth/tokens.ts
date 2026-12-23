/**
 * The login/refresh `data` looks like:
 * { accessToken: "<jwt>", refreshToken: { userName, tokenString, expireAt } }
 * but older/other shapes (flat strings, nested objects) are tolerated.
 */
const ACCESS_KEYS = ['accessToken', 'token', 'jwt', 'jwtToken', 'access_token'];
const REFRESH_KEYS = ['refreshToken', 'refresh_token'];

export interface ExtractedTokens { access?: string; refresh?: string; refreshExpiresAt?: number }

const isObj = (v: unknown): v is Record<string, unknown> => !!v && typeof v === 'object' && !Array.isArray(v);

function findKey(v: unknown, keys: string[], depth = 0): unknown {
  if (!isObj(v) || depth > 2) return undefined;
  for (const k of Object.keys(v)) if (keys.includes(k) && v[k] != null) return v[k];
  for (const k of Object.keys(v)) { const r = findKey(v[k], keys, depth + 1); if (r != null) return r; }
  return undefined;
}

export function extractTokens(payload: unknown): ExtractedTokens {
  if (typeof payload === 'string') return payload.split('.').length === 3 ? { access: payload } : {};
  const access = findKey(payload, ACCESS_KEYS);
  const refreshRaw = findKey(payload, REFRESH_KEYS);
  let refresh: string | undefined;
  let refreshExpiresAt: number | undefined;
  if (typeof refreshRaw === 'string') refresh = refreshRaw;
  else if (isObj(refreshRaw)) {
    const s = refreshRaw.tokenString ?? refreshRaw.token ?? refreshRaw.value;
    if (typeof s === 'string') refresh = s;
    const exp = typeof refreshRaw.expireAt === 'string' ? Date.parse(refreshRaw.expireAt) : NaN;
    if (Number.isFinite(exp)) refreshExpiresAt = exp;
  }
  return { access: typeof access === 'string' ? access : undefined, refresh, refreshExpiresAt };
}
