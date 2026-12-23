import { Link, useNavigate } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';
import { EGYPT_NATIONALITY, NATIONALITY } from '@/core/constants';
import { ROUTES } from '@/core/constants/routes';
import { notify } from '@/shared/feedback/toastStore';
import { authApi } from '../api/authApi';
import { registerSchema, type RegisterOutput, type RegisterValues } from '../schemas/authSchemas';
import { AuthShell } from './AuthShell';
import { FormField } from './FormField';
import { FacebookButton } from './FacebookButton';
import { useAuthErrorMessage } from '../hooks/useAuthErrorMessage';

export default function RegisterPage() {
  const { t } = useTranslation();
  const nav = useNavigate();
  const { register, handleSubmit, formState: { errors } } = useForm<RegisterValues, unknown, RegisterOutput>({ resolver: zodResolver(registerSchema) });
  const m = useMutation({
    mutationFn: ({ firstName, lastName, nationality, userName, email, phoneNumber, age, password }: RegisterOutput) => authApi.register({ firstName, lastName, nationality, userName, email, phoneNumber, age, password }),
    onSuccess: () => { notify.success('toast.registered'); nav(ROUTES.LOGIN, { replace: true }); },
    meta: { silent: true },
  });
  const message = useAuthErrorMessage(m.error);
  const err = (k: keyof RegisterValues) => { const e = errors[k]?.message; return e ? t(e) : undefined; };
  return (
    <AuthShell title={t('auth.registerTitle')} subtitle={t('auth.registerSubtitle')} footer={<>{t('auth.haveAccount')} <Link to={ROUTES.LOGIN} className="font-semibold text-gold hover:underline">{t('auth.login')}</Link></>}>
      <FacebookButton mode="register" />
      <form className="mt-4 space-y-4" onSubmit={handleSubmit((v) => m.mutate(v))} noValidate>
        <div className="grid grid-cols-2 gap-3">
          <FormField label={t('auth.firstName')} autoComplete="given-name" error={err('firstName')} {...register('firstName')} />
          <FormField label={t('auth.lastName')} autoComplete="family-name" error={err('lastName')} {...register('lastName')} />
        </div>
        <FormField label={t('auth.username')} autoComplete="username" error={err('userName')} {...register('userName')} />
        <FormField label={t('auth.email')} type="email" autoComplete="email" error={err('email')} {...register('email')} />
        <div className="grid grid-cols-[1fr_6rem] gap-3">
          <FormField label={t('auth.phone')} type="tel" autoComplete="tel" error={err('phoneNumber')} {...register('phoneNumber')} />
          <FormField label={t('auth.age')} type="number" inputMode="numeric" error={err('age')} {...register('age')} />
        </div>
        <div>
          <label htmlFor="reg-nat" className="mb-1 block text-sm font-semibold">{t('settings.nationality')}</label>
          <select id="reg-nat" className="field" defaultValue={EGYPT_NATIONALITY} {...register('nationality')}>
            {Object.entries(NATIONALITY).map(([n, nm]) => <option key={n} value={n}>{t(`countries.${nm}`, { defaultValue: nm.replace(/_/g, ' ') })}</option>)}
          </select>
        </div>
        <FormField label={t('auth.password')} password autoComplete="new-password" error={err('password')} {...register('password')} />
        <FormField label={t('auth.confirmPassword')} password autoComplete="new-password" error={err('confirmPassword')} {...register('confirmPassword')} />
        <label className="flex items-start gap-2 text-sm"><input type="checkbox" className="mt-1 accent-[rgb(var(--gold))]" {...register('terms')} /><span>{t('auth.terms')}</span></label>
        {errors.terms?.message && <p role="alert" className="text-xs text-danger">{t(errors.terms.message)}</p>}
        {message && <p role="alert" className="rounded-xl border border-danger/40 bg-danger/10 p-3 text-sm">{message}</p>}
        <button className="btn-gold w-full" disabled={m.isPending}>{m.isPending ? t('common.loading') : t('auth.register')}</button>
      </form>
    </AuthShell>
  );
}
