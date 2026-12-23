import { useEffect } from 'react';
import { useLocation } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';
import { Moon, Sun } from 'lucide-react';
import { LANGUAGES, NATIONALITY, THEMES } from '@/core/constants';
import { QUERY_KEYS } from '@/core/constants/queryKeys';
import { useAuth } from '@/core/hooks/useAuth';
import { useThemeStore } from '@/core/theme/themeStore';
import { setLanguage } from '@/core/localization/i18n';
import { notify } from '@/shared/feedback/toastStore';
import { authApi } from '@/features/authentication/api/authApi';
import { usersApi } from '@/features/users/api/usersApi';
import { isListPublic, LIST_KINDS, privacyFlagKey } from '@/features/users/privacy';
import type { PrivacySettings } from '@/core/types/api';
import { changePasswordSchema, profileSchema, type ChangePasswordValues, type ProfileOutput, type ProfileValues } from '@/features/authentication/schemas/authSchemas';
import { FormField } from '@/features/authentication/components/FormField';
import { useAuthErrorMessage } from '@/features/authentication/hooks/useAuthErrorMessage';

function ProfileForm({ userId }: { userId: string }) {
  const { t } = useTranslation();
  const qc = useQueryClient();
  const user = useQuery({ queryKey: QUERY_KEYS.USER.DETAIL(userId), queryFn: () => authApi.getUser(userId), enabled: !!userId, retry: false });
  const { register, handleSubmit, reset, formState: { errors } } = useForm<ProfileValues, unknown, ProfileOutput>({ resolver: zodResolver(profileSchema) });
  useEffect(() => {
    if (user.data) reset({ firstName: user.data.firstName, lastName: user.data.lastName, userName: user.data.userName, phoneNumber: user.data.phoneNumber, age: user.data.age, nationality: user.data.nationality });
  }, [user.data, reset]);
  const m = useMutation({
    mutationFn: (v: ProfileOutput) => authApi.updateUser({ id: userId, ...v }),
    onSuccess: () => { notify.success('toast.profileUpdated'); void qc.invalidateQueries({ queryKey: QUERY_KEYS.USER.DETAIL(userId) }); },
    meta: { silent: true },
  });
  const msg = useAuthErrorMessage(m.error);
  const err = (k: keyof ProfileValues) => { const e = errors[k]?.message; return e ? t(e) : undefined; };
  return (
    <section className="rounded-3xl border border-border bg-surface p-5">
      <h2 className="mb-4 text-lg font-bold">{t('settings.profile')}</h2>
      <form className="space-y-4" noValidate onSubmit={handleSubmit((v) => m.mutate(v))}>
        <div className="grid grid-cols-2 gap-3">
          <FormField label={t('auth.firstName')} error={err('firstName')} {...register('firstName')} />
          <FormField label={t('auth.lastName')} error={err('lastName')} {...register('lastName')} />
        </div>
        <FormField label={t('auth.username')} error={err('userName')} {...register('userName')} />
        <div className="grid grid-cols-[1fr_6rem] gap-3">
          <FormField label={t('auth.phone')} type="tel" error={err('phoneNumber')} {...register('phoneNumber')} />
          <FormField label={t('auth.age')} type="number" inputMode="numeric" error={err('age')} {...register('age')} />
        </div>
        <div>
          <label htmlFor="nat" className="mb-1 block text-sm font-semibold">{t('settings.nationality')}</label>
          <select id="nat" className="field" {...register('nationality')}>
            {Object.entries(NATIONALITY).map(([n, name]) => <option key={n} value={n}>{t(`countries.${name}`, { defaultValue: name.replace(/_/g, ' ') })}</option>)}
          </select>
        </div>
        {msg && <p role="alert" className="rounded-xl border border-danger/40 bg-danger/10 p-3 text-sm">{msg}</p>}
        <button className="btn-gold" disabled={m.isPending || user.isLoading}>{t('settings.saveProfile')}</button>
      </form>
    </section>
  );
}

