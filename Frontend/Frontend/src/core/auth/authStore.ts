import { create } from 'zustand';
import { STORAGE_KEYS } from '../constants';
import { logger } from '../logging/logger';

export interface SessionUser { id: string; userName: string; email?: string }
interface Session { accessToken: string; refreshToken?: string; refreshExpiresAt?: number; user: SessionUser; expiresAt?: number }

interface AuthState {
  session: Session | null;
  setSession: (s: Session, remember: boolean) => void;
  clear: () => void;
}

function decodeJwt(token: string): Record<string, unknown> {
  try {
    const part = token.split('.')[1];
    const json = decodeURIComponent(
      atob(part.replace(/-/g, '+').replace(/_/g, '/')).split('').map((c) => '%' + c.charCodeAt(0).toString(16).padStart(2, '0')).join(''),
    );
    return JSON.parse(json) as Record<string, unknown>;
  } catch {
    return {};
  }
}
const CLAIM_ID = 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier';
const CLAIM_NAME = 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name';
const CLAIM_EMAIL = 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress';

/** Builds a session from a JWT. User id/name come from standard claims; the server still derives identity from the JWT itself. */
export function sessionFromToken(accessToken: string, refreshToken?: string, refreshExpiresAt?: number): Session {
  const c = decodeJwt(accessToken);
  const str = (v: unknown) => (typeof v === 'string' ? v : undefined);
  const id = str(c[CLAIM_ID]) ?? str(c.sub) ?? str(c.uid) ?? '';
  const userName = str(c[CLAIM_NAME]) ?? str(c.unique_name) ?? str(c.name) ?? str(c.sub) ?? '';
  const exp = typeof c.exp === 'number' ? c.exp * 1000 : undefined;
  return { accessToken, refreshToken, refreshExpiresAt, expiresAt: exp, user: { id, userName, email: str(c[CLAIM_EMAIL]) ?? str(c.email) } };
}

function load(): Session | null {
  try {
    const raw = localStorage.getItem(STORAGE_KEYS.SESSION) ?? sessionStorage.getItem(STORAGE_KEYS.SESSION);
    if (!raw) return null;
    const s = JSON.parse(raw) as Session;
    // Drop only sessions that can no longer be renewed.
    const refreshable = !!s.refreshToken && (!s.refreshExpiresAt || s.refreshExpiresAt > Date.now());
    if (s.expiresAt && s.expiresAt < Date.now() && !refreshable) return null;
    return s;
  } catch {
    return null;
  }
}

/**
 * Session handling. Backend uses a JWT in the Authorization header (no cookie flow documented), so the token
 * must live client-side: sessionStorage by default, localStorage only when "remember me" is chosen.
 */
export const useAuthStore = create<AuthState>((set) => ({
  session: load(),
  setSession: (s, remember) => {
    try {
      localStorage.removeItem(STORAGE_KEYS.SESSION);
      sessionStorage.removeItem(STORAGE_KEYS.SESSION);
      (remember ? localStorage : sessionStorage).setItem(STORAGE_KEYS.SESSION, JSON.stringify(s));
    } catch (e) {
      logger.warn('Session persistence unavailable', { reason: String(e) });
    }
    set({ session: s });
  },
  clear: () => {
    try {
      localStorage.removeItem(STORAGE_KEYS.SESSION);
      sessionStorage.removeItem(STORAGE_KEYS.SESSION);
    } catch { /* ignore */ }
    set({ session: null });
  },
}));

/**
 * A stored session counts as signed in until the server says otherwise (401 -> refresh -> sign out).
 * Judging by the token's `exp` on the client would sign users out on clock skew.
 */
export const isAuthenticated = () => !!useAuthStore.getState().session;
