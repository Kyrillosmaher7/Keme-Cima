import { AnimatePresence, motion } from 'framer-motion';
import { AlertTriangle, CheckCircle2, Info, XCircle } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { useToastStore, type ToastKind } from './toastStore';

const ICONS: Record<ToastKind, JSX.Element> = {
  success: <CheckCircle2 className="h-5 w-5 text-turquoise" />,
  error: <XCircle className="h-5 w-5 text-danger" />,
  warning: <AlertTriangle className="h-5 w-5 text-gold" />,
  info: <Info className="h-5 w-5 text-gold" />,
};

export function ToastHost() {
  const { t } = useTranslation();
  const { toasts, remove } = useToastStore();
  return (
    <div className="pointer-events-none fixed bottom-4 end-4 z-[80] flex w-[min(92vw,22rem)] flex-col gap-2" aria-live="polite">
      <AnimatePresence>
        {toasts.map((toast) => (
          <motion.div key={toast.id} layout initial={{ opacity: 0, y: 16, scale: 0.97 }} animate={{ opacity: 1, y: 0, scale: 1 }} exit={{ opacity: 0, x: 24 }}
            className="pointer-events-auto flex items-start gap-3 rounded-2xl border border-border bg-surface p-3 shadow-card" role="status">
            {ICONS[toast.kind]}
            <p className="flex-1 text-sm">{toast.text ?? t(toast.messageKey)}</p>
            <button onClick={() => remove(toast.id)} className="text-muted hover:text-fg" aria-label={t('common.close')}>×</button>
          </motion.div>
        ))}
      </AnimatePresence>
    </div>
  );
}
