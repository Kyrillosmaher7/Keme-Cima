import { useTranslation } from 'react-i18next';
import { Modal } from './Modal';
import { useConfirmStore } from '../feedback/confirmStore';

export function ConfirmDialog() {
  const { t } = useTranslation();
  const { request, close } = useConfirmStore();
  return (
    <Modal open={!!request} onClose={() => close(false)} labelledBy="confirm-title">
      {request && (
        <>
          <h2 id="confirm-title" className="text-lg font-bold">{t(request.titleKey)}</h2>
          <p className="mt-2 text-sm text-muted">{t(request.messageKey)}</p>
          <div className="mt-6 flex justify-end gap-3">
            <button className="btn-ghost" onClick={() => close(false)}>{t('common.cancel')}</button>
            <button className={request.destructive ? 'btn-danger' : 'btn-gold'} onClick={() => close(true)}>{t(request.confirmKey ?? 'common.confirm')}</button>
          </div>
        </>
      )}
    </Modal>
  );
}
