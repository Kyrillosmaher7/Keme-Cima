import { Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { ROUTES } from '@/core/constants/routes';

export default function NotFoundPage() {
  const { t } = useTranslation();
  return (
    <div className="motif container-page flex min-h-[60vh] flex-col items-center justify-center text-center">
      <p className="text-7xl font-extrabold text-gold">404</p>
      <h1 className="mt-2 text-2xl font-bold">{t('notFound.title')}</h1>
      <p className="mt-1 text-muted">{t('notFound.text')}</p>
      <Link to={ROUTES.HOME} className="btn-gold mt-6">{t('nav.home')}</Link>
    </div>
  );
}
