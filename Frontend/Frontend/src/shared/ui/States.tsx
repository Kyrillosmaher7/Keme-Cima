import type { ReactNode } from 'react';
import { Inbox, RefreshCw } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import type { AppError } from '@/core/errors/AppError';
import { normalizeError } from '@/core/errors/AppError';

export function EmptyState({ titleKey = 'states.empty', hintKey, action }: { titleKey?: string; hintKey?: string; action?: ReactNode }) {
  const { t } = useTranslation();
  return (
    <div className="flex flex-col items-center gap-2 rounded-3xl border border-dashed border-border px-6 py-12 text-center">
      <Inbox className="h-8 w-8 text-gold/70" aria-hidden />
      <p className="font-semibold">{t(titleKey)}</p>
      {hintKey && <p className="max-w-sm text-sm text-muted">{t(hintKey)}</p>}
      {action}
    </div>
  );
}

export function ErrorState({ error, onRetry }: { error: unknown; onRetry?: () => void }) {
  const { t } = useTranslation();
  const e: AppError = normalizeError(error);
  return (
    <div role="alert" className="flex flex-col items-center gap-3 rounded-3xl border border-danger/40 bg-danger/5 px-6 py-10 text-center">
      <p className="font-semibold">{t(e.messageKey)}</p>
      {onRetry && <button onClick={onRetry} className="btn-ghost"><RefreshCw className="h-4 w-4" />{t('common.retry')}</button>}
    </div>
  );
}
