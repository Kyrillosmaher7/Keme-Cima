import { AxiosError, type InternalAxiosRequestConfig } from 'axios';
import { describe, expect, it } from 'vitest';
import { ERROR_CODES } from '../constants';
import { normalizeError } from './AppError';

const mk = (status: number | null, data?: unknown) =>
  new AxiosError('x', undefined, { url: '/a', method: 'get' } as InternalAxiosRequestConfig, {}, status ? ({ status, data, statusText: '', headers: {}, config: {} as InternalAxiosRequestConfig } as never) : undefined);

describe('normalizeError', () => {
  it('maps network failures', () => expect(normalizeError(mk(null)).code).toBe(ERROR_CODES.NETWORK));
  it('maps statuses', () => {
    expect(normalizeError(mk(401)).code).toBe(ERROR_CODES.UNAUTHENTICATED);
    expect(normalizeError(mk(404)).code).toBe(ERROR_CODES.NOT_FOUND);
    expect(normalizeError(mk(500)).retryable).toBe(true);
  });
  it('reads the envelope, plain strings and ASP.NET validation bodies', () => {
    expect(normalizeError(mk(400, { errors: ['Bad'], message: null })).details).toEqual(['Bad']);
    expect(normalizeError(mk(400, 'Plain text')).details).toEqual(['Plain text']);
    expect(normalizeError(mk(400, { errors: { Email: ['Required'] } })).fieldErrors).toEqual({ Email: ['Required'] });
  });
  it('ignores HTML bodies', () => expect(normalizeError(mk(500, '<html></html>')).details).toEqual([]));
  it('handles unknown values', () => expect(normalizeError('boom').code).toBe(ERROR_CODES.UNKNOWN));
});

describe('rate limiting', () => {
  it('maps nginx 429 to a retryable, localized error', () => {
    const e = normalizeError(mk(429, { succeeded: false, message: 'Too many requests' }));
    expect(e.code).toBe(ERROR_CODES.RATE_LIMITED);
    expect(e.messageKey).toBe('errors.tooMany');
    expect(e.retryable).toBe(true);
  });
});
