import { motion } from 'framer-motion';
import { Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { ROUTES } from '@/core/constants/routes';
import { Poster } from '@/shared/ui/Poster';
import { EmptyState, ErrorState } from '@/shared/ui/States';
import { Skeleton } from '@/shared/ui/Skeleton';
import { useGenres } from '../hooks/useGenres';

export default function GenresPage() {
  const { t } = useTranslation();
  const { data, isLoading, isError, error, refetch } = useGenres();
  return (
    <div className="container-page py-8">
      <h1 className="text-3xl font-extrabold">{t('genres.title')}</h1>
      <p className="mt-1 text-muted">{t('genres.subtitle')}</p>
      <div className="mt-6 grid grid-cols-2 gap-4 sm:grid-cols-3 lg:grid-cols-4">
        {isLoading ? Array.from({ length: 8 }, (_, i) => <Skeleton key={i} className="aspect-[16/10]" />)
          : isError ? <div className="col-span-full"><ErrorState error={error} onRetry={() => void refetch()} /></div>
          : !data?.length ? <div className="col-span-full"><EmptyState titleKey="states.noGenres" /></div>
          : data.map((g) => (
            <motion.div key={g.id} whileHover={{ y: -4 }}>
              <Link to={ROUTES.GENRE_DETAIL(g.id)} className="group relative block overflow-hidden rounded-2xl border border-border hover:border-gold">
                <Poster src={g.posterUrl} alt={g.name} ratio="aspect-[16/10]" rounded="rounded-none" className="transition-transform duration-500 group-hover:scale-105" />
                <div className="absolute inset-0 flex items-end bg-gradient-to-t from-[rgb(var(--scrim)/0.9)] to-transparent p-3">
                  <span className="text-lg font-extrabold text-fg">{g.name}</span>
                </div>
              </Link>
            </motion.div>
          ))}
      </div>
    </div>
  );
}
