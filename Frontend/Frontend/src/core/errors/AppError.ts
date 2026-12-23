import axios from 'axios';
import { ERROR_CODES, type ErrorCode } from '../constants';
import type { ApiResponse } from '../types/api';

export class AppError extends Error {
  readonly code: ErrorCode;
  readonly status?: number;
  /** i18n key under `errors.*` */
  readonly messageKey: string;
  /** Backend-provided messages, shown only for validation errors. */
  readonly details: string[];
  readonly fieldErrors: Record<string, string[]>;
  readonly retryable: boolean;
  readonly cause?: unknown;

  constructor(init: {
    code: ErrorCode; messageKey: string; status?: number; details?: string[];
    fieldErrors?: Record<string, string[]>; retryable?: boolean; cause?: unknown; technical?: string;
  }) {
    super(init.technical ?? init.messageKey);
    this.name = 'AppError';
    this.code = init.code;
    this.status = init.status;
    this.messageKey = init.messageKey;
    this.details = init.details ?? [];
    this.fieldErrors = init.fieldErrors ?? {};
    this.retryable = init.retryable ?? false;
    this.cause = init.cause;
  }
}

const KEY = 'errors';
function fromStatus(status: number): { code: ErrorCode; key: string; retryable: boolean } {
  if (status === 400 || status === 422) return { code: ERROR_CODES.VALIDATION, key: `${KEY}.validation`, retryable: false };
  if (status === 401) return { code: ERROR_CODES.UNAUTHENTICATED, key: `${KEY}.unauthenticated`, retryable: false };
  if (status === 403) return { code: ERROR_CODES.FORBIDDEN, key: `${KEY}.forbidden`, retryable: false };
  if (status === 404) return { code: ERROR_CODES.NOT_FOUND, key: `${KEY}.notFound`, retryable: false };
  if (status === 409) return { code: ERROR_CODES.CONFLICT, key: `${KEY}.conflict`, retryable: false };
  if (status === 429) return { code: ERROR_CODES.RATE_LIMITED, key: `${KEY}.tooMany`, retryable: true };
  if (status === 501) return { code: ERROR_CODES.NOT_IMPLEMENTED, key: `${KEY}.notImplemented`, retryable: false };
  if (status >= 500) return { code: ERROR_CODES.SERVER, key: `${KEY}.server`, retryable: true };
  return { code: ERROR_CODES.UNKNOWN, key: `${KEY}.unknown`, retryable: false };
}

/** Extracts readable backend messages from the several error body shapes the API can return. */
function parseBody(body: unknown): { details: string[]; fieldErrors: Record<string, string[]> } {
  const details: string[] = [];
  let fieldErrors: Record<string, string[]> = {};
  if (typeof body === 'string' && body.trim() && body.length < 300 && !body.trim().startsWith('<')) details.push(body.trim());
  else if (body && typeof body === 'object') {
    const b = body as Partial<ApiResponse<unknown>> & { title?: string; errors?: unknown };
    if (Array.isArray(b.errors)) details.push(...b.errors.filter((e): e is string => typeof e === 'string'));
    else if (b.errors && typeof b.errors === 'object') fieldErrors = b.errors as Record<string, string[]>; // ASP.NET validation
    if (b.errorsBag && typeof b.errorsBag === 'object') fieldErrors = { ...fieldErrors, ...b.errorsBag };
    if (typeof b.message === 'string' && b.message) details.push(b.message);
  }
  return { details, fieldErrors };
}

/** Normalizes anything thrown into an AppError. Keys off the HTTP status first, then the body. */
export function normalizeError(error: unknown): AppError {
  if (error instanceof AppError) return error;
  if (axios.isAxiosError(error)) {
    if (error.code === 'ECONNABORTED' || error.code === 'ETIMEDOUT')
      return new AppError({ code: ERROR_CODES.TIMEOUT, messageKey: `${KEY}.timeout`, retryable: true, cause: error });
    if (axios.isCancel(error)) return new AppError({ code: ERROR_CODES.UNKNOWN, messageKey: `${KEY}.cancelled`, cause: error });
    if (!error.response)
      return new AppError({ code: ERROR_CODES.NETWORK, messageKey: `${KEY}.network`, retryable: true, cause: error });
    const { status, data } = error.response;
    const mapped = fromStatus(status);
    const { details, fieldErrors } = parseBody(data);
    return new AppError({ ...mapped, messageKey: mapped.key, status, details, fieldErrors, cause: error, technical: `HTTP ${status} ${error.config?.method?.toUpperCase()} ${error.config?.url}` });
  }
  if (error instanceof Error)
    return new AppError({ code: ERROR_CODES.UNKNOWN, messageKey: `${KEY}.unknown`, cause: error, technical: error.message });
  return new AppError({ code: ERROR_CODES.UNKNOWN, messageKey: `${KEY}.unknown`, cause: error });
}
