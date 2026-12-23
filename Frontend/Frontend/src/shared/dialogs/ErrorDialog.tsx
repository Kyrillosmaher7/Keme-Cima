import { AlertOctagon, CloudOff, Lock, SearchX, ServerCrash } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { Modal } from './Modal';
import { useErrorStore } from '@/core/errors/errorStore';
import { ERROR_CODES, type ErrorCode } from '@/core/constants';

const ICON: Partial<Record<ErrorCode, typeof AlertOctagon>> = {
  [ERROR_CODES.NETWORK]: CloudOff, [ERROR_CODES.TIMEOUT]: CloudOff, [ERROR_CODES.SERVER]: ServerCrash,
  [ERROR_CODES.FORBIDDEN]: Lock, [ERROR_CODES.NOT_FOUND]: SearchX,
};

/** The single global error dialog. Never shows stack traces; backend text appears only for validation errors. */
export function ErrorDialog() {
  const { t } = useTranslation();
  const { current, retry, dismiss } = useErrorStore();
  const Icon = (current && ICON[current.code]) || AlertOctagon;
  const extra = current?.code === ERROR_CODES.VALIDATION ? current.details.slice(0, 3) : [];
  return (
    <Modal open={!!current} onClose={dismiss} labelledBy="err-title">
      {current && (
        <div className="text-center">
          <div className="motif mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-full border border-gold/50 bg-gold/10">
            <Icon className="h-8 w-8 text-gold" />
          </div>
          <h2 id="err-title" className="text-xl font-bold">{t(`${current.messageKey}Title`, { defaultValue: t('errors.title') })}</h2>
          <p className="mt-2 text-sm text-muted">{t(current.messageKey)}</p>
          {extra.length > 0 && <ul className="mt-3 space-y-1 text-sm text-danger">{extra.map((d) => <li key={d}>{d}</li>)}</ul>}
          <div className="mt-6 flex justify-center gap-3">
            {current.retryable && retry && (
              <button className="btn-gold" onClick={() => { const r = retry; dismiss(); r(); }}>{t('common.retry')}</button>
            )}
            <button className="btn-ghost" onClick={dismiss}>{t('common.close')}</button>
          </div>
        </div>
      )}
    </Modal>
  );
}
