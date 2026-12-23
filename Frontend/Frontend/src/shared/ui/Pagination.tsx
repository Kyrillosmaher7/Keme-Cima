import { ChevronLeft, ChevronRight } from 'lucide-react';
import { useTranslation } from 'react-i18next';

interface Props { page: number; totalPages: number; onChange: (p: number) => void }
export function Pagination({ page, totalPages, onChange }: Props) {
  const { t } = useTranslation();
  if (totalPages <= 1) return null;
  return (
    <nav className="mt-8 flex items-center justify-center gap-4" aria-label={t('common.pagination')}>
      <button className="btn-ghost" disabled={page <= 1} onClick={() => onChange(page - 1)}><ChevronLeft className="rtl-flip h-4 w-4" />{t('common.previous')}</button>
      <span className="text-sm text-muted">{t('common.pageOf', { page, total: totalPages })}</span>
      <button className="btn-ghost" disabled={page >= totalPages} onClick={() => onChange(page + 1)}>{t('common.next')}<ChevronRight className="rtl-flip h-4 w-4" /></button>
    </nav>
  );
}
