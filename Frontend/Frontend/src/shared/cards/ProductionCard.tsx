import { motion } from 'framer-motion';
import { Link } from 'react-router-dom';
import { ROUTES } from '@/core/constants/routes';
import { primaryImage } from '@/core/utilities/format';
import type { DigitalContent } from '@/core/types/api';
import { Poster } from '../ui/Poster';
import { RatingBadge } from '../ui/RatingBadge';
import { QuickActions } from '@/features/watchlist/components/QuickActions';
import { useTranslation } from 'react-i18next';

export function ProductionCard({ item, className = '' }: { item: DigitalContent; className?: string }) {
  const { t } = useTranslation();
  return (
    <motion.article whileHover={{ y: -6 }} transition={{ type: 'spring', stiffness: 300, damping: 22 }} className={`group relative ${className}`}>
      <Link to={ROUTES.PRODUCTION_DETAIL(item.id)} className="block rounded-2xl" aria-label={item.title}>
        <div className="relative overflow-hidden rounded-2xl border border-transparent transition-shadow duration-300 group-hover:border-gold/70 group-hover:shadow-gold">
          <Poster src={primaryImage(item)} alt={item.title} className="transition-transform duration-500 group-hover:scale-105" />
          <RatingBadge value={item.rate} className="absolute start-2 top-2" />
        </div>
        <h3 className="mt-2 line-clamp-1 text-sm font-bold">{item.title}</h3>
        <p className="text-xs text-muted">{[item.releaseYear || null, t(`kind.${(item.type ?? 'movie').toLowerCase().includes('serie') ? 'series' : (item.type ?? '').toLowerCase().includes('doc') ? 'documentary' : 'movie'}`)].filter(Boolean).join(' • ')}</p>
      </Link>
      <QuickActions contentId={item.id} />
    </motion.article>
  );
}