function PrivacyForm({ userId }: { userId: string }) {
  const { t } = useTranslation();
  const qc = useQueryClient();
  const user = useQuery({ queryKey: QUERY_KEYS.USER.DETAIL(userId), queryFn: () => authApi.getUser(userId), enabled: !!userId, retry: false });
  const { register, handleSubmit, reset } = useForm<PrivacySettings>({ defaultValues: { isFavoritesPublic: false, isRatingsPublic: false, isWatchListPublic: false, isWatchedHistoryPublic: false } });
  useEffect(() => {
    if (user.data) reset({ isFavoritesPublic: isListPublic(user.data, 'favorites'), isRatingsPublic: isListPublic(user.data, 'ratings'), isWatchListPublic: isListPublic(user.data, 'watchlist'), isWatchedHistoryPublic: isListPublic(user.data, 'watched') });
  }, [user.data, reset]);
  const m = useMutation({
    mutationFn: (v: PrivacySettings) => usersApi.updatePrivacy(v),
    onSuccess: () => { notify.success('toast.privacySaved'); void qc.invalidateQueries({ queryKey: QUERY_KEYS.USER.DETAIL(userId) }); void qc.invalidateQueries({ queryKey: ['users'] }); },
    meta: { silent: true },
  });
  const msg = useAuthErrorMessage(m.error);
  return (
    <section id="privacy" className="scroll-mt-24 rounded-3xl border border-border bg-surface p-5">
      <h2 className="text-lg font-bold">{t('settings.privacy')}</h2>
      <p className="mb-4 mt-1 text-sm text-muted">{t('settings.privacyHint')}</p>
      <form className="space-y-3" onSubmit={handleSubmit((v) => m.mutate(v))}>
        {LIST_KINDS.map((k) => (
          <label key={k} className="flex items-center justify-between gap-3 rounded-xl border border-border px-4 py-3">
            <span className="text-sm font-semibold">{t(`settings.share.${k}`)}</span>
            <input type="checkbox" role="switch" className="h-5 w-5 accent-[rgb(var(--gold))]" {...register(privacyFlagKey(k))} />
          </label>
        ))}
        {msg && <p role="alert" className="rounded-xl border border-danger/40 bg-danger/10 p-3 text-sm">{msg}</p>}
        <button className="btn-gold" disabled={m.isPending || user.isLoading}>{t('settings.savePrivacy')}</button>
      </form>
    </section>
  );
}

export default function SettingsPage() {
  const { t, i18n } = useTranslation();
  const { hash } = useLocation();
  useEffect(() => { if (hash) document.getElementById(hash.slice(1))?.scrollIntoView({ behavior: 'smooth' }); }, [hash]);
  const { user } = useAuth();
  const { theme, setTheme } = useThemeStore();
  const profile = useQuery({ queryKey: QUERY_KEYS.USER.DETAIL(user?.id ?? ''), queryFn: () => authApi.getUser(user?.id ?? ''), enabled: !!user?.id, retry: false });
  const email = profile.data?.email ?? user?.email ?? '';
  const { register, handleSubmit, reset, setValue, formState: { errors } } = useForm<ChangePasswordValues>({ resolver: zodResolver(changePasswordSchema), defaultValues: { email } });
  useEffect(() => { if (email) setValue('email', email); }, [email, setValue]);
  const m = useMutation({
    mutationFn: (v: ChangePasswordValues) => authApi.changePassword({ email: v.email, oldPassword: v.currentPassword, newPassword: v.newPassword }),
    onSuccess: () => { notify.success('toast.passwordChanged'); reset({ email }); },
    meta: { silent: true },
  });
  const msg = useAuthErrorMessage(m.error);
  const err = (k: keyof ChangePasswordValues) => { const e = errors[k]?.message; return e ? t(e) : undefined; };
  return (
    <div className="container-page max-w-2xl space-y-8 py-8">
      <h1 className="text-3xl font-extrabold">{t('settings.title')}</h1>
      <section className="space-y-3 rounded-3xl border border-border bg-surface p-5">
        <h2 className="text-lg font-bold">{t('settings.appearance')}</h2>
        <div className="flex flex-wrap gap-2">
          {Object.values(THEMES).map((x) => <button key={x} onClick={() => setTheme(x)} className={`chip ${theme === x ? 'chip-active' : ''}`}>{x === THEMES.DARK ? <Moon className="h-3 w-3" /> : <Sun className="h-3 w-3" />}{t(`theme.${x}`)}</button>)}
        </div>
        <div className="flex flex-wrap gap-2">
          {Object.values(LANGUAGES).map((l) => <button key={l} onClick={() => setLanguage(l)} className={`chip ${i18n.language === l ? 'chip-active' : ''}`}>{t(`language.${l}`)}</button>)}
        </div>
      </section>
      {user?.id && <ProfileForm userId={user.id} />}
      {user?.id && <PrivacyForm userId={user.id} />}
      <section className="rounded-3xl border border-border bg-surface p-5">
        <h2 className="mb-4 text-lg font-bold">{t('settings.changePassword')}</h2>
        <form className="space-y-4" noValidate onSubmit={handleSubmit((v) => m.mutate(v))}>
          {/* Change-Password needs the account email; it is prefilled from the profile and only editable if it could not be loaded. */}
          <FormField label={t('auth.email')} type="email" readOnly={!!email} error={err('email')} {...register('email')} />
          <FormField label={t('auth.currentPassword')} password autoComplete="current-password" error={err('currentPassword')} {...register('currentPassword')} />
          <FormField label={t('auth.newPassword')} password autoComplete="new-password" error={err('newPassword')} {...register('newPassword')} />
          <FormField label={t('auth.confirmPassword')} password autoComplete="new-password" error={err('confirmPassword')} {...register('confirmPassword')} />
          {msg && <p role="alert" className="rounded-xl border border-danger/40 bg-danger/10 p-3 text-sm">{msg}</p>}
          <button className="btn-gold" disabled={m.isPending}>{t('settings.savePassword')}</button>
        </form>
      </section>
    </div>
  );
}
