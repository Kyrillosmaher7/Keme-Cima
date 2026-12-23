import { Link, useLocation, useNavigate } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';
import { ROUTES } from '@/core/constants/routes';
import { sessionFromToken, useAuthStore } from '@/core/auth/authStore';
import { AppError } from '@/core/errors/AppError';
import { ERROR_CODES } from '@/core/constants';
import { notify } from '@/shared/feedback/toastStore';
import { authApi, extractTokens } from '../api/authApi';
import { loginSchema, type LoginValues } from '../schemas/authSchemas';
import { AuthShell } from './AuthShell';
import { FormField } from './FormField';
import { FacebookButton } from './FacebookButton';
import { useAuthErrorMessage } from '../hooks/useAuthErrorMessage';

export default function LoginPage() {
  const { t } = useTranslation();
  const nav = useNavigate();
  const loc = useLocation();
  const from = (loc.state as { from?: string } | null)?.from ?? ROUTES.HOME;
  const setSession = useAuthStore((s) => s.setSession);
  const { register, handleSubmit, formState: { errors } } = useForm<LoginValues>({ resolver: zodResolver(loginSchema), defaultValues: { remember: false } });
  const m = useMutation({
    mutationFn: async (v: LoginValues) => {
      const { access, refresh, refreshExpiresAt } = extractTokens(await authApi.login({ email: v.email, password: v.password }));
      if (!access) throw new AppError({ code: ERROR_CODES.UNKNOWN, messageKey: 'errors.unknown', technical: 'Login response contained no token' });
      setSession(sessionFromToken(access, refresh, refreshExpiresAt), !!v.remember);
    },
    onSuccess: () => { notify.success('toast.welcome'); nav(from, { replace: true }); },
    meta: { silent: true },
  });
  const message = useAuthErrorMessage(m.error);
  return (
    <AuthShell title={t('auth.loginTitle')} subtitle={t('auth.loginSubtitle')} footer={<>{t('auth.noAccount')} <Link to={ROUTES.REGISTER} className="font-semibold text-gold hover:underline">{t('auth.register')}</Link></>}>
      <FacebookButton redirectTo={from} />
      <form className="mt-4 space-y-4" onSubmit={handleSubmit((v) => m.mutate(v))} noValidate>
        <FormField label={t('auth.email')} type="email" autoComplete="email" error={errors.email?.message && t(errors.email.message)} {...register('email')} />
        <FormField label={t('auth.password')} password autoComplete="current-password" error={errors.password?.message && t(errors.password.message)} {...register('password')} />
        <div className="flex items-center justify-between text-sm">
          <label className="flex items-center gap-2"><input type="checkbox" className="accent-[rgb(var(--gold))]" {...register('remember')} />{t('auth.remember')}</label>
          <Link to={ROUTES.FORGOT_PASSWORD} className="text-gold hover:underline">{t('auth.forgot')}</Link>
        </div>
        {message && <p role="alert" className="rounded-xl border border-danger/40 bg-danger/10 p-3 text-sm">{message}</p>}
        <button className="btn-gold w-full" disabled={m.isPending}>{m.isPending ? t('common.loading') : t('auth.login')}</button>
      </form>
    </AuthShell>
  );
}
