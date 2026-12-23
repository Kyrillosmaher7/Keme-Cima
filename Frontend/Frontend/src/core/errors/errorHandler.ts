import { logger } from '../logging/logger';
import { AppError, normalizeError } from './AppError';
import { useErrorStore } from './errorStore';
import { useToastStore } from '@/shared/feedback/toastStore';
import { ERROR_CODES } from '../constants';

/** Single entry point for reporting errors: logs technical detail, shows localized UI. */
export function handleError(error: unknown, opts: { retry?: () => void; toast?: boolean; silent?: boolean } = {}): AppError {
  const err = normalizeError(error);
  logger.error(err.message, { code: err.code, status: err.status });
  if (opts.silent || err.code === ERROR_CODES.UNAUTHENTICATED) return err;
  if (opts.toast) useToastStore.getState().push({ kind: 'error', messageKey: err.messageKey, text: err.details[0] });
  else useErrorStore.getState().show(err, opts.retry);
  return err;
}
