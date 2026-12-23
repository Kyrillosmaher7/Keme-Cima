import { useMutation } from '@tanstack/react-query';
import { useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { ROUTES } from '@/core/constants/routes';
import { ERROR_CODES } from '@/core/constants';
import { sessionFromToken, useAuthStore } from '@/core/auth/authStore';
import { extractTokens } from '@/core/auth/tokens';
import { AppError } from '@/core/errors/AppError';
import { notify } from '@/shared/feedback/toastStore';
import { authApi } from '../api/authApi';
import { facebookEnabled, getFacebookAccessToken } from '../facebook';
import { useAuthErrorMessage } from '../hooks/useAuthErrorMessage';

/** "Continue with Facebook": FB SDK token -> POST /Authentication/FacebookLogin -> same session as email login. */
export function FacebookButton({ redirectTo = ROUTES.HOME, mode = 'login' }: { redirectTo?: string; mode?: 'login' | 'register' }) {
  const { t } = useTranslation();
  const nav = useNavigate();
  const setSession = useAuthStore((s) => s.setSession);
  const m = useMutation({
    mutationFn: async () => {
      if (!facebookEnabled()) throw new AppError({ code: ERROR_CODES.NOT_IMPLEMENTED, messageKey: 'errors.facebookNotConfigured' });
      const { access, refresh, refreshExpiresAt } = extractTokens(await authApi.facebookLogin(await getFacebookAccessToken()));
      if (!access) throw new AppError({ code: ERROR_CODES.UNKNOWN, messageKey: 'errors.unknown', technical: 'Facebook login response contained no token' });
      setSession(sessionFromToken(access, refresh, refreshExpiresAt), true);
    },
    onSuccess: () => { notify.success('toast.welcome'); nav(redirectTo, { replace: true }); },
    meta: { silent: true },
  });
  const msg = useAuthErrorMessage(m.error);
  return (
    <div className="space-y-3">
      <button type="button" onClick={() => m.mutate()} disabled={m.isPending} className="btn w-full bg-[#1877F2] text-white hover:opacity-90">
        <svg viewBox="0 0 24 24" className="h-5 w-5 fill-current" aria-hidden><path d="M24 12a12 12 0 1 0-13.9 11.9v-8.4H7.1V12h3V9.4c0-3 1.8-4.7 4.5-4.7 1.3 0 2.7.2 2.7.2v3h-1.5c-1.5 0-2 .9-2 1.9V12h3.4l-.5 3.5h-2.9v8.4A12 12 0 0 0 24 12Z" /></svg>
        {m.isPending ? t('common.loading') : t(mode === 'register' ? 'auth.facebookSignup' : 'auth.facebook')}
      </button>
      {msg && <p role="alert" className="rounded-xl border border-danger/40 bg-danger/10 p-3 text-sm">{msg}</p>}
      <div className="flex items-center gap-3 text-xs text-muted"><span className="h-px flex-1 bg-border" />{t('auth.or')}<span className="h-px flex-1 bg-border" /></div>
    </div>
  );
}
