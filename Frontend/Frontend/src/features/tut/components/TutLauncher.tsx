import { Sparkles } from 'lucide-react';
import { Link, useLocation } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { ROUTES } from '@/core/constants/routes';

/** Small floating shortcut to the TUT page (hidden on that page). */
export function TutLauncher() {
  const { t } = useTranslation();
  const { pathname } = useLocation();
  if (pathname.startsWith(ROUTES.TUT)) return null;
  return (
    <Link to={ROUTES.TUT} aria-label={t('tut.ask')} className="fixed bottom-4 start-4 z-40 flex h-12 items-center gap-2 rounded-full border border-gold/60 bg-surface px-4 text-sm font-bold text-gold shadow-card hover:bg-gold hover:text-on-gold">
      <Sparkles className="h-4 w-4" aria-hidden /><span className="hidden sm:inline">{t('tut.ask')}</span>
    </Link>
  );
}
