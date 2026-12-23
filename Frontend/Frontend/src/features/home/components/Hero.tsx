import { useEffect, useState } from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { Link } from 'react-router-dom';
import { Bookmark, BookmarkCheck, Info } from 'lucide-react';
import { useTranslation } from 'react-i18next';
import { useNavigate } from 'react-router-dom';
import { ROUTES } from '@/core/constants/routes';
import { useAuth } from '@/core/hooks/useAuth';
import { primaryImage, formatRuntime } from '@/core/utilities/format';
import type { DigitalContent } from '@/core/types/api';
import { Poster } from '@/shared/ui/Poster';
import { RatingBadge } from '@/shared/ui/RatingBadge';
import { Skeleton } from '@/shared/ui/Skeleton';
import { useListActions } from '@/features/watchlist/hooks/useWatchlist';

const ROTATE_MS = 8000;

/** The API exposes no backdrop images, so the poster is used both as the sharp portrait and (blurred, scaled) as the backdrop. */
export function Hero({ items, loading }: { items?: DigitalContent[]; loading: boolean }) {
  const { t } = useTranslation();
  const nav = useNavigate();
  const { isAuthenticated } = useAuth();
  const { inWatchlist, addWatchlist } = useListActions();
  const slides = (items ?? []).filter((i) => primaryImage(i)).slice(0, 5);
  const [index, setIndex] = useState(0);
  useEffect(() => {
    if (slides.length < 2) return;
    const id = setInterval(() => setIndex((i) => (i + 1) % slides.length), ROTATE_MS);
    return () => clearInterval(id);
  }, [slides.length]);

  if (loading) return <Skeleton className="h-[26rem] w-full rounded-none sm:h-[32rem]" />;
  const s = slides[index % Math.max(slides.length, 1)];
  if (!s) return null;
  const saved = isAuthenticated && inWatchlist(s.id);
  return (
    <section className="relative isolate overflow-hidden border-b border-gold/30" aria-roledescription="carousel" aria-label={t('home.featured')}>
      <AnimatePresence mode="sync">
        <motion.div key={s.id} className="absolute inset-0 -z-10" initial={{ opacity: 0 }} animate={{ opacity: 1 }} exit={{ opacity: 0 }} transition={{ duration: 1 }}>
          <motion.img src={primaryImage(s) ?? ''} referrerPolicy="no-referrer" alt="" aria-hidden initial={{ scale: 1.15 }} animate={{ scale: 1.3 }} transition={{ duration: ROTATE_MS / 1000 + 1, ease: 'linear' }} className="h-full w-full object-cover blur-2xl" />
          <div className="absolute inset-0 bg-gradient-to-t from-bg via-bg/70 to-bg/30" />
          <div className="absolute inset-0 rtl:-scale-x-100" style={{ backgroundImage: 'linear-gradient(to right, rgb(var(--bg)/.9), transparent 70%)' }} />
          <div className="motif absolute inset-0" />
        </motion.div>
      </AnimatePresence>
      <div className="container-page grid min-h-[26rem] items-center gap-8 py-10 sm:min-h-[32rem] md:grid-cols-[1fr_16rem]">
        <AnimatePresence mode="wait">
          <motion.div key={s.id} initial="hidden" animate="show" exit={{ opacity: 0 }} variants={{ show: { transition: { staggerChildren: 0.09 } } }} className="max-w-2xl">
            <motion.div variants={{ hidden: { opacity: 0, y: 18 }, show: { opacity: 1, y: 0 } }} className="flex flex-wrap items-center gap-3 text-sm text-muted">
              <RatingBadge value={s.rate} count={s.ratesCount} />
              {s.releaseYear > 0 && <span>{s.releaseYear}</span>}
              {formatRuntime(s.durationByMinutes) && <span>{formatRuntime(s.durationByMinutes)}</span>}
              {s.genres?.slice(0, 3).map((g) => <Link key={g.id} to={ROUTES.GENRE_DETAIL(g.id)} className="chip">{g.name}</Link>)}
            </motion.div>
            <motion.h1 variants={{ hidden: { opacity: 0, y: 24 }, show: { opacity: 1, y: 0 } }} className="mt-4 text-4xl font-extrabold leading-tight sm:text-6xl">{s.title}</motion.h1>
            <motion.p variants={{ hidden: { opacity: 0, y: 18 }, show: { opacity: 1, y: 0 } }} className="mt-4 line-clamp-3 max-w-xl text-base leading-relaxed text-muted">{s.shortDescription}</motion.p>
            <motion.div variants={{ hidden: { opacity: 0, y: 18 }, show: { opacity: 1, y: 0 } }} className="mt-6 flex flex-wrap gap-3">
              <Link to={ROUTES.PRODUCTION_DETAIL(s.id)} className="btn-gold"><Info className="h-4 w-4" />{t('actions.viewDetails')}</Link>
              <button className="btn-ghost" disabled={saved || addWatchlist.isPending} onClick={() => (isAuthenticated ? addWatchlist.mutate(s.id) : nav(ROUTES.LOGIN))}>
                {saved ? <BookmarkCheck className="h-4 w-4" /> : <Bookmark className="h-4 w-4" />}{saved ? t('actions.inWatchlist') : t('actions.addWatchlist')}
              </button>
            </motion.div>
          </motion.div>
        </AnimatePresence>
        <motion.div key={`poster-${s.id}`} initial={{ opacity: 0, rotate: -2, y: 20 }} animate={{ opacity: 1, rotate: 0, y: 0 }} transition={{ duration: 0.7 }} className="hidden md:block">
          <Poster src={primaryImage(s)} alt={s.title} className="border-2 border-gold/70 shadow-gold" />
        </motion.div>
      </div>
      {slides.length > 1 && (
        <div className="container-page absolute inset-x-0 bottom-3 flex gap-2">
          {slides.map((x, i) => (
            <button key={x.id} aria-label={x.title} aria-current={i === index} onClick={() => setIndex(i)} className={`h-1.5 rounded-full transition-all ${i === index ? 'w-10 bg-gold' : 'w-4 bg-fg/30'}`} />
          ))}
        </div>
      )}
    </section>
  );
}
