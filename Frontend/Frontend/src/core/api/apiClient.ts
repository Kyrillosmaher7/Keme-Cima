import axios, { AxiosError, type AxiosRequestConfig, type InternalAxiosRequestConfig } from 'axios';
import { ENV, ERROR_CODES, STORAGE_KEYS } from '../constants';
import { API_ENDPOINTS } from './apiEndpoints';
import { useAuthStore, sessionFromToken } from '../auth/authStore';
import { extractTokens } from '../auth/tokens';
import { AppError, normalizeError } from '../errors/AppError';
import { logger } from '../logging/logger';
import type { ApiResponse } from '../types/api';

declare module 'axios' {
  interface AxiosRequestConfig {
    /** Skip the auth header (public call). */
    skipAuth?: boolean;
    /** Do not trigger the global error dialog; the caller handles the error. */
    silent?: boolean;
    /** On a final 401 reject only; do not sign the user out (used for privacy-gated routes of other users). */
    keepSession?: boolean;
    _retried?: boolean;
  }
}

export const apiClient = axios.create({
  baseURL: `${ENV.API_HOST.replace(/\/$/, '')}/${ENV.API_PREFIX}`,
  timeout: ENV.TIMEOUT_MS,
  headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
});

/** Subscribers registered by the app shell (avoids importing React into the API layer). */
type Hooks = { onUnauthorized?: () => void };
export const apiHooks: Hooks = {};

apiClient.interceptors.request.use(async (config: InternalAxiosRequestConfig) => {
  if (config.skipAuth) return config;
  let session = useAuthStore.getState().session;
  // Renew shortly before expiry so requests do not hit a 401 first.
  if (session?.refreshToken && session.expiresAt && session.expiresAt - Date.now() < 30_000) {
    await tryRefresh();
    session = useAuthStore.getState().session;
  }
  if (session?.accessToken) config.headers.set('Authorization', `Bearer ${session.accessToken}`);
  return config;
});

let refreshing: Promise<string | null> | null = null;
async function tryRefresh(): Promise<string | null> {
  const session = useAuthStore.getState().session;
  if (!session?.refreshToken) return null;
  refreshing ??= axios
    .post<ApiResponse<unknown>>(
      `${apiClient.defaults.baseURL}${API_ENDPOINTS.AUTH.REFRESH}`,
      { accessToken: session.accessToken, refreshToken: session.refreshToken },
      { timeout: ENV.TIMEOUT_MS },
    )
    .then((r) => {
      const t = extractTokens(r.data?.data ?? r.data);
      if (!t.access) return null;
      const remember = !!localStorage.getItem(STORAGE_KEYS.SESSION);
      useAuthStore.getState().setSession(sessionFromToken(t.access, t.refresh ?? session.refreshToken, t.refreshExpiresAt ?? session.refreshExpiresAt), remember);
      return t.access;
    })
    .catch(() => null)
    .finally(() => { refreshing = null; });
  return refreshing;
}

apiClient.interceptors.response.use(
  (r) => r,
  async (error: AxiosError) => {
    const cfg = error.config as (AxiosRequestConfig & { _retried?: boolean }) | undefined;
    if (error.response?.status === 401 && cfg && !cfg._retried && !cfg.skipAuth) {
      cfg._retried = true;
      const token = await tryRefresh();
      if (token) {
        cfg.headers = { ...cfg.headers, Authorization: `Bearer ${token}` };
        return apiClient.request(cfg);
      }
      if (useAuthStore.getState().session && !cfg.keepSession) {
        useAuthStore.getState().clear();
        apiHooks.onUnauthorized?.();
      }
    }
    const appError = normalizeError(error);
    logger.warn('API request failed', { target: `${cfg?.baseURL ?? ''}${cfg?.url ?? ''}`, method: cfg?.method, status: appError.status, code: appError.code });
    return Promise.reject(appError);
  },
);

/** Unwraps `Response<T>` and treats `succeeded: false` as an error. */
export async function get<T>(url: string, config?: AxiosRequestConfig): Promise<T> {
  const r = await apiClient.get<ApiResponse<T>>(url, config);
  return unwrap(r.data);
}
export async function send<T>(method: 'post' | 'put' | 'delete', url: string, body?: unknown, config?: AxiosRequestConfig): Promise<T> {
  const r = await apiClient.request<ApiResponse<T>>({ method, url, data: body, ...config });
  return unwrap(r.data);
}
export function unwrap<T>(body: ApiResponse<T>): T {
  if (body && typeof body === 'object' && 'succeeded' in body) {
    if (!body.succeeded) {
      throw new AppError({
        code: ERROR_CODES.VALIDATION, messageKey: 'errors.validation', status: body.statusCode,
        details: [...(body.errors ?? []), ...(body.message ? [body.message] : [])], fieldErrors: body.errorsBag ?? {},
      });
    }
    return body.data;
  }
  return body as unknown as T;
}
