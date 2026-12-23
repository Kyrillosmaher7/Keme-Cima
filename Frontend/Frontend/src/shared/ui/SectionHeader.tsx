import { Link } from 'react-router-dom';
import { ChevronRight } from 'lucide-react';
import { useTranslation } from 'react-i18next';

export function SectionHeader({ title, description, to }: { title: string; description?: string; to?: string }) {
  const { t } = useTranslation();
  return (
    <div className="mb-4 flex items-end justify-between gap-4">
      <div>
        <h2 className="text-xl font-extrabold sm:text-2xl">{title}</h2>
        {description && <p className="mt-1 text-sm text-muted">{description}</p>}
      </div>
      {to && <Link to={to} className="flex shrink-0 items-center gap-1 text-sm font-semibold text-gold hover:underline">{t('common.viewAll')}<ChevronRight className="rtl-flip h-4 w-4" /></Link>}
    </div>
  );
}
