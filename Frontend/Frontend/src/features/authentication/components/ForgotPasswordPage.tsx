import { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation } from '@tanstack/react-query';
import { useTranslation } from 'react-i18next';
import { AnimatePresence, motion } from 'framer-motion';
import { ROUTES } from '@/core/constants/routes';
import { useAuthStore } from '@/core/auth/authStore';
import { notify } from '@/shared/feedback/toastStore';
import { authApi } from '../api/authApi';
import { emailSchema, resetSchema, type ResetValues } from '../schemas/authSchemas';
import { AuthShell } from './AuthShell';
import { FormField } from './FormField';
import { CodeInput } from './CodeInput';
import { useAuthErrorMessage } from '../hooks/useAuthErrorMessage';

const RESEND_SECONDS = 60;
const CODE_LENGTH = 6;

/**
 * Two-step flow.
 *  Step 1: request a code (the response never reveals whether the account exists).
 *  Step 2: enter the 6-digit code -> verified by the backend -> choose a new password -> redirect to login.
 * The user is never signed in automatically; any existing session is cleared.
 */
export default function ForgotPasswordPage() {
  const { t } = useTranslation();
  const nav = useNavigate();
  const clear = useAuthStore((s) => s.clear);
  const [step, setStep] = useState<1 | 2>(1);
  const [email, setEmail] = useState('');
  const [code, setCode] = useState('');
  const [verified, setVerified] = useState<Record<string, never> | null>(null);
  const [countdown, setCountdown] = useState(0);

  useEffect(() => {
    if (countdown <= 0) return;
    const id = setTimeout(() => setCountdown((c) => c - 1), 1000);
    return () => clearTimeout(id);
  }, [countdown]);

  const emailForm = useForm<{ email: string }>({ resolver: zodResolver(emailSchema) });
  const resetForm = useForm<ResetValues>({ resolver: zodResolver(resetSchema) });

  const request = useMutation({
    mutationFn: (e: string) => authApi.sendResetCode(e),
    onSuccess: (_d, e) => { setEmail(e); setStep(2); setCode(''); setVerified(null); setCountdown(RESEND_SECONDS); notify.info('auth.codeSent'); },
    meta: { silent: true },
  });
  const verify = useMutation({
    mutationFn: () => authApi.confirmResetCode(email, code),
    onSuccess: () => setVerified({}),
    meta: { silent: true },
  });
  const reset = useMutation({
    mutationFn: (v: ResetValues) => authApi.resetPassword(email, code, v.newPassword),
    onSuccess: () => { clear(); notify.success('toast.passwordReset'); nav(ROUTES.LOGIN, { replace: true }); },
    meta: { silent: true },
  });
  const reqMsg = useAuthErrorMessage(request.error);
  const verMsg = useAuthErrorMessage(verify.error);
  const resMsg = useAuthErrorMessage(reset.error);

  return (
    <AuthShell title={t('auth.forgotTitle')} subtitle={step === 1 ? t('auth.forgotSubtitle1') : t('auth.forgotSubtitle2', { email })}
      footer={<Link to={ROUTES.LOGIN} className="font-semibold text-gold hover:underline">{t('auth.backToLogin')}</Link>}>
      <AnimatePresence mode="wait">
        {step === 1 ? (
          <motion.form key="s1" initial={{ opacity: 0, x: 20 }} animate={{ opacity: 1, x: 0 }} exit={{ opacity: 0, x: -20 }} className="space-y-4" noValidate
            onSubmit={emailForm.handleSubmit((v) => request.mutate(v.email))}>
            <FormField label={t('auth.email')} type="email" autoComplete="email" error={emailForm.formState.errors.email?.message && t(emailForm.formState.errors.email.message)} {...emailForm.register('email')} />
            {reqMsg && <p role="alert" className="rounded-xl border border-danger/40 bg-danger/10 p-3 text-sm">{reqMsg}</p>}
            <button className="btn-gold w-full" disabled={request.isPending}>{t('auth.sendCode')}</button>
          </motion.form>
        ) : (
          <motion.div key="s2" initial={{ opacity: 0, x: 20 }} animate={{ opacity: 1, x: 0 }} exit={{ opacity: 0, x: -20 }} className="space-y-5">
            <p className="text-center text-sm text-muted">{t('auth.codeSentHint')}</p>
            <CodeInput value={code} onChange={setCode} length={CODE_LENGTH} disabled={!!verified} />
            {!verified ? (
              <>
                {verMsg && <p role="alert" className="rounded-xl border border-danger/40 bg-danger/10 p-3 text-sm">{verMsg}</p>}
                <button className="btn-gold w-full" disabled={code.length !== CODE_LENGTH || verify.isPending} onClick={() => verify.mutate()}>{t('auth.verifyCode')}</button>
                <div className="text-center text-sm">
                  <button className="font-semibold text-gold hover:underline disabled:cursor-not-allowed disabled:text-muted disabled:no-underline" disabled={countdown > 0 || request.isPending} onClick={() => request.mutate(email)}>
                    {countdown > 0 ? t('auth.resendIn', { s: countdown }) : t('auth.resend')}
                  </button>
                  <span className="mx-2 text-muted">•</span>
                  <button className="text-muted hover:text-gold" onClick={() => setStep(1)}>{t('auth.changeEmail')}</button>
                </div>
              </>
            ) : (
              <form className="space-y-4" noValidate onSubmit={resetForm.handleSubmit((v) => reset.mutate(v))}>
                <FormField label={t('auth.newPassword')} password autoComplete="new-password" error={resetForm.formState.errors.newPassword?.message && t(resetForm.formState.errors.newPassword.message)} {...resetForm.register('newPassword')} />
                <FormField label={t('auth.confirmPassword')} password autoComplete="new-password" error={resetForm.formState.errors.confirmPassword?.message && t(resetForm.formState.errors.confirmPassword.message)} {...resetForm.register('confirmPassword')} />
                {resMsg && <p role="alert" className="rounded-xl border border-danger/40 bg-danger/10 p-3 text-sm">{resMsg}</p>}
                <button className="btn-gold w-full" disabled={reset.isPending}>{t('auth.resetPassword')}</button>
              </form>
            )}
          </motion.div>
        )}
      </AnimatePresence>
    </AuthShell>
  );
}
