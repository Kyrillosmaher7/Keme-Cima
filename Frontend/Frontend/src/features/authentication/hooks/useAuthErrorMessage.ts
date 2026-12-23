import { useTranslation } from 'react-i18next';
import { normalizeError } from '@/core/errors/AppError';
import { ERROR_CODES } from '@/core/constants';

/** Localized inline message for auth forms. Backend text is shown only for validation errors. */
export function useAuthErrorMessage(error: unknown): string | null {
  const { t } = useTranslation();
  if (!error) return null;
  const e = normalizeError(error);
  if (e.code === ERROR_CODES.NOT_IMPLEMENTED) return t(e.messageKey === 'errors.notImplemented' ? 'auth.notAvailable' : e.messageKey);
  if (e.code === ERROR_CODES.VALIDATION && e.details.length) return e.details.slice(0, 2).join(' ');
  if (e.code === ERROR_CODES.UNAUTHENTICATED) return t('auth.invalidCredentials');
  return t(e.messageKey);
}
